using Dfe.Academies.Academisation.Core;
using Dfe.Academies.Academisation.Core.Utils;
using Dfe.Academies.Academisation.Domain.SignificantChange;
using Dfe.Academies.Academisation.IService.Query;
using Dfe.Academies.Academisation.IService.ServiceModels.SignificantChange;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Dfe.Academies.Academisation.Service.Commands.SignificantChange
{
	public class CreateSignificantProjectCommandHandler(ISignificantChangeProjectRepository significantChangeProjectRepository, IAcademiesQueryService academiesQueryService, IDateTimeProvider dateTimeProvider, ILogger<CreateSignificantProjectCommandHandler> logger)
		: IRequestHandler<CreateSignificantProjectCommand, CreateResult>
	{
		public async Task<CreateResult> Handle(CreateSignificantProjectCommand command, CancellationToken cancellationToken)
		{

			var trust = await academiesQueryService.GetTrust(command.TrustUkprn);
			if (trust is null)
			{
				logger.LogWarning("Trust with UKPRN {Ukprn} not found", command.TrustUkprn);
				return new CreateValidationErrorResult([new ValidationError("TrustUkprn", "Trust with UKPRN {Ukprn} not found")]);
			}

			var establishment = await academiesQueryService.GetEstablishment(command.Urn);
			if (establishment is null)
			{
				logger.LogWarning("School with URN {Urn} not found", command.Urn);
				return new CreateValidationErrorResult([new ValidationError("Urn", $"School with URN {command.Urn} not found")]);
			}
			
			var significantChangeProject = SignificantChangeProject.Create(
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
				dateTimeProvider.Now);

			significantChangeProject.SetTrustApplication(new SignificantChangeTrustApplication
			{
				ApplicationId = command.ApplicationId,
				ApplicationReference = command.ApplicationReference,
				SubmittedByUserId = command.SubmittedByUserId,
				SubmittedByEmail = command.SubmittedByEmail,
				SubmittedByFullName = command.SubmittedByFullName,
				SubmittedOn = command.SubmittedOn,
				SignificantChangeDate = command.SignificantChangeDate,
				SignificantChangeAlreadyMade = command.SignificantChangeAlreadyMade,
				RequestAdmissionsVariation = command.RequestAdmissionsVariation,
				ProposedAdmissionsChanges = command.ProposedAdmissionsChanges,
				DraftAdmissionsArrangementsFileIds = command.DraftAdmissionsArrangementsFileIds,
				NewSixthFormWithoutExternalPan = command.NewSixthFormWithoutExternalPan,
				ThreeWeekConsultationCompleted = command.ThreeWeekConsultationCompleted,
				ConsultationStartDate = command.ConsultationStartDate,
				ConsultationEndDate = command.ConsultationEndDate,
				ConsultationOutcomesSummary = command.ConsultationOutcomesSummary,
				ConsultationEvidenceFileIds = command.ConsultationEvidenceFileIds,
				LocalAuthorityRaisedAnyObjections = command.LocalAuthorityRaisedAnyObjections,
				LocalAuthorityObjections = command.LocalAuthorityObjections,
				NoLocalAuthorityObjectionsEvidenceFileIds = command.NoLocalAuthorityObjectionsEvidenceFileIds,
				ReligiousBodyConsentRequired = command.ReligiousBodyConsentRequired,
				ReligiousBodyConsentSecured = command.ReligiousBodyConsentSecured,
				ReligiousBodyConsentSecuredEvidenceFileIds = command.ReligiousBodyConsentSecuredEvidenceFileIds,
				ReligiousBodyConsentNotSecuredReason = command.ReligiousBodyConsentNotSecuredReason,
				RemovingSixthForm = command.RemovingSixthForm,
				SpecialistBaseParentalEngagement = command.SpecialistBaseParentalEngagement,
				InspectionInLastTwoMonths = command.InspectionInLastTwoMonths,
				OfstedOutcomeIfKnown = command.OfstedOutcomeIfKnown,
				ChangeImpactSenProvision = command.ChangeImpactSenProvision,
				SenProvision = command.SenProvision,
				SignificantChangeDescriptionAndRationale = command.SignificantChangeDescriptionAndRationale,
				SpecialistBaseCurriculumOffer = command.SpecialistBaseCurriculumOffer,
				SpecialistBasePupilOutcomesAndProgress = command.SpecialistBasePupilOutcomesAndProgress,
				LocalAreaSendPlanIntegration = command.LocalAreaSendPlanIntegration,
				SatelliteSiteChangeType = command.SatelliteSiteChangeType,
				SatelliteSiteUse = command.SatelliteSiteUse,
				SatelliteSiteAdmissionChangesReason = command.SatelliteSiteAdmissionChangesReason,
				SatelliteSitePupilMovementReason = command.SatelliteSitePupilMovementReason,
				SatelliteSiteFacilitiesUse = command.SatelliteSiteFacilitiesUse,
				SatelliteSiteAccessibilityReason = command.SatelliteSiteAccessibilityReason,
				SatelliteSiteCapacityReason = command.SatelliteSiteCapacityReason,
				SatelliteSiteCurriculumSuitabilityReason = command.SatelliteSiteCurriculumSuitabilityReason,
				GovernanceAndLeadership = command.GovernanceAndLeadership,
				SatelliteSiteUsedForSpecialSchoolProvision = command.SatelliteSiteUsedForSpecialSchoolProvision,
				SatelliteSiteProvisionManagement = command.SatelliteSiteProvisionManagement,
				SatelliteSiteSafeguardingResponsibility = command.SatelliteSiteSafeguardingResponsibility,
				SatelliteSiteMainstreamSupportReason = command.SatelliteSiteMainstreamSupportReason,
				SatelliteSiteAccommodationAgreementReason = command.SatelliteSiteAccommodationAgreementReason,
				SatelliteSiteParentAndPupilViews = command.SatelliteSiteParentAndPupilViews,
				SpecialistBaseChangeType = command.SpecialistBaseChangeType,
				LocalAuthorityPlacements = command.LocalAuthorityPlacements,
				IntegrationWithSchoolCommunity = command.IntegrationWithSchoolCommunity,
				LargeSpecialistBaseJustification = command.LargeSpecialistBaseJustification,
				EligibleForInterventionMeasures = command.EligibleForInterventionMeasures,
				EligibleForInterventionMeasuresReason = command.EligibleForInterventionMeasuresReason,
				ContinueMeetIndependentSchoolStandards = command.ContinueMeetIndependentSchoolStandards,
				NotMeetIndependentSchoolStandardsReason = command.NotMeetIndependentSchoolStandardsReason,
				ContinueComplyWithFireSafetyOrder = command.ContinueComplyWithFireSafetyOrder,
				NotComplyWithFireSafetyOrderReason = command.NotComplyWithFireSafetyOrderReason,
				SenMainstreamPupilPlaceChangeType = command.SenMainstreamPupilPlaceChangeType,
				PublicSectorEqualityDutyStatement = command.PublicSectorEqualityDutyStatement,
				PsedImpactMitigation = command.PsedImpactMitigation,
				PupilEquityConsiderations = command.PupilEquityConsiderations,
				LandTransactionProposalRequired = command.LandTransactionProposalRequired,
				LandTransactionProposalSubmitted = command.LandTransactionProposalSubmitted,
				LandTransactionProposalNotSubmittedReason = command.LandTransactionProposalNotSubmittedReason,
				PlanningPermissionRequired = command.PlanningPermissionRequired,
				PlanningPermissionObtained = command.PlanningPermissionObtained,
				PlanningPermissionNotObtainedReason = command.PlanningPermissionNotObtainedReason,
				FundingRequired = command.FundingRequired,
				FundingSecured = command.FundingSecured,
				FundingDetails = command.FundingDetails
			});

			significantChangeProjectRepository.Insert(significantChangeProject);
			await significantChangeProjectRepository.UnitOfWork.SaveChangesAsync(cancellationToken);

			return new CreateSuccessResult<SignificantChangeProjectResponse>(new SignificantChangeProjectResponse
			{
				Id = significantChangeProject.Id,
				Urn = significantChangeProject.Urn,
				SchoolName = significantChangeProject.SchoolName,
				Tier = significantChangeProject.Tier,
				TrustName = significantChangeProject.TrustName,
				TrustUkprn = significantChangeProject.TrustUkprn,
				TypeOfSignificantChange = significantChangeProject.TypeOfSignificantChange,
				Status = significantChangeProject.Status.ToString(),
				LocalAuthorityName = significantChangeProject.LocalAuthorityName,
				CompaniesHouseNumber = significantChangeProject.CompaniesHouseNumber,
				ApplicationId = significantChangeProject.TrustApplication.ApplicationId,
				ApplicationReference = significantChangeProject.TrustApplication.ApplicationReference
			});
		}

	}
}
