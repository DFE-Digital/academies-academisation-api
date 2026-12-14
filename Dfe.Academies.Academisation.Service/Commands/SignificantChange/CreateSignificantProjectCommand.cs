using Dfe.Academies.Academisation.Core;
using MediatR;

namespace Dfe.Academies.Academisation.Service.Commands.SignificantChange
{
	public record CreateSignificantProjectCommand(int Urn, byte Tier, string Route, string TrustUkprn, string ApplicationId, string ApplicationReference)
		: IRequest<CreateResult>
	{
		public string? SourceMessageId { get; init; }
		public string? SourceMessageSchemaVersion { get; init; }
		public Guid? SubmittedByUserId { get; init; }
		public string? SubmittedByEmail { get; init; }
		public string? SubmittedByFullName { get; init; }
		public DateTimeOffset? SubmittedOn { get; init; }
		public DateOnly? SignificantChangeDate { get; init; }
		public bool? SignificantChangeAlreadyMade { get; init; }
		public bool? RequestAdmissionsVariation { get; init; }
		public string? ProposedAdmissionsChanges { get; init; }
		public List<string>? DraftAdmissionsArrangementsFileIds { get; init; }
		public bool? NewSixthFormWithoutExternalPan { get; init; }
		public bool? ThreeWeekConsultationCompleted { get; init; }
		public DateOnly? ConsultationStartDate { get; init; }
		public DateOnly? ConsultationEndDate { get; init; }
		public string? ConsultationOutcomesSummary { get; init; }
		public List<string>? ConsultationEvidenceFileIds { get; init; }
		public bool? LocalAuthorityRaisedAnyObjections { get; init; }
		public string? LocalAuthorityObjections { get; init; }
		public List<string>? NoLocalAuthorityObjectionsEvidenceFileIds { get; init; }
		public bool? ReligiousBodyConsentRequired { get; init; }
		public bool? ReligiousBodyConsentSecured { get; init; }
		public List<string>? ReligiousBodyConsentSecuredEvidenceFileIds { get; init; }
		public string? ReligiousBodyConsentNotSecuredReason { get; init; }
		public string? RemovingSixthForm { get; init; }
		public string? SpecialistBaseParentalEngagement { get; init; }
		public bool? InspectionInLastTwoMonths { get; init; }
		public string? OfstedOutcomeIfKnown { get; init; }
		public bool? ChangeImpactSenProvision { get; init; }
		public string? SenProvision { get; init; }
		public string? SignificantChangeDescriptionAndRationale { get; init; }
		public string? SpecialistBaseCurriculumOffer { get; init; }
		public string? SpecialistBasePupilOutcomesAndProgress { get; init; }
		public string? LocalAreaSendPlanIntegration { get; init; }
		public string? SatelliteSiteChangeType { get; init; }
		public string? SatelliteSiteUse { get; init; }
		public string? SatelliteSiteAdmissionChangesReason { get; init; }
		public string? SatelliteSitePupilMovementReason { get; init; }
		public string? SatelliteSiteFacilitiesUse { get; init; }
		public string? SatelliteSiteAccessibilityReason { get; init; }
		public string? SatelliteSiteCapacityReason { get; init; }
		public string? SatelliteSiteCurriculumSuitabilityReason { get; init; }
		public string? GovernanceAndLeadership { get; init; }
		public bool? SatelliteSiteUsedForSpecialSchoolProvision { get; init; }
		public string? SatelliteSiteProvisionManagement { get; init; }
		public string? SatelliteSiteSafeguardingResponsibility { get; init; }
		public string? SatelliteSiteMainstreamSupportReason { get; init; }
		public string? SatelliteSiteAccommodationAgreementReason { get; init; }
		public string? SatelliteSiteParentAndPupilViews { get; init; }
		public string? SpecialistBaseChangeType { get; init; }
		public string? LocalAuthorityPlacements { get; init; }
		public string? IntegrationWithSchoolCommunity { get; init; }
		public string? LargeSpecialistBaseJustification { get; init; }
		public bool? EligibleForInterventionMeasures { get; init; }
		public string? EligibleForInterventionMeasuresReason { get; init; }
		public bool? ContinueMeetIndependentSchoolStandards { get; init; }
		public string? NotMeetIndependentSchoolStandardsReason { get; init; }
		public bool? ContinueComplyWithFireSafetyOrder { get; init; }
		public string? NotComplyWithFireSafetyOrderReason { get; init; }
		public string? SenMainstreamPupilPlaceChangeType { get; init; }
		public string? PublicSectorEqualityDutyStatement { get; init; }
		public string? PsedImpactMitigation { get; init; }
		public string? PupilEquityConsiderations { get; init; }
		public bool? LandTransactionProposalRequired { get; init; }
		public bool? LandTransactionProposalSubmitted { get; init; }
		public string? LandTransactionProposalNotSubmittedReason { get; init; }
		public bool? PlanningPermissionRequired { get; init; }
		public bool? PlanningPermissionObtained { get; init; }
		public string? PlanningPermissionNotObtainedReason { get; init; }
		public bool? FundingRequired { get; init; }
		public bool? FundingSecured { get; init; }
		public string? FundingDetails { get; init; }
		public List<SignificantChangeSupplementaryImportIssue>? SupplementaryImportWarnings { get; init; }
	}
}
