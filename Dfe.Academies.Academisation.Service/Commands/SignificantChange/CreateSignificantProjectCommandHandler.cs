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
		private const int MaxNarrativeLength = 5000;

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

			List<SignificantChangeApplicationImportError> supplementaryErrors = ValidateSupplementary(command);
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

		private static List<SignificantChangeApplicationImportError> ValidateSupplementary(CreateSignificantProjectCommand command)
		{
			var errors = new List<SignificantChangeApplicationImportError>();

			void ValidateNarrative(string propertyName, string? value)
			{
				if (value is not null && value.Length > MaxNarrativeLength)
				{
					errors.Add(new SignificantChangeApplicationImportError(
						propertyName,
						"MAX_LENGTH_EXCEEDED",
						$"{propertyName} exceeds the maximum length.",
						$"<= {MaxNarrativeLength} characters",
						value.Length));
				}
			}

			void ValidateFileIds(string propertyName, List<string>? values)
			{
				if (values is null)
				{
					return;
				}

				for (int index = 0; index < values.Count; index++)
				{
					string? value = values[index];
					if (value is not null && value.Length > MaxNarrativeLength)
					{
						errors.Add(new SignificantChangeApplicationImportError(
							$"{propertyName}[{index}]",
							"MAX_LENGTH_EXCEEDED",
							$"{propertyName}[{index}] exceeds the maximum length.",
							$"<= {MaxNarrativeLength} characters",
							value.Length));
					}
				}
			}

			ValidateNarrative(nameof(command.SubmittedByEmail), command.SubmittedByEmail);
			ValidateNarrative(nameof(command.SubmittedByFullName), command.SubmittedByFullName);
			ValidateNarrative(nameof(command.ProposedAdmissionsChanges), command.ProposedAdmissionsChanges);
			ValidateFileIds(nameof(command.DraftAdmissionsArrangementsFileIds), command.DraftAdmissionsArrangementsFileIds);
			ValidateNarrative(nameof(command.ConsultationOutcomesSummary), command.ConsultationOutcomesSummary);
			ValidateFileIds(nameof(command.ConsultationEvidenceFileIds), command.ConsultationEvidenceFileIds);
			ValidateNarrative(nameof(command.LocalAuthorityObjections), command.LocalAuthorityObjections);
			ValidateFileIds(nameof(command.NoLocalAuthorityObjectionsEvidenceFileIds), command.NoLocalAuthorityObjectionsEvidenceFileIds);
			ValidateFileIds(nameof(command.ReligiousBodyConsentSecuredEvidenceFileIds), command.ReligiousBodyConsentSecuredEvidenceFileIds);
			ValidateNarrative(nameof(command.ReligiousBodyConsentNotSecuredReason), command.ReligiousBodyConsentNotSecuredReason);
			ValidateNarrative(nameof(command.RemovingSixthForm), command.RemovingSixthForm);
			ValidateNarrative(nameof(command.SpecialistBaseParentalEngagement), command.SpecialistBaseParentalEngagement);
			ValidateNarrative(nameof(command.OfstedOutcomeIfKnown), command.OfstedOutcomeIfKnown);
			ValidateNarrative(nameof(command.SenProvision), command.SenProvision);
			ValidateNarrative(nameof(command.SignificantChangeDescriptionAndRationale), command.SignificantChangeDescriptionAndRationale);
			ValidateNarrative(nameof(command.SpecialistBaseCurriculumOffer), command.SpecialistBaseCurriculumOffer);
			ValidateNarrative(nameof(command.SpecialistBasePupilOutcomesAndProgress), command.SpecialistBasePupilOutcomesAndProgress);
			ValidateNarrative(nameof(command.LocalAreaSendPlanIntegration), command.LocalAreaSendPlanIntegration);
			ValidateNarrative(nameof(command.SatelliteSiteChangeType), command.SatelliteSiteChangeType);
			ValidateNarrative(nameof(command.SatelliteSiteUse), command.SatelliteSiteUse);
			ValidateNarrative(nameof(command.SatelliteSiteAdmissionChangesReason), command.SatelliteSiteAdmissionChangesReason);
			ValidateNarrative(nameof(command.SatelliteSitePupilMovementReason), command.SatelliteSitePupilMovementReason);
			ValidateNarrative(nameof(command.SatelliteSiteFacilitiesUse), command.SatelliteSiteFacilitiesUse);
			ValidateNarrative(nameof(command.SatelliteSiteAccessibilityReason), command.SatelliteSiteAccessibilityReason);
			ValidateNarrative(nameof(command.SatelliteSiteCapacityReason), command.SatelliteSiteCapacityReason);
			ValidateNarrative(nameof(command.SatelliteSiteCurriculumSuitabilityReason), command.SatelliteSiteCurriculumSuitabilityReason);
			ValidateNarrative(nameof(command.GovernanceAndLeadership), command.GovernanceAndLeadership);
			ValidateNarrative(nameof(command.SatelliteSiteProvisionManagement), command.SatelliteSiteProvisionManagement);
			ValidateNarrative(nameof(command.SatelliteSiteSafeguardingResponsibility), command.SatelliteSiteSafeguardingResponsibility);
			ValidateNarrative(nameof(command.SatelliteSiteMainstreamSupportReason), command.SatelliteSiteMainstreamSupportReason);
			ValidateNarrative(nameof(command.SatelliteSiteAccommodationAgreementReason), command.SatelliteSiteAccommodationAgreementReason);
			ValidateNarrative(nameof(command.SatelliteSiteParentAndPupilViews), command.SatelliteSiteParentAndPupilViews);
			ValidateNarrative(nameof(command.SpecialistBaseChangeType), command.SpecialistBaseChangeType);
			ValidateNarrative(nameof(command.LocalAuthorityPlacements), command.LocalAuthorityPlacements);
			ValidateNarrative(nameof(command.IntegrationWithSchoolCommunity), command.IntegrationWithSchoolCommunity);
			ValidateNarrative(nameof(command.LargeSpecialistBaseJustification), command.LargeSpecialistBaseJustification);
			ValidateNarrative(nameof(command.EligibleForInterventionMeasuresReason), command.EligibleForInterventionMeasuresReason);
			ValidateNarrative(nameof(command.NotMeetIndependentSchoolStandardsReason), command.NotMeetIndependentSchoolStandardsReason);
			ValidateNarrative(nameof(command.NotComplyWithFireSafetyOrderReason), command.NotComplyWithFireSafetyOrderReason);
			ValidateNarrative(nameof(command.SenMainstreamPupilPlaceChangeType), command.SenMainstreamPupilPlaceChangeType);
			ValidateNarrative(nameof(command.PublicSectorEqualityDutyStatement), command.PublicSectorEqualityDutyStatement);
			ValidateNarrative(nameof(command.PsedImpactMitigation), command.PsedImpactMitigation);
			ValidateNarrative(nameof(command.PupilEquityConsiderations), command.PupilEquityConsiderations);
			ValidateNarrative(nameof(command.LandTransactionProposalNotSubmittedReason), command.LandTransactionProposalNotSubmittedReason);
			ValidateNarrative(nameof(command.PlanningPermissionNotObtainedReason), command.PlanningPermissionNotObtainedReason);
			ValidateNarrative(nameof(command.FundingDetails), command.FundingDetails);

			return errors;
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
