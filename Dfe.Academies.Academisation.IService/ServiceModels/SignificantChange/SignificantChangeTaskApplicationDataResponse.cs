using Dfe.Academies.Academisation.Domain.SignificantChange;

namespace Dfe.Academies.Academisation.IService.ServiceModels.SignificantChange;

public class SignificantChangeProjectDatesApplicationDataResponse
{
	public SignificantChangeApplicationImportGroupStatus ImportStatus { get; set; }
	public DateOnly? SignificantChangeDate { get; set; }
	public bool? SignificantChangeAlreadyMade { get; set; }
}

public class SignificantChangeAdmissionsVariationApplicationDataResponse
{
	public SignificantChangeApplicationImportGroupStatus ImportStatus { get; set; }
	public DateOnly? SignificantChangeDate { get; set; }
	public bool? RequestAdmissionsVariation { get; set; }
	public string? ProposedAdmissionsChanges { get; set; }
	public List<string>? DraftAdmissionsArrangementsFileIds { get; set; }
	public bool? NewSixthFormWithoutExternalPan { get; set; }
}

public class SignificantChangeConsultationApplicationDataResponse
{
	public SignificantChangeApplicationImportGroupStatus ImportStatus { get; set; }
	public bool? ThreeWeekConsultationCompleted { get; set; }
	public DateOnly? ConsultationStartDate { get; set; }
	public DateOnly? ConsultationEndDate { get; set; }
	public string? ConsultationOutcomesSummary { get; set; }
	public List<string>? ConsultationEvidenceFileIds { get; set; }
}

public class SignificantChangeLocalAuthorityObjectionsApplicationDataResponse
{
	public SignificantChangeApplicationImportGroupStatus ImportStatus { get; set; }
	public bool? LocalAuthorityRaisedAnyObjections { get; set; }
	public string? LocalAuthorityObjections { get; set; }
	public List<string>? NoLocalAuthorityObjectionsEvidenceFileIds { get; set; }
}

public class SignificantChangeReligiousBodyConsultationApplicationDataResponse
{
	public SignificantChangeApplicationImportGroupStatus ImportStatus { get; set; }
	public bool? ReligiousBodyConsentRequired { get; set; }
	public bool? ReligiousBodyConsentSecured { get; set; }
	public List<string>? ReligiousBodyConsentSecuredEvidenceFileIds { get; set; }
	public string? ReligiousBodyConsentNotSecuredReason { get; set; }
}

public class SignificantChangeOtherStakeholderEngagementApplicationDataResponse
{
	public SignificantChangeApplicationImportGroupStatus ImportStatus { get; set; }
	public string? ConsultationOutcomesSummary { get; set; }
	public string? ProposedAdmissionsChanges { get; set; }
	public string? RemovingSixthForm { get; set; }
	public string? SpecialistBaseParentalEngagement { get; set; }
}

public class SignificantChangeOfstedApplicationDataResponse
{
	public SignificantChangeApplicationImportGroupStatus ImportStatus { get; set; }
	public bool? InspectionInLastTwoMonths { get; set; }
	public string? OfstedOutcomeIfKnown { get; set; }
}

public class SignificantChangeImpactOnSenProvisionApplicationDataResponse
{
	public SignificantChangeApplicationImportGroupStatus ImportStatus { get; set; }
	public bool? ChangeImpactSenProvision { get; set; }
	public string? SenProvision { get; set; }
	public string? SignificantChangeDescriptionAndRationale { get; set; }
	public string? SenMainstreamPupilPlaceChangeType { get; set; }
	public string? SpecialistBaseCurriculumOffer { get; set; }
	public string? SpecialistBasePupilOutcomesAndProgress { get; set; }
}

public class SignificantChangeLocalSenPlansApplicationDataResponse
{
	public SignificantChangeApplicationImportGroupStatus ImportStatus { get; set; }
	public string? LocalAreaSendPlanIntegration { get; set; }
	public string? SenProvision { get; set; }
}

public abstract class SignificantChangeSatelliteSiteCoreApplicationDataResponse
{
	public SignificantChangeApplicationImportGroupStatus ImportStatus { get; set; }
	public string? SatelliteSiteChangeType { get; set; }
	public string? SignificantChangeDescriptionAndRationale { get; set; }
	public string? SatelliteSiteUse { get; set; }
	public string? SatelliteSiteAdmissionChangesReason { get; set; }
	public string? SatelliteSitePupilMovementReason { get; set; }
	public string? SatelliteSiteFacilitiesUse { get; set; }
	public string? SatelliteSiteAccessibilityReason { get; set; }
	public string? SatelliteSiteCapacityReason { get; set; }
	public string? SatelliteSiteCurriculumSuitabilityReason { get; set; }
	public string? GovernanceAndLeadership { get; set; }
}

