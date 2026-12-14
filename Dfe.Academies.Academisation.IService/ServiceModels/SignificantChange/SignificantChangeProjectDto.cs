using Dfe.Academies.Academisation.Domain.Core.SignificantChange;
using Dfe.Academies.Academisation.Domain.SignificantChange;

namespace Dfe.Academies.Academisation.IService.ServiceModels.SignificantChange;

public class SignificantChangeProjectDto
{
	public int Id { get; set; }
	public int Urn { get; set; }
	public string SchoolName { get; set; } = string.Empty;
	public byte Tier { get; set; }
	public string TrustName { get; set; } = string.Empty;
	public string TrustUkprn { get; set; } = string.Empty;
	public Guid? AssignedUserId { get; set; }
	public string? AssignedUserFullName { get; set; }
	public string? AssignedUserEmailAddress { get; set; }
	public string TypeOfSignificantChange { get; set; } = string.Empty;
	public string? ApplicationId { get; set; }
	public string? ApplicationReference { get; set; }
	public SignificantChangeApplicationImportStatus ApplicationImportStatus { get; set; } = SignificantChangeApplicationImportStatus.NotAttempted;
	public SignificantChangeApplicationInformationResponse ApplicationInformation { get; set; } = new();
	public int? SignificantChangeApplicationImportLogId { get; set; }
	public int? ValidationErrorCount { get; set; }
	public string? LocalAuthorityName { get; set; }
	public string? RegionName { get; set; }
	public string? CompaniesHouseNumber { get; set; }
	public string Status { get; set; } = string.Empty;
	public bool? TrustConsultedStakeholders { get; set; }
	public string? TrustConsultedStakeholdersNotConsultedReason { get; set; }
	public ConsultationDurationAnswer? ConsultationLastedMinimumThreeWeeks { get; set; }
	public string? ConsultationDurationNotMetReason { get; set; }
	public string ConsultationDurationTaskStatus { get; set; } = string.Empty;


	public bool? AdmissionsVariationRequired { get; set; }
	public string? AdmissionsVariationSupportingEvidence { get; set; }
	public bool? AdmissionsVariationLocalAuthoritySupportive { get; set; }
	public string? AdmissionsVariationLocalAuthoritySupportiveAdditionalInformation { get; set; }
	public bool? AdmissionsVariationPupilPlacePlanningSupportive { get; set; }
	public string? AdmissionsVariationPupilPlacePlanningSupportiveAdditionalInformation { get; set; }
	public bool? AdmissionsVariationAdmissionsTeamSupportive { get; set; }
	public string? AdmissionsVariationAdmissionsTeamSupportiveAdditionalInformation { get; set; }
	public string AdmissionsVariationTaskStatus { get; set; } = string.Empty;

