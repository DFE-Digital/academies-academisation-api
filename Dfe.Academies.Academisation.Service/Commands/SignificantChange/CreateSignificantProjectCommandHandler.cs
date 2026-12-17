using Dfe.Academies.Academisation.Core;
using Dfe.Academies.Academisation.Core.Utils;
using Dfe.Academies.Academisation.Domain.SignificantChange;
using Dfe.Academies.Academisation.IService.Query;
using Dfe.Academies.Academisation.IService.ServiceModels.SignificantChange;
using GovUK.Dfe.CoreLibs.Contracts.Academies.V4.Establishments;
using GovUK.Dfe.CoreLibs.Contracts.Academies.V4.Trusts;
using Dfe.Academies.Academisation.Service.Mappers.SignificantChange;
using Dfe.Academies.Academisation.Service.SignificantChange;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Linq;

namespace Dfe.Academies.Academisation.Service.Commands.SignificantChange
{
	public class CreateSignificantProjectCommandHandler(
		ISignificantChangeProjectRepository significantChangeProjectRepository,
		ISignificantChangeApplicationImportLogRepository importLogRepository,
		IAcademiesQueryService academiesQueryService,
		IDateTimeProvider dateTimeProvider,
		IOptions<SignificantChangeImportSimulationOptions> simulationOptions,
		ILogger<CreateSignificantProjectCommandHandler> logger)
		: IRequestHandler<CreateSignificantProjectCommand, CreateResult>
	{
		public async Task<CreateResult> Handle(CreateSignificantProjectCommand command, CancellationToken cancellationToken)
		{
			DateTime now = dateTimeProvider.Now;
			SignificantChangeApplicationImportLog importLog = await CreateAndPersistImportLog(command, now, cancellationToken);

			ProjectResolution projectResolution = await ResolveProject(command, importLog, now, cancellationToken);
			if (projectResolution.FailureResult is not null)
			{
				return projectResolution.FailureResult;
			}

			if (projectResolution.Project is null)
			{
				throw new InvalidOperationException("Project resolution completed without a project result.");
			}

			SignificantChangeProject project = projectResolution.Project;
			bool isIdempotentRequest = projectResolution.IsIdempotentRequest;
			IReadOnlyDictionary<string, SignificantChangeApplicationImportGroupStatus> previousGroupStatuses =
				await GetPreviousGroupStatuses(command.ApplicationId, cancellationToken);

			if (project.ApplicationImportStatus == SignificantChangeApplicationImportStatus.Succeeded)
			{
				List<SignificantChangeApplicationImportGroupOutcome> completedOutcomes =
					BuildGroupOutcomesFromStatuses(
						previousGroupStatuses,
						SignificantChangeApplicationImportGroupStatus.Succeeded);

				string recoveryPayload = SignificantChangeApplicationImportDiagnostics.BuildRecoveryPayload(
					command,
					project.TrustApplication,
					completedOutcomes);

				importLog.MarkSucceeded(project.Id, now, recoveryPayload);
				await importLogRepository.UnitOfWork.SaveChangesAsync(cancellationToken);
				return BuildSuccessResult(project, importLog.Id, null, isIdempotentRequest);
			}

			SignificantChangeTrustApplication mappedApplication = command.MapSignificantChangeTrustApplication();
			ApplySubmissionMetadata(project.TrustApplication, mappedApplication);

			List<SignificantChangeApplicationImportError> simulatedErrors = [];
			AddSimulatedSupplementaryFailureIfConfigured(command, simulatedErrors);

			SignificantChangeSupplementaryImportResult importResult = SignificantChangeSupplementaryImportProcessor.Apply(
				command,
				project.TrustApplication,
				previousGroupStatuses,
				simulatedErrors);

			project.SetApplicationImportStatus(importResult.OverallStatus);

			string supplementaryRecoveryPayload = SignificantChangeApplicationImportDiagnostics.BuildRecoveryPayload(
				command,
				mappedApplication,
				importResult.GroupOutcomes);

			if (importResult.Issues.Count > 0)
			{
				importLog.MarkSucceededWithWarnings(project.Id, importResult.Issues, supplementaryRecoveryPayload, now);
			}
			else
			{
				importLog.MarkSucceeded(project.Id, now, supplementaryRecoveryPayload);
			}

			await significantChangeProjectRepository.UnitOfWork.SaveChangesAsync(cancellationToken);
			await importLogRepository.UnitOfWork.SaveChangesAsync(cancellationToken);

			return BuildSuccessResult(
				project,
				importLog.Id,
				importResult.Issues.Count > 0 ? importResult.Issues.Count : null,
				isIdempotentRequest);
		}

		private async Task<SignificantChangeApplicationImportLog> CreateAndPersistImportLog(
			CreateSignificantProjectCommand command,
			DateTime now,
			CancellationToken cancellationToken)
		{
			int attemptNumber = await importLogRepository.CountForApplicationId(command.ApplicationId, cancellationToken) + 1;
			var importLog = SignificantChangeApplicationImportLog.CreateReceived(
				command.ApplicationId,
				command.ApplicationReference,
				command.SourceMessageId,
				command.SourceMessageSchemaVersion,
				attemptNumber,
				now);

			importLogRepository.Insert(importLog);
			await importLogRepository.UnitOfWork.SaveChangesAsync(cancellationToken);

			return importLog;
		}

		private async Task<ProjectResolution> ResolveProject(
			CreateSignificantProjectCommand command,
			SignificantChangeApplicationImportLog importLog,
			DateTime now,
			CancellationToken cancellationToken)
		{
			SignificantChangeProject? project = await significantChangeProjectRepository.GetByApplicationId(command.ApplicationId, cancellationToken);
			if (project is not null)
			{
				return new ProjectResolution(project, true, null);
			}

			ThrowIfSimulatedTotalFailureConfigured(command);

			if (string.IsNullOrWhiteSpace(command.Route))
			{
				logger.LogWarning("Type of significant change missing for application {ApplicationId}", command.ApplicationId);
				CreateResult routeFailure = await RecordEssentialFailureAndReturn(
					importLog,
					new ValidationError("Route", "Type of significant change is missing"),
					command,
					cancellationToken);

				return new ProjectResolution(null, false, routeFailure);
			}

			AcademiesApiLookupResult<EstablishmentDto> establishmentLookupResult;
			try
			{
				establishmentLookupResult = await academiesQueryService.GetEstablishmentWithStatus(command.Urn);
			}
			catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
			{
				logger.LogWarning(ex, "Establishment lookup failed for URN {Urn}", command.Urn);
				CreateResult establishmentLookupFailure = await RecordEssentialFailureAndReturn(
					importLog,
					new ValidationError("UrnLookup", $"Failed to resolve school with URN {command.Urn} due to lookup service failure"),
					command,
					cancellationToken);

				return new ProjectResolution(null, false, establishmentLookupFailure);
			}
			if (establishmentLookupResult.Status == AcademiesApiLookupStatus.Failed)
			{
				logger.LogWarning("Establishment lookup failed for URN {Urn}", command.Urn);
				CreateResult establishmentLookupFailure = await RecordEssentialFailureAndReturn(
					importLog,
					new ValidationError("UrnLookup", $"Failed to resolve school with URN {command.Urn} due to lookup service failure"),
					command,
					cancellationToken);

				return new ProjectResolution(null, false, establishmentLookupFailure);
			}

			if (establishmentLookupResult.Status == AcademiesApiLookupStatus.NotFound || establishmentLookupResult.Value is null)
			{
				logger.LogWarning("School with URN {Urn} not found", command.Urn);
				CreateResult establishmentFailure = await RecordEssentialFailureAndReturn(
					importLog,
					new ValidationError("Urn", $"School with URN {command.Urn} not found"),
					command,
					cancellationToken);

				return new ProjectResolution(null, false, establishmentFailure);
			}

			EstablishmentDto establishment = establishmentLookupResult.Value;
			string? associatedTrustUkprn = NullIfWhiteSpace(establishment.EstablishmentGroupType?.Code);

			AcademiesApiLookupResult<TrustDto> trustLookupByUrnResult;
			try
			{
				trustLookupByUrnResult = await academiesQueryService.GetTrustByEstablishmentUrnWithStatus(command.Urn);
			}
			catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
			{
				logger.LogWarning(ex, "Trust lookup failed for establishment URN {Urn}", command.Urn);
				CreateResult trustLookupFailure = await RecordEssentialFailureAndReturn(
					importLog,
					new ValidationError("TrustLookup", $"Failed to resolve trust for establishment URN {command.Urn} due to lookup service failure"),
					command,
					cancellationToken);

				return new ProjectResolution(null, false, trustLookupFailure);
			}
			if (trustLookupByUrnResult.Status == AcademiesApiLookupStatus.Failed)
			{
				logger.LogWarning("Trust lookup failed for establishment URN {Urn}", command.Urn);
				CreateResult trustLookupFailure = await RecordEssentialFailureAndReturn(
					importLog,
					new ValidationError("TrustLookup", $"Failed to resolve trust for establishment URN {command.Urn} due to lookup service failure"),
					command,
					cancellationToken);

				return new ProjectResolution(null, false, trustLookupFailure);
			}

			TrustDto? trust = trustLookupByUrnResult.Value;
			if (trustLookupByUrnResult.Status == AcademiesApiLookupStatus.NotFound || trust is null)
			{
				if (string.IsNullOrWhiteSpace(associatedTrustUkprn) || !IsLikelyUkprn(associatedTrustUkprn))
				{
					logger.LogWarning("No associated trust UKPRN found for school with URN {Urn}", command.Urn);
					CreateResult missingTrustAssociationFailure = await RecordEssentialFailureAndReturn(
						importLog,
						new ValidationError("TrustUkprn", $"School with URN {command.Urn} has no associated trust UKPRN"),
						command,
						cancellationToken);

					return new ProjectResolution(null, false, missingTrustAssociationFailure);
				}

				AcademiesApiLookupResult<TrustDto> fallbackTrustLookupResult;
				try
				{
					fallbackTrustLookupResult = await academiesQueryService.GetTrustWithStatus(associatedTrustUkprn);
				}
				catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
				{
					logger.LogWarning(ex, "Trust lookup failed for UKPRN {Ukprn}", associatedTrustUkprn);
					CreateResult trustLookupFailure = await RecordEssentialFailureAndReturn(
						importLog,
						new ValidationError("TrustLookup", $"Failed to resolve trust with UKPRN {associatedTrustUkprn} due to lookup service failure"),
						command,
						cancellationToken);

					return new ProjectResolution(null, false, trustLookupFailure);
				}
				if (fallbackTrustLookupResult.Status == AcademiesApiLookupStatus.Failed)
				{
					logger.LogWarning("Trust lookup failed for UKPRN {Ukprn}", associatedTrustUkprn);
					CreateResult trustLookupFailure = await RecordEssentialFailureAndReturn(
						importLog,
						new ValidationError("TrustLookup", $"Failed to resolve trust with UKPRN {associatedTrustUkprn} due to lookup service failure"),
						command,
						cancellationToken);

					return new ProjectResolution(null, false, trustLookupFailure);
				}

				if (fallbackTrustLookupResult.Status == AcademiesApiLookupStatus.NotFound || fallbackTrustLookupResult.Value is null)
				{
					logger.LogWarning("Trust with UKPRN {Ukprn} not found", associatedTrustUkprn);
					CreateResult trustFailure = await RecordEssentialFailureAndReturn(
						importLog,
						new ValidationError("TrustUkprn", $"Trust with UKPRN {associatedTrustUkprn} not found"),
						command,
						cancellationToken);

					return new ProjectResolution(null, false, trustFailure);
				}

				trust = fallbackTrustLookupResult.Value;
			}

			if (trust is null)
			{
				logger.LogWarning("Trust lookup returned no trust for establishment URN {Urn}", command.Urn);
				CreateResult trustFailure = await RecordEssentialFailureAndReturn(
					importLog,
					new ValidationError("TrustUkprn", $"School with URN {command.Urn} has no associated trust UKPRN"),
					command,
					cancellationToken);

				return new ProjectResolution(null, false, trustFailure);
			}

			string? trustUkprn = ResolveTrustUkprn(trust, associatedTrustUkprn);
			if (string.IsNullOrWhiteSpace(trustUkprn) || !IsLikelyUkprn(trustUkprn))
			{
				logger.LogWarning("No associated trust UKPRN found for school with URN {Urn}", command.Urn);
				CreateResult missingTrustAssociationFailure = await RecordEssentialFailureAndReturn(
					importLog,
					new ValidationError("TrustUkprn", $"School with URN {command.Urn} has no associated trust UKPRN"),
					command,
					cancellationToken);

				return new ProjectResolution(null, false, missingTrustAssociationFailure);
			}

			ProjectCreationResult creationResult = await CreateProject(command, trust, trustUkprn, establishment, now, cancellationToken);
			return new ProjectResolution(creationResult.Project, creationResult.IsIdempotentRequest, null);
		}

		private void ThrowIfSimulatedTotalFailureConfigured(CreateSignificantProjectCommand command)
		{
			if (!simulationOptions.Value.Enabled)
			{
				return;
			}

			if (!string.Equals(command.Route, simulationOptions.Value.TotalFailureRoute, StringComparison.OrdinalIgnoreCase))
			{
				return;
			}

			throw new InvalidOperationException($"Simulated significant change total failure for route '{command.Route}'.");
		}

		private void AddSimulatedSupplementaryFailureIfConfigured(
			CreateSignificantProjectCommand command,
			List<SignificantChangeApplicationImportError> supplementaryErrors)
		{
			if (!simulationOptions.Value.Enabled)
			{
				return;
			}

			if (!string.Equals(command.Route, simulationOptions.Value.SupplementaryFailureRoute, StringComparison.OrdinalIgnoreCase))
			{
				return;
			}

			supplementaryErrors.Add(
				new SignificantChangeApplicationImportError(
					nameof(CreateSignificantProjectCommand.FundingDetails),
					"SIMULATED_SUPPLEMENTARY_FAILURE",
					$"Simulated supplementary import failure for route '{command.Route}'."));
		}

		private async Task<ProjectCreationResult> CreateProject(
			CreateSignificantProjectCommand command,
			TrustDto trust,
			string trustUkprn,
			EstablishmentDto establishment,
			DateTime now,
			CancellationToken cancellationToken)
		{
			SignificantChangeProject project = SignificantChangeProject.Create(
				new SignificantChangeProjectOptions(
					command.Urn,
					command.Tier,
					trust.Name,
					trustUkprn,
					command.Route,
					establishment.Name,
					establishment.LocalAuthorityName,
					trust.CompaniesHouseNumber,
					establishment.Gor.Name),
				now);

			project.SetTrustApplication(new SignificantChangeTrustApplication
			{
				ApplicationId = command.ApplicationId,
				ApplicationReference = command.ApplicationReference
			});

			significantChangeProjectRepository.Insert(project);

			try
			{
				await significantChangeProjectRepository.UnitOfWork.SaveChangesAsync(cancellationToken);
				return new ProjectCreationResult(project, false);
			}
			catch (DbUpdateException ex) when (IsApplicationIdUniquenessViolation(ex))
			{
				if (logger.IsEnabled(LogLevel.Information))
				{
					logger.LogInformation(ex, "Project already exists for application {ApplicationId}. Handling as idempotent retry.", command.ApplicationId);
				}

				SignificantChangeProject? existingProject = await significantChangeProjectRepository.GetByApplicationId(command.ApplicationId, cancellationToken);
				if (existingProject is null)
				{
					throw;
				}

				return new ProjectCreationResult(existingProject, true);
			}
		}

		private async Task<CreateResult> RecordEssentialFailureAndReturn(
			SignificantChangeApplicationImportLog importLog,
			ValidationError validationError,
			CreateSignificantProjectCommand command,
			CancellationToken cancellationToken)
		{
			var importError = new SignificantChangeApplicationImportError(
				validationError.PropertyName,
				"ESSENTIAL_VALIDATION",
				validationError.ErrorMessage);

			SignificantChangeTrustApplication mappedApplication = command.MapSignificantChangeTrustApplication();
			List<SignificantChangeApplicationImportGroupOutcome> notAttemptedOutcomes =
				BuildGroupOutcomesFromStatuses(
					new Dictionary<string, SignificantChangeApplicationImportGroupStatus>(StringComparer.Ordinal),
					SignificantChangeApplicationImportGroupStatus.NotAttempted);

			string recoveryPayload = SignificantChangeApplicationImportDiagnostics.BuildRecoveryPayload(
				command,
				mappedApplication,
				notAttemptedOutcomes);

			importLog.MarkFailed([importError], recoveryPayload, dateTimeProvider.Now);
			await importLogRepository.UnitOfWork.SaveChangesAsync(cancellationToken);

			return new CreateValidationErrorResult([validationError]);
		}

		private async Task<IReadOnlyDictionary<string, SignificantChangeApplicationImportGroupStatus>> GetPreviousGroupStatuses(
			string applicationId,
			CancellationToken cancellationToken)
		{
			SignificantChangeApplicationImportLog? latestCompletedLog =
				await importLogRepository.GetLatestCompletedForApplicationId(applicationId, cancellationToken);

			return SignificantChangeApplicationImportDiagnostics.ReadGroupStatuses(latestCompletedLog?.RecoveryPayloadJson);
		}

		private static List<SignificantChangeApplicationImportGroupOutcome> BuildGroupOutcomesFromStatuses(
			IReadOnlyDictionary<string, SignificantChangeApplicationImportGroupStatus> statuses,
			SignificantChangeApplicationImportGroupStatus defaultStatus)
		{
			return SignificantChangeApplicationImportGroups.GetAllGroupIds()
				.Select(groupId =>
					new SignificantChangeApplicationImportGroupOutcome(
						groupId,
						statuses.TryGetValue(groupId, out SignificantChangeApplicationImportGroupStatus status)
							? status
							: defaultStatus,
						[],
						[]))
				.ToList();
		}

		private static void ApplySubmissionMetadata(
			SignificantChangeTrustApplication targetApplication,
			SignificantChangeTrustApplication sourceApplication)
		{
			targetApplication.ApplicationId = sourceApplication.ApplicationId;
			targetApplication.ApplicationReference = sourceApplication.ApplicationReference;
			targetApplication.SubmittedByUserId = sourceApplication.SubmittedByUserId;
			targetApplication.SubmittedByEmail = sourceApplication.SubmittedByEmail;
			targetApplication.SubmittedByFullName = sourceApplication.SubmittedByFullName;
			targetApplication.SubmittedOn = sourceApplication.SubmittedOn;
		}

		private static bool IsApplicationIdUniquenessViolation(DbUpdateException ex)
		{
			return ex.InnerException?.Message.Contains("IX_SignificantChangeProject_ApplicationId", StringComparison.OrdinalIgnoreCase) == true;
		}

		private sealed record ProjectResolution(
			SignificantChangeProject? Project,
			bool IsIdempotentRequest,
			CreateResult? FailureResult);

		private sealed record ProjectCreationResult(
			SignificantChangeProject Project,
			bool IsIdempotentRequest);

		private static string? NullIfWhiteSpace(string? value)
		{
			return string.IsNullOrWhiteSpace(value) ? null : value;
		}

		private static string? ResolveTrustUkprn(TrustDto trust, string? associatedTrustUkprn)
		{
			return NullIfWhiteSpace(trust.Ukprn) ?? associatedTrustUkprn;
		}

		private static bool IsLikelyUkprn(string value)
		{
			return value.Length == 8
				&& value.StartsWith('1')
				&& value.All(char.IsDigit);
		}

		private static CreateSuccessResult<SignificantChangeProjectResponse> BuildSuccessResult(
			SignificantChangeProject project,
			int importLogId,
			int? validationErrorCount,
			bool isIdempotentRequest)
		{
			return new CreateSuccessResult<SignificantChangeProjectResponse>(new SignificantChangeProjectResponse
			{
				Id = project.Id,
				Urn = project.Urn,
				SchoolName = project.SchoolName,
				Tier = project.Tier,
				TrustName = project.TrustName,
				TrustUkprn = project.TrustUkprn,
				TypeOfSignificantChange = project.TypeOfSignificantChange,
				Status = project.Status.ToString(),
				LocalAuthorityName = project.LocalAuthorityName,
				CompaniesHouseNumber = project.CompaniesHouseNumber,
				ApplicationId = project.TrustApplication.ApplicationId,
				ApplicationReference = project.TrustApplication.ApplicationReference,
				ApplicationImportStatus = project.ApplicationImportStatus,
				ApplicationInformation = new SignificantChangeApplicationInformationResponse
				{
					ApplicationImportStatus = project.ApplicationImportStatus,
					ApplicationId = project.TrustApplication.ApplicationId,
					ApplicationReference = project.TrustApplication.ApplicationReference
				},
				SignificantChangeApplicationImportLogId = importLogId,
				ValidationErrorCount = validationErrorCount,
				IsIdempotentRequest = isIdempotentRequest
			});
		}

	}
}