public class SignificantChangeSatelliteSiteArrangementApplicationDataResponse
	: SignificantChangeSatelliteSiteCoreApplicationDataResponse
{
}

public class SignificantChangeSpecialSchoolSatelliteConsiderationsApplicationDataResponse
	: SignificantChangeSatelliteSiteCoreApplicationDataResponse
{
	public string? SenProvision { get; set; }
}

public class SignificantChangeMainstreamSchoolSatelliteConsiderationsApplicationDataResponse
{
	public SignificantChangeApplicationImportGroupStatus ImportStatus { get; set; }
	public bool? SatelliteSiteUsedForSpecialSchoolProvision { get; set; }
	public string? SatelliteSiteProvisionManagement { get; set; }
	public string? SatelliteSiteSafeguardingResponsibility { get; set; }
	public string? SatelliteSiteMainstreamSupportReason { get; set; }
	public string? SatelliteSiteAccommodationAgreementReason { get; set; }
	public string? SatelliteSiteParentAndPupilViews { get; set; }
	public string? SatelliteSiteFacilitiesUse { get; set; }
	public string? SenProvision { get; set; }
	public string? SatelliteSiteUse { get; set; }
	public string? SatelliteSiteAdmissionChangesReason { get; set; }
	public string? SatelliteSitePupilMovementReason { get; set; }
	public string? SatelliteSiteCurriculumSuitabilityReason { get; set; }
}

public class SignificantChangeTrustExperienceAndGovernanceApplicationDataResponse
{
	public SignificantChangeApplicationImportGroupStatus ImportStatus { get; set; }
	public string? GovernanceAndLeadership { get; set; }
	public string? SignificantChangeDescriptionAndRationale { get; set; }
}

public class SignificantChangeSpecialistBaseConsiderationsApplicationDataResponse
{
	public SignificantChangeApplicationImportGroupStatus ImportStatus { get; set; }
	public string? SpecialistBaseChangeType { get; set; }
	public string? SignificantChangeDescriptionAndRationale { get; set; }
	public string? SenProvision { get; set; }
	public string? GovernanceAndLeadership { get; set; }
	public string? LocalAuthorityPlacements { get; set; }
	public string? SpecialistBaseCurriculumOffer { get; set; }
	public string? SpecialistBaseParentalEngagement { get; set; }
	public string? SpecialistBasePupilOutcomesAndProgress { get; set; }
	public string? IntegrationWithSchoolCommunity { get; set; }
	public string? LargeSpecialistBaseJustification { get; set; }
	public string? LocalAreaSendPlanIntegration { get; set; }
}

public class SignificantChangeAcademyPerformanceConcernsApplicationDataResponse
{
	public SignificantChangeApplicationImportGroupStatus ImportStatus { get; set; }
	public bool? EligibleForInterventionMeasures { get; set; }
	public string? EligibleForInterventionMeasuresReason { get; set; }
	public bool? ContinueMeetIndependentSchoolStandards { get; set; }
	public string? NotMeetIndependentSchoolStandardsReason { get; set; }
	public bool? ContinueComplyWithFireSafetyOrder { get; set; }
	public string? NotComplyWithFireSafetyOrderReason { get; set; }
	public string? SenMainstreamPupilPlaceChangeType { get; set; }
	public string? SenProvision { get; set; }
}

public class SignificantChangePublicSectorEqualityDutyApplicationDataResponse
{
	public SignificantChangeApplicationImportGroupStatus ImportStatus { get; set; }
	public string? PublicSectorEqualityDutyStatement { get; set; }
	public string? PsedImpactMitigation { get; set; }
	public string? PupilEquityConsiderations { get; set; }
}

public class SignificantChangeLandTransactionApplicationDataResponse
{
	public SignificantChangeApplicationImportGroupStatus ImportStatus { get; set; }
	public bool? LandTransactionProposalRequired { get; set; }
	public bool? LandTransactionProposalSubmitted { get; set; }
	public string? LandTransactionProposalNotSubmittedReason { get; set; }
}

public class SignificantChangePlanningPermissionApplicationDataResponse
{
	public SignificantChangeApplicationImportGroupStatus ImportStatus { get; set; }
	public bool? PlanningPermissionRequired { get; set; }
	public bool? PlanningPermissionObtained { get; set; }
	public string? PlanningPermissionNotObtainedReason { get; set; }
}

public class SignificantChangeFundingApplicationDataResponse
{
	public SignificantChangeApplicationImportGroupStatus ImportStatus { get; set; }
	public bool? FundingRequired { get; set; }
	public bool? FundingSecured { get; set; }
	public string? FundingDetails { get; set; }
}
