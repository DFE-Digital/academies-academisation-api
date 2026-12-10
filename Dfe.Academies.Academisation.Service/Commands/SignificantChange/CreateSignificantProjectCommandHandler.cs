using Dfe.Academies.Academisation.Core;
using Dfe.Academies.Academisation.Core.Utils;
using Dfe.Academies.Academisation.Domain.SignificantChange;
using Dfe.Academies.Academisation.IService.Query;
using Dfe.Academies.Academisation.IService.ServiceModels.SignificantChange;
using Dfe.Academies.Academisation.Service.Mappers.SignificantChange;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace Dfe.Academies.Academisation.Service.Commands.SignificantChange
{
	public class CreateSignificantProjectCommandHandler(
		ISignificantChangeProjectRepository significantChangeProjectRepository,
		ISignificantChangeApplicationImportLogRepository importLogRepository,
		IAcademiesQueryService academiesQueryService,
		IDateTimeProvider dateTimeProvider,
		ILogger<CreateSignificantProjectCommandHandler> logger)
		: IRequestHandler<CreateSignificantProjectCommand, CreateResult>
	{
		public async Task<CreateResult> Handle(CreateSignificantProjectCommand command, CancellationToken cancellationToken)
		{
			DateTime now = dateTimeProvider.Now;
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

			var project = await significantChangeProjectRepository.GetByApplicationId(command.ApplicationId, cancellationToken);
			bool isIdempotentRequest = project is not null;

			if (project is null)
			{
				if (string.IsNullOrWhiteSpace(command.Route))
				{
					logger.LogWarning("Type of significant change missing for application {ApplicationId}", command.ApplicationId);
					return await RecordEssentialFailureAndReturn(
						importLog,
						new ValidationError("Route", "Type of significant change is missing"),
						command,
						cancellationToken);
				}

				var trust = await academiesQueryService.GetTrust(command.TrustUkprn);
				if (trust is null)
				{
					logger.LogWarning("Trust with UKPRN {Ukprn} not found", command.TrustUkprn);
					return await RecordEssentialFailureAndReturn(
						importLog,
						new ValidationError("TrustUkprn", $"Trust with UKPRN {command.TrustUkprn} not found"),
						command,
						cancellationToken);
				}

				var establishment = await academiesQueryService.GetEstablishment(command.Urn);
				if (establishment is null)
				{
					logger.LogWarning("School with URN {Urn} not found", command.Urn);
					return await RecordEssentialFailureAndReturn(
						importLog,
						new ValidationError("Urn", $"School with URN {command.Urn} not found"),
						command,
						cancellationToken);
				}

				project = SignificantChangeProject.Create(
					new SignificantChangeProjectOptions(
						command.Urn,
						command.Tier,
						trust.Name,
						command.TrustUkprn,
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
				}
				catch (DbUpdateException ex) when (IsApplicationIdUniquenessViolation(ex))
				{
					if (logger.IsEnabled(LogLevel.Information))
					{
						logger.LogInformation(ex, "Project already exists for application {ApplicationId}. Handling as idempotent retry.", command.ApplicationId);
					}
					project = await significantChangeProjectRepository.GetByApplicationId(command.ApplicationId, cancellationToken);
					if (project is null)
					{
						throw;
					}

					isIdempotentRequest = true;
				}
			}

			if (project.ApplicationImportStatus == SignificantChangeApplicationImportStatus.Succeeded)
			{
				importLog.MarkSucceeded(project.Id, now);
				await importLogRepository.UnitOfWork.SaveChangesAsync(cancellationToken);
				return BuildSuccessResult(project, importLog.Id, null, isIdempotentRequest);
			}

			List<SignificantChangeApplicationImportError> supplementaryErrors = SignificantChangeSupplementaryImportValidator.Validate(command);
			if (supplementaryErrors.Count > 0)
			{
				project.MarkApplicationImportFailed();
				importLog.MarkSucceededWithWarnings(project.Id, supplementaryErrors, BuildRecoveryPayload(command), now);

				await significantChangeProjectRepository.UnitOfWork.SaveChangesAsync(cancellationToken);
				await importLogRepository.UnitOfWork.SaveChangesAsync(cancellationToken);

				return BuildSuccessResult(project, importLog.Id, supplementaryErrors.Count, isIdempotentRequest);
			}

			project.SetTrustApplication(command.MapSignificantChangeTrustApplication());
			project.MarkApplicationImportSucceeded();
			importLog.MarkSucceeded(project.Id, now);

			await significantChangeProjectRepository.UnitOfWork.SaveChangesAsync(cancellationToken);
			await importLogRepository.UnitOfWork.SaveChangesAsync(cancellationToken);

			return BuildSuccessResult(project, importLog.Id, null, isIdempotentRequest);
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

			importLog.MarkFailed([importError], BuildRecoveryPayload(command), dateTimeProvider.Now);
			await importLogRepository.UnitOfWork.SaveChangesAsync(cancellationToken);

			return new CreateValidationErrorResult([validationError]);
		}

		private static bool IsApplicationIdUniquenessViolation(DbUpdateException ex)
		{
			return ex.InnerException?.Message.Contains("IX_SignificantChangeProject_ApplicationId", StringComparison.OrdinalIgnoreCase) == true;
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
				SignificantChangeApplicationImportLogId = importLogId,
				ValidationErrorCount = validationErrorCount,
				IsIdempotentRequest = isIdempotentRequest
			});
		}

		private static string BuildRecoveryPayload(CreateSignificantProjectCommand command)
		{
			return JsonSerializer.Serialize(new
			{
				command.ApplicationId,
				command.ApplicationReference,
				command.SourceMessageId,
				command.SourceMessageSchemaVersion,
				command.SubmittedByUserId,
				command.SubmittedByEmail,
				command.SubmittedByFullName,
				command.SubmittedOn,
				command.SignificantChangeDate,
				command.SignificantChangeAlreadyMade,
				command.RequestAdmissionsVariation,
				command.ProposedAdmissionsChanges,
				command.DraftAdmissionsArrangementsFileIds,
				command.NewSixthFormWithoutExternalPan,
				command.ThreeWeekConsultationCompleted,
				command.ConsultationStartDate,
				command.ConsultationEndDate,
				command.ConsultationOutcomesSummary,
				command.ConsultationEvidenceFileIds,
				command.LocalAuthorityRaisedAnyObjections,
				command.LocalAuthorityObjections,
				command.NoLocalAuthorityObjectionsEvidenceFileIds,
				command.ReligiousBodyConsentRequired,
				command.ReligiousBodyConsentSecured,
				command.ReligiousBodyConsentSecuredEvidenceFileIds,
				command.ReligiousBodyConsentNotSecuredReason,
				command.RemovingSixthForm,
				command.SpecialistBaseParentalEngagement,
				command.InspectionInLastTwoMonths,
				command.OfstedOutcomeIfKnown,
				command.ChangeImpactSenProvision,
				command.SenProvision,
				command.SignificantChangeDescriptionAndRationale,
				command.SpecialistBaseCurriculumOffer,
				command.SpecialistBasePupilOutcomesAndProgress,
				command.LocalAreaSendPlanIntegration,
				command.SatelliteSiteChangeType,
				command.SatelliteSiteUse,
				command.SatelliteSiteAdmissionChangesReason,
				command.SatelliteSitePupilMovementReason,
				command.SatelliteSiteFacilitiesUse,
				command.SatelliteSiteAccessibilityReason,
				command.SatelliteSiteCapacityReason,
				command.SatelliteSiteCurriculumSuitabilityReason,
				command.GovernanceAndLeadership,
				command.SatelliteSiteUsedForSpecialSchoolProvision,
				command.SatelliteSiteProvisionManagement,
				command.SatelliteSiteSafeguardingResponsibility,
				command.SatelliteSiteMainstreamSupportReason,
				command.SatelliteSiteAccommodationAgreementReason,
				command.SatelliteSiteParentAndPupilViews,
				command.SpecialistBaseChangeType,
				command.LocalAuthorityPlacements,
				command.IntegrationWithSchoolCommunity,
				command.LargeSpecialistBaseJustification,
				command.EligibleForInterventionMeasures,
				command.EligibleForInterventionMeasuresReason,
				command.ContinueMeetIndependentSchoolStandards,
				command.NotMeetIndependentSchoolStandardsReason,
				command.ContinueComplyWithFireSafetyOrder,
				command.NotComplyWithFireSafetyOrderReason,
				command.SenMainstreamPupilPlaceChangeType,
				command.PublicSectorEqualityDutyStatement,
				command.PsedImpactMitigation,
				command.PupilEquityConsiderations,
				command.LandTransactionProposalRequired,
				command.LandTransactionProposalSubmitted,
				command.LandTransactionProposalNotSubmittedReason,
				command.PlanningPermissionRequired,
				command.PlanningPermissionObtained,
				command.PlanningPermissionNotObtainedReason,
				command.FundingRequired,
				command.FundingSecured,
				command.FundingDetails
			});
		}
	}
}