	public FundingAnswer? FundingAnswer { get; set; }
	public string? FundingAdditionalInformation { get; set; }
	public string? FundingSupportingEvidence { get; set; }
	public string FundingTaskStatus { get; set; } = string.Empty;
	public bool? LocalAuthorityRaisedObjections { get; set; }
	public string? LocalAuthorityObjectionsFurtherInformation { get; set; }
	public string? SupportingEvidenceLink { get; set; }
	public string LocalAuthorityObjectionsTaskStatus { get; set; } = string.Empty;
	public HqtfConsiderationAnswer? HqtfConsiderationAnswer { get; set; }
	public string? HqtfConsiderationAdditionalInformation { get; set; }
	public string? HqtfConsiderationSupportingEvidence { get; set; }
	public string HqtfConsiderationTaskStatus { get; set; } = string.Empty;
	public bool? FhaRisksOrIssuesRaised { get; set; }
	public string? FhaRisksOrIssuesRaisedAdditionalInformation { get; set; }
	public string? FhaRisksOrIssuesRaisedSupportingEvidence { get; set; }
	public string FhaRisksOrIssuesRaisedTaskStatus { get; set; } = string.Empty;
	public string EqualitiesTaskStatus { get; set; } = string.Empty;
	public bool? EqualitiesImpactAssessmentCompleted { get; set; }
	public string? EqualitiesImpactAssessmentNoReason { get; set; }
	public string? EqualitiesImpactIdentified { get; set; }
	public string? EqualitiesLikelyDetails { get; set; }
	public string? EqualitiesSomeImpactDetails { get; set; }
	public string? EqualitiesImpactSupportingEvidence { get; set; }
	public YesNoNotApplicableAnswer? TrustConsultedReligiousBody { get; set; }
	public string? TrustConsultedReligiousBodyNotConsultedReason { get; set; }
	public YesNoNotApplicableAnswer? ReligiousBodyRaisedObjection { get; set; }
	public string? ReligiousBodyRaisedObjectionReason { get; set; }
	public YesNoNotApplicableAnswer? ReligiousBodyConsentGranted { get; set; }
	public string? ReligiousBodyConsentNotGrantedReason { get; set; }
	public string? ReligiousBodySupportingEvidence { get; set; }
	public string ReligiousBodyConsultationTaskStatus { get; set; } = string.Empty;
	public bool? WereThereAnyObjectionsRaised { get; set; }
	public string? StakeholderObjectionsDetails { get; set; }
	public YesNoNotApplicableAnswer? RelevantStakeholdersNotifiedOfAdmissionsChanges { get; set; }
	public string? RelevantStakeholdersNotifiedOfAdmissionsChangesReason { get; set; }
	public string? OtherStakeholderEngagementSupportingEvidence { get; set; }
	public string OtherStakeholderEngagementTaskStatus { get; set; } = string.Empty;
	public DateTime? ProposedDecisionDate { get; set; }
	public DateTime? ProposedChangeDate { get; set; }
	public string ConfirmProjectDatesTaskStatus { get; set; } = string.Empty;
	public string? LandTransactionApplication { get; set; }
	public string? LandTransactionApplicationAdditionalInfo { get; set; }
	public string? LandTransactionConsent { get; set; }
	public string? LandTransactionConsentAdditionalInfo { get; set; }
	public string? LandTransactionSupportingEvidence { get; set; }
	public string LandTransactionTaskStatus { get; set; } = string.Empty;
	public PlanningPermissionAnswer PlanningPermission { get; set; }
	public string? PlanningPermissionAdditionalInformation { get; set; }
	public string? PlanningPermissionSupportingEvidence { get; set; }
	public string PlanningPermissionTaskStatus { get; set; } = string.Empty;
	public DateTime? OfstedInspectionDate { get; set; }
	public bool? MeetsOfstedStandards { get; set; }
	public string? OfstedAdditionalInformation { get; set; }
	public string? OfstedSupportingEvidence { get; set; }
	public string OfstedTaskStatus { get; set; } = string.Empty;
	public AdmissionsVariationRecommendationAnswer? AdmissionsVariationRecommendation { get; set; }
	public string AdmissionsVariationRecommendationTaskStatus { get; set; } = string.Empty;
	public string RecommendationTaskStatus { get; set; } = string.Empty;
	public Recommendation? Recommendation { get; set; }
	public string? RecommendationMoreInformation { get; set; }
	public string? RegionsGroupClearance { get; set; }
	public string? TrustRegulationClearance { get; set; }
	public string ClearanceTaskStatus { get; set; } = string.Empty;
	public YesNoNotApplicableAnswer? SpecialSchoolSatelliteConsiderationsMeetRequirements { get; set; }
	public string? SpecialSchoolSatelliteConsiderationsAdditionalInformation { get; set; }
	public string? SpecialSchoolSatelliteConsiderationsSupportingEvidence { get; set; }
	public string SpecialSchoolSatelliteConsiderationsTaskStatus { get; set; } = string.Empty;
	public YesNoNotApplicableAnswer? SatelliteSiteArrangementAnswer { get; set; }
	public string? SatelliteSiteArrangementAdditionalInformation { get; set; }
	public string? SatelliteSiteArrangementSupportingEvidence { get; set; }
	public string SatelliteSiteArrangementTaskStatus { get; set; } = string.Empty;
	public YesNoNotApplicableAnswer? MainstreamSchoolSatelliteConsiderationsMeetRequirements { get; set; }
	public string? MainstreamSchoolSatelliteConsiderationsAdditionalInformation { get; set; }
	public string? MainstreamSchoolSatelliteConsiderationsSupportingEvidence { get; set; }
	public string MainstreamSchoolSatelliteConsiderationsTaskStatus { get; set; } = string.Empty;
	public YesNoNotApplicableAnswer? SpecialistBaseConsiderationsMeetRequirements { get; set; }
	public string? SpecialistBaseConsiderationsAdditionalInformation { get; set; }
	public string? SpecialistBaseConsiderationsSupportingEvidence { get; set; }
	public string SpecialistBaseConsiderationsTaskStatus { get; set; } = string.Empty;
	public YesNoNotApplicableAnswer? TrustExperienceAndGovernanceAnswer { get; set; }
	public string? TrustExperienceAndGovernanceAdditionalInformation { get; set; }
	public string? TrustExperienceAndGovernanceSupportingEvidence { get; set; }
	public string TrustExperienceAndGovernanceTaskStatus { get; set; } = string.Empty;
	public YesNoNotApplicableAnswer? LocalSenPlansConflict { get; set; }
	public string? LocalSenPlansAdditionalInformation { get; set; }
	public string? LocalSenPlansSupportingEvidence { get; set; }
	public string LocalSenPlansTaskStatus { get; set; } = string.Empty;
	public YesNoNotApplicableAnswer? ImpactOnSenProvisionImprovesProvision { get; set; }
	public string? ImpactOnSenProvisionAdditionalInformation { get; set; }
	public string? ImpactOnSenProvisionSupportingEvidence { get; set; }
	public string ImpactOnSenProvisionTaskStatus { get; set; } = string.Empty;
	public YesNoNotApplicableAnswer? AcademyPerformanceConcernsAnswer { get; set; }
	public string? AcademyPerformanceConcernsAdditionalInformation { get; set; }
	public string? AcademyPerformanceConcernsSupportingEvidence { get; set; }
	public string AcademyPerformanceConcernsTaskStatus { get; set; } = string.Empty;
	public SignificantChangeSubtype? Subtype { get; set; }

}
