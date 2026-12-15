using Dfe.Academies.Academisation.Domain.SignificantChange;
using Dfe.Academies.Academisation.IService.ServiceModels.SignificantChange;
using Dfe.Academies.Academisation.Service.SignificantChange;

namespace Dfe.Academies.Academisation.Service.Queries.SignificantChange;

internal static class SignificantChangeTaskApplicationDataMapper
{
	internal static void Apply(
		SignificantChangeProjectGetByIdResponse response,
		IReadOnlyDictionary<string, SignificantChangeApplicationImportGroupStatus> groupStatuses)
	{
		SignificantChangeApplicationInformationResponse applicationInformation = response.ApplicationInformation ?? new SignificantChangeApplicationInformationResponse();

		response.ProjectDates.ApplicationData = new SignificantChangeProjectDatesApplicationDataResponse
		{
			ImportStatus = ResolveGroupStatus(response.ApplicationImportStatus, groupStatuses, SignificantChangeApplicationImportGroups.DecisionAndImplementationDates),
			SignificantChangeDate = applicationInformation.SignificantChangeDate,
			SignificantChangeAlreadyMade = applicationInformation.SignificantChangeAlreadyMade
		};

		var admissionsVariationData = new SignificantChangeAdmissionsVariationApplicationDataResponse
		{
			ImportStatus = ResolveGroupStatus(response.ApplicationImportStatus, groupStatuses, SignificantChangeApplicationImportGroups.AdmissionsVariation),
			SignificantChangeDate = applicationInformation.SignificantChangeDate,
			RequestAdmissionsVariation = applicationInformation.RequestAdmissionsVariation,
			ProposedAdmissionsChanges = applicationInformation.ProposedAdmissionsChanges,
			DraftAdmissionsArrangementsFileIds = applicationInformation.DraftAdmissionsArrangementsFileIds,
			NewSixthFormWithoutExternalPan = applicationInformation.NewSixthFormWithoutExternalPan
		};

		response.AdmissionsVariation.ApplicationData = admissionsVariationData;
		response.AdmissionsVariationRecommendation.ApplicationData = admissionsVariationData;

		response.ConsultationDuration.ApplicationData = new SignificantChangeConsultationApplicationDataResponse
		{
			ImportStatus = ResolveGroupStatus(response.ApplicationImportStatus, groupStatuses, SignificantChangeApplicationImportGroups.Consultation),
			ThreeWeekConsultationCompleted = applicationInformation.ThreeWeekConsultationCompleted,
			ConsultationStartDate = applicationInformation.ConsultationStartDate,
			ConsultationEndDate = applicationInformation.ConsultationEndDate,
			ConsultationOutcomesSummary = applicationInformation.ConsultationOutcomesSummary,
			ConsultationEvidenceFileIds = applicationInformation.ConsultationEvidenceFileIds
		};

		response.LocalAuthorityObjections.ApplicationData = new SignificantChangeLocalAuthorityObjectionsApplicationDataResponse
		{
			ImportStatus = ResolveGroupStatus(response.ApplicationImportStatus, groupStatuses, SignificantChangeApplicationImportGroups.LocalAuthorityObjections),
			LocalAuthorityRaisedAnyObjections = applicationInformation.LocalAuthorityRaisedAnyObjections,
			LocalAuthorityObjections = applicationInformation.LocalAuthorityObjections,
			NoLocalAuthorityObjectionsEvidenceFileIds = applicationInformation.NoLocalAuthorityObjectionsEvidenceFileIds
		};

		response.ReligiousBodyConsultation.ApplicationData = new SignificantChangeReligiousBodyConsultationApplicationDataResponse
		{
			ImportStatus = ResolveGroupStatus(response.ApplicationImportStatus, groupStatuses, SignificantChangeApplicationImportGroups.ReligiousBodies),
			ReligiousBodyConsentRequired = applicationInformation.ReligiousBodyConsentRequired,
			ReligiousBodyConsentSecured = applicationInformation.ReligiousBodyConsentSecured,
			ReligiousBodyConsentSecuredEvidenceFileIds = applicationInformation.ReligiousBodyConsentSecuredEvidenceFileIds,
			ReligiousBodyConsentNotSecuredReason = applicationInformation.ReligiousBodyConsentNotSecuredReason
		};

		response.OtherStakeholderEngagement.ApplicationData = new SignificantChangeOtherStakeholderEngagementApplicationDataResponse
		{
			ImportStatus = ResolveGroupStatus(response.ApplicationImportStatus, groupStatuses, SignificantChangeApplicationImportGroups.OtherStakeholderEngagement),
			ConsultationOutcomesSummary = applicationInformation.ConsultationOutcomesSummary,
			ProposedAdmissionsChanges = applicationInformation.ProposedAdmissionsChanges,
			RemovingSixthForm = applicationInformation.RemovingSixthForm,
			SpecialistBaseParentalEngagement = applicationInformation.SpecialistBaseParentalEngagement
		};

		response.OfstedInspection.ApplicationData = new SignificantChangeOfstedApplicationDataResponse
		{
			ImportStatus = ResolveGroupStatus(response.ApplicationImportStatus, groupStatuses, SignificantChangeApplicationImportGroups.Ofsted),
			InspectionInLastTwoMonths = applicationInformation.InspectionInLastTwoMonths,
			OfstedOutcomeIfKnown = applicationInformation.OfstedOutcomeIfKnown
		};

		response.ImpactOnSenProvision.ApplicationData = new SignificantChangeImpactOnSenProvisionApplicationDataResponse
		{
			ImportStatus = ResolveGroupStatus(response.ApplicationImportStatus, groupStatuses, SignificantChangeApplicationImportGroups.ImpactOnSenProvision),
			ChangeImpactSenProvision = applicationInformation.ChangeImpactSenProvision,
			SenProvision = applicationInformation.SenProvision,
			SignificantChangeDescriptionAndRationale = applicationInformation.SignificantChangeDescriptionAndRationale,
			SenMainstreamPupilPlaceChangeType = applicationInformation.SenMainstreamPupilPlaceChangeType,
			SpecialistBaseCurriculumOffer = applicationInformation.SpecialistBaseCurriculumOffer,
			SpecialistBasePupilOutcomesAndProgress = applicationInformation.SpecialistBasePupilOutcomesAndProgress
		};

		response.LocalSenPlans.ApplicationData = new SignificantChangeLocalSenPlansApplicationDataResponse
		{
			ImportStatus = ResolveGroupStatus(response.ApplicationImportStatus, groupStatuses, SignificantChangeApplicationImportGroups.LocalSenPlans),
			LocalAreaSendPlanIntegration = applicationInformation.LocalAreaSendPlanIntegration,
			SenProvision = applicationInformation.SenProvision
		};

		response.SatelliteSiteArrangement.ApplicationData = new SignificantChangeSatelliteSiteArrangementApplicationDataResponse
		{
			ImportStatus = ResolveGroupStatus(response.ApplicationImportStatus, groupStatuses, SignificantChangeApplicationImportGroups.SatelliteSiteArrangement),
			SatelliteSiteChangeType = applicationInformation.SatelliteSiteChangeType,
			SignificantChangeDescriptionAndRationale = applicationInformation.SignificantChangeDescriptionAndRationale,
			SatelliteSiteUse = applicationInformation.SatelliteSiteUse,
			SatelliteSiteAdmissionChangesReason = applicationInformation.SatelliteSiteAdmissionChangesReason,
			SatelliteSitePupilMovementReason = applicationInformation.SatelliteSitePupilMovementReason,
			SatelliteSiteFacilitiesUse = applicationInformation.SatelliteSiteFacilitiesUse,
			SatelliteSiteAccessibilityReason = applicationInformation.SatelliteSiteAccessibilityReason,
			SatelliteSiteCapacityReason = applicationInformation.SatelliteSiteCapacityReason,
			SatelliteSiteCurriculumSuitabilityReason = applicationInformation.SatelliteSiteCurriculumSuitabilityReason,
			GovernanceAndLeadership = applicationInformation.GovernanceAndLeadership
		};

		response.SpecialSchoolSatelliteConsiderations.ApplicationData = new SignificantChangeSpecialSchoolSatelliteConsiderationsApplicationDataResponse
		{
			ImportStatus = ResolveGroupStatus(response.ApplicationImportStatus, groupStatuses, SignificantChangeApplicationImportGroups.SpecialSchoolSatelliteConsiderations),
			SatelliteSiteChangeType = applicationInformation.SatelliteSiteChangeType,
			SignificantChangeDescriptionAndRationale = applicationInformation.SignificantChangeDescriptionAndRationale,
			SatelliteSiteUse = applicationInformation.SatelliteSiteUse,
			SatelliteSiteAdmissionChangesReason = applicationInformation.SatelliteSiteAdmissionChangesReason,
			SatelliteSitePupilMovementReason = applicationInformation.SatelliteSitePupilMovementReason,
			SatelliteSiteFacilitiesUse = applicationInformation.SatelliteSiteFacilitiesUse,
			SatelliteSiteAccessibilityReason = applicationInformation.SatelliteSiteAccessibilityReason,
			SatelliteSiteCapacityReason = applicationInformation.SatelliteSiteCapacityReason,
			SatelliteSiteCurriculumSuitabilityReason = applicationInformation.SatelliteSiteCurriculumSuitabilityReason,
			GovernanceAndLeadership = applicationInformation.GovernanceAndLeadership,
			SenProvision = applicationInformation.SenProvision
		};

		response.MainstreamSchoolSatelliteConsiderations.ApplicationData = new SignificantChangeMainstreamSchoolSatelliteConsiderationsApplicationDataResponse
		{
			ImportStatus = ResolveGroupStatus(response.ApplicationImportStatus, groupStatuses, SignificantChangeApplicationImportGroups.MainstreamSchoolSatelliteConsiderations),
			SatelliteSiteUsedForSpecialSchoolProvision = applicationInformation.SatelliteSiteUsedForSpecialSchoolProvision,
			SatelliteSiteProvisionManagement = applicationInformation.SatelliteSiteProvisionManagement,
			SatelliteSiteSafeguardingResponsibility = applicationInformation.SatelliteSiteSafeguardingResponsibility,
			SatelliteSiteMainstreamSupportReason = applicationInformation.SatelliteSiteMainstreamSupportReason,
			SatelliteSiteAccommodationAgreementReason = applicationInformation.SatelliteSiteAccommodationAgreementReason,
			SatelliteSiteParentAndPupilViews = applicationInformation.SatelliteSiteParentAndPupilViews,
			SatelliteSiteFacilitiesUse = applicationInformation.SatelliteSiteFacilitiesUse,
			SenProvision = applicationInformation.SenProvision,
			SatelliteSiteUse = applicationInformation.SatelliteSiteUse,
			SatelliteSiteAdmissionChangesReason = applicationInformation.SatelliteSiteAdmissionChangesReason,
			SatelliteSitePupilMovementReason = applicationInformation.SatelliteSitePupilMovementReason,
			SatelliteSiteCurriculumSuitabilityReason = applicationInformation.SatelliteSiteCurriculumSuitabilityReason
		};

		response.TrustExperienceAndGovernance.ApplicationData = new SignificantChangeTrustExperienceAndGovernanceApplicationDataResponse
		{
			ImportStatus = ResolveGroupStatus(response.ApplicationImportStatus, groupStatuses, SignificantChangeApplicationImportGroups.TrustExperienceAndGovernance),
			GovernanceAndLeadership = applicationInformation.GovernanceAndLeadership,
			SignificantChangeDescriptionAndRationale = applicationInformation.SignificantChangeDescriptionAndRationale
		};

		response.SpecialistBaseConsiderations.ApplicationData = new SignificantChangeSpecialistBaseConsiderationsApplicationDataResponse
		{
			ImportStatus = ResolveGroupStatus(response.ApplicationImportStatus, groupStatuses, SignificantChangeApplicationImportGroups.SpecialistBaseConsiderations),
			SpecialistBaseChangeType = applicationInformation.SpecialistBaseChangeType,
			SignificantChangeDescriptionAndRationale = applicationInformation.SignificantChangeDescriptionAndRationale,
			SenProvision = applicationInformation.SenProvision,
			GovernanceAndLeadership = applicationInformation.GovernanceAndLeadership,
			LocalAuthorityPlacements = applicationInformation.LocalAuthorityPlacements,
			SpecialistBaseCurriculumOffer = applicationInformation.SpecialistBaseCurriculumOffer,
			SpecialistBaseParentalEngagement = applicationInformation.SpecialistBaseParentalEngagement,
			SpecialistBasePupilOutcomesAndProgress = applicationInformation.SpecialistBasePupilOutcomesAndProgress,
			IntegrationWithSchoolCommunity = applicationInformation.IntegrationWithSchoolCommunity,
			LargeSpecialistBaseJustification = applicationInformation.LargeSpecialistBaseJustification,
			LocalAreaSendPlanIntegration = applicationInformation.LocalAreaSendPlanIntegration
		};

		response.AcademyPerformanceConcerns.ApplicationData = new SignificantChangeAcademyPerformanceConcernsApplicationDataResponse
		{
			ImportStatus = ResolveGroupStatus(response.ApplicationImportStatus, groupStatuses, SignificantChangeApplicationImportGroups.AcademyPerformanceConcerns),
			EligibleForInterventionMeasures = applicationInformation.EligibleForInterventionMeasures,
			EligibleForInterventionMeasuresReason = applicationInformation.EligibleForInterventionMeasuresReason,
			ContinueMeetIndependentSchoolStandards = applicationInformation.ContinueMeetIndependentSchoolStandards,
			NotMeetIndependentSchoolStandardsReason = applicationInformation.NotMeetIndependentSchoolStandardsReason,
			ContinueComplyWithFireSafetyOrder = applicationInformation.ContinueComplyWithFireSafetyOrder,
			NotComplyWithFireSafetyOrderReason = applicationInformation.NotComplyWithFireSafetyOrderReason,
			SenMainstreamPupilPlaceChangeType = applicationInformation.SenMainstreamPupilPlaceChangeType,
			SenProvision = applicationInformation.SenProvision
		};

		response.EqualitiesImpactAssessment.ApplicationData = new SignificantChangePublicSectorEqualityDutyApplicationDataResponse
		{
			ImportStatus = ResolveGroupStatus(response.ApplicationImportStatus, groupStatuses, SignificantChangeApplicationImportGroups.PublicSectorEqualityDuty),
			PublicSectorEqualityDutyStatement = applicationInformation.PublicSectorEqualityDutyStatement,
			PsedImpactMitigation = applicationInformation.PsedImpactMitigation,
			PupilEquityConsiderations = applicationInformation.PupilEquityConsiderations
		};

		response.LandTransaction.ApplicationData = new SignificantChangeLandTransactionApplicationDataResponse
		{
			ImportStatus = ResolveGroupStatus(response.ApplicationImportStatus, groupStatuses, SignificantChangeApplicationImportGroups.LandTransactionApplication),
			LandTransactionProposalRequired = applicationInformation.LandTransactionProposalRequired,
			LandTransactionProposalSubmitted = applicationInformation.LandTransactionProposalSubmitted,
			LandTransactionProposalNotSubmittedReason = applicationInformation.LandTransactionProposalNotSubmittedReason
		};

		response.PlanningPermission.ApplicationData = new SignificantChangePlanningPermissionApplicationDataResponse
		{
			ImportStatus = ResolveGroupStatus(response.ApplicationImportStatus, groupStatuses, SignificantChangeApplicationImportGroups.PlanningPermission),
			PlanningPermissionRequired = applicationInformation.PlanningPermissionRequired,
			PlanningPermissionObtained = applicationInformation.PlanningPermissionObtained,
			PlanningPermissionNotObtainedReason = applicationInformation.PlanningPermissionNotObtainedReason
		};

		response.Funding.ApplicationData = new SignificantChangeFundingApplicationDataResponse
		{
			ImportStatus = ResolveGroupStatus(response.ApplicationImportStatus, groupStatuses, SignificantChangeApplicationImportGroups.Funding),
			FundingRequired = applicationInformation.FundingRequired,
			FundingSecured = applicationInformation.FundingSecured,
			FundingDetails = applicationInformation.FundingDetails
		};
	}

	private static SignificantChangeApplicationImportGroupStatus ResolveGroupStatus(
		SignificantChangeApplicationImportStatus overallStatus,
		IReadOnlyDictionary<string, SignificantChangeApplicationImportGroupStatus> groupStatuses,
		string groupId)
	{
		if (groupStatuses.TryGetValue(groupId, out SignificantChangeApplicationImportGroupStatus status))
		{
			return status;
		}

		return overallStatus switch
		{
			SignificantChangeApplicationImportStatus.Succeeded => SignificantChangeApplicationImportGroupStatus.Succeeded,
			SignificantChangeApplicationImportStatus.Failed => SignificantChangeApplicationImportGroupStatus.Failed,
			SignificantChangeApplicationImportStatus.NotAttempted => SignificantChangeApplicationImportGroupStatus.NotAttempted,
			_ => SignificantChangeApplicationImportGroupStatus.NotAttempted
		};
	}
}
