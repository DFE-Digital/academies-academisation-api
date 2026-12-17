using System.Linq;
using Dfe.Academies.Academisation.Service.Commands.SignificantChange;

namespace Dfe.Academies.Academisation.Service.SignificantChange;

internal sealed record SignificantChangeApplicationImportGroupDefinition(
	string Id,
	IReadOnlyList<string> PropertyNames);

internal static class SignificantChangeApplicationImportGroups
{
	internal const string DecisionAndImplementationDates = "decision-and-implementation-dates";
	internal const string AdmissionsVariation = "admissions-variation";
	internal const string Consultation = "consultation";
	internal const string LocalAuthorityObjections = "local-authority-objections";
	internal const string ReligiousBodies = "religious-bodies";
	internal const string OtherStakeholderEngagement = "other-stakeholder-engagement";
	internal const string Ofsted = "ofsted";
	internal const string ImpactOnSenProvision = "impact-on-sen-provision";
	internal const string LocalSenPlans = "local-sen-plans";
	internal const string SatelliteSiteArrangement = "satellite-site-arrangement";
	internal const string SpecialSchoolSatelliteConsiderations = "special-school-satellite-considerations";
	internal const string MainstreamSchoolSatelliteConsiderations = "mainstream-school-satellite-considerations";
	internal const string TrustExperienceAndGovernance = "trust-experience-and-governance";
	internal const string SpecialistBaseConsiderations = "specialist-base-considerations";
	internal const string AcademyPerformanceConcerns = "academy-performance-concerns";
	internal const string PublicSectorEqualityDuty = "public-sector-equality-duty";
	internal const string LandTransactionApplication = "land-transaction-application";
	internal const string PlanningPermission = "planning-permission";
	internal const string Funding = "funding";

	internal static readonly IReadOnlyList<SignificantChangeApplicationImportGroupDefinition> Definitions =
	[
		new(DecisionAndImplementationDates,
		[
			nameof(CreateSignificantProjectCommand.SignificantChangeDate),
			nameof(CreateSignificantProjectCommand.SignificantChangeAlreadyMade)
		]),
		new(AdmissionsVariation,
		[
			nameof(CreateSignificantProjectCommand.RequestAdmissionsVariation),
			nameof(CreateSignificantProjectCommand.ProposedAdmissionsChanges),
			nameof(CreateSignificantProjectCommand.DraftAdmissionsArrangementsFileIds),
			nameof(CreateSignificantProjectCommand.NewSixthFormWithoutExternalPan)
		]),
		new(Consultation,
		[
			nameof(CreateSignificantProjectCommand.ThreeWeekConsultationCompleted),
			nameof(CreateSignificantProjectCommand.ConsultationStartDate),
			nameof(CreateSignificantProjectCommand.ConsultationEndDate),
			nameof(CreateSignificantProjectCommand.ConsultationOutcomesSummary),
			nameof(CreateSignificantProjectCommand.ConsultationEvidenceFileIds)
		]),
		new(LocalAuthorityObjections,
		[
			nameof(CreateSignificantProjectCommand.LocalAuthorityRaisedAnyObjections),
			nameof(CreateSignificantProjectCommand.LocalAuthorityObjections),
			nameof(CreateSignificantProjectCommand.NoLocalAuthorityObjectionsEvidenceFileIds)
		]),
		new(ReligiousBodies,
		[
			nameof(CreateSignificantProjectCommand.ReligiousBodyConsentRequired),
			nameof(CreateSignificantProjectCommand.ReligiousBodyConsentSecured),
			nameof(CreateSignificantProjectCommand.ReligiousBodyConsentSecuredEvidenceFileIds),
			nameof(CreateSignificantProjectCommand.ReligiousBodyConsentNotSecuredReason)
		]),
		new(OtherStakeholderEngagement,
		[
			nameof(CreateSignificantProjectCommand.ProposedAdmissionsChanges),
			nameof(CreateSignificantProjectCommand.RemovingSixthForm),
			nameof(CreateSignificantProjectCommand.SpecialistBaseParentalEngagement),
			nameof(CreateSignificantProjectCommand.ConsultationOutcomesSummary)
		]),
		new(Ofsted,
		[
			nameof(CreateSignificantProjectCommand.InspectionInLastTwoMonths),
			nameof(CreateSignificantProjectCommand.OfstedOutcomeIfKnown)
		]),
		new(ImpactOnSenProvision,
		[
			nameof(CreateSignificantProjectCommand.ChangeImpactSenProvision),
			nameof(CreateSignificantProjectCommand.SenProvision),
			nameof(CreateSignificantProjectCommand.SignificantChangeDescriptionAndRationale),
			nameof(CreateSignificantProjectCommand.SenMainstreamPupilPlaceChangeType),
			nameof(CreateSignificantProjectCommand.SpecialistBaseCurriculumOffer),
			nameof(CreateSignificantProjectCommand.SpecialistBasePupilOutcomesAndProgress)
		]),
		new(LocalSenPlans,
		[
			nameof(CreateSignificantProjectCommand.LocalAreaSendPlanIntegration),
			nameof(CreateSignificantProjectCommand.SenProvision)
		]),
		new(SatelliteSiteArrangement,
		[
			nameof(CreateSignificantProjectCommand.SatelliteSiteChangeType),
			nameof(CreateSignificantProjectCommand.SignificantChangeDescriptionAndRationale),
			nameof(CreateSignificantProjectCommand.SatelliteSiteUse),
			nameof(CreateSignificantProjectCommand.SatelliteSiteAdmissionChangesReason),
			nameof(CreateSignificantProjectCommand.SatelliteSitePupilMovementReason),
			nameof(CreateSignificantProjectCommand.SatelliteSiteFacilitiesUse),
			nameof(CreateSignificantProjectCommand.SatelliteSiteAccessibilityReason),
			nameof(CreateSignificantProjectCommand.SatelliteSiteCapacityReason),
			nameof(CreateSignificantProjectCommand.SatelliteSiteCurriculumSuitabilityReason),
			nameof(CreateSignificantProjectCommand.GovernanceAndLeadership)
		]),
		new(SpecialSchoolSatelliteConsiderations,
		[
			nameof(CreateSignificantProjectCommand.SatelliteSiteChangeType),
			nameof(CreateSignificantProjectCommand.SignificantChangeDescriptionAndRationale),
			nameof(CreateSignificantProjectCommand.SatelliteSiteUse),
			nameof(CreateSignificantProjectCommand.SatelliteSiteAdmissionChangesReason),
			nameof(CreateSignificantProjectCommand.SatelliteSitePupilMovementReason),
			nameof(CreateSignificantProjectCommand.SatelliteSiteFacilitiesUse),
			nameof(CreateSignificantProjectCommand.SatelliteSiteAccessibilityReason),
			nameof(CreateSignificantProjectCommand.SatelliteSiteCapacityReason),
			nameof(CreateSignificantProjectCommand.SatelliteSiteCurriculumSuitabilityReason),
			nameof(CreateSignificantProjectCommand.GovernanceAndLeadership),
			nameof(CreateSignificantProjectCommand.SenProvision)
		]),
		new(MainstreamSchoolSatelliteConsiderations,
		[
			nameof(CreateSignificantProjectCommand.SatelliteSiteUsedForSpecialSchoolProvision),
			nameof(CreateSignificantProjectCommand.SatelliteSiteProvisionManagement),
			nameof(CreateSignificantProjectCommand.SatelliteSiteSafeguardingResponsibility),
			nameof(CreateSignificantProjectCommand.SatelliteSiteMainstreamSupportReason),
			nameof(CreateSignificantProjectCommand.SatelliteSiteAccommodationAgreementReason),
			nameof(CreateSignificantProjectCommand.SatelliteSiteParentAndPupilViews),
			nameof(CreateSignificantProjectCommand.SatelliteSiteFacilitiesUse),
			nameof(CreateSignificantProjectCommand.SenProvision),
			nameof(CreateSignificantProjectCommand.SatelliteSiteUse),
			nameof(CreateSignificantProjectCommand.SatelliteSiteAdmissionChangesReason),
			nameof(CreateSignificantProjectCommand.SatelliteSitePupilMovementReason),
			nameof(CreateSignificantProjectCommand.SatelliteSiteCurriculumSuitabilityReason)
		]),
		new(TrustExperienceAndGovernance,
		[
			nameof(CreateSignificantProjectCommand.GovernanceAndLeadership),
			nameof(CreateSignificantProjectCommand.SignificantChangeDescriptionAndRationale)
		]),
		new(SpecialistBaseConsiderations,
		[
			nameof(CreateSignificantProjectCommand.SpecialistBaseChangeType),
			nameof(CreateSignificantProjectCommand.SignificantChangeDescriptionAndRationale),
			nameof(CreateSignificantProjectCommand.SenProvision),
			nameof(CreateSignificantProjectCommand.GovernanceAndLeadership),
			nameof(CreateSignificantProjectCommand.LocalAuthorityPlacements),
			nameof(CreateSignificantProjectCommand.SpecialistBaseCurriculumOffer),
			nameof(CreateSignificantProjectCommand.SpecialistBaseParentalEngagement),
			nameof(CreateSignificantProjectCommand.SpecialistBasePupilOutcomesAndProgress),
			nameof(CreateSignificantProjectCommand.IntegrationWithSchoolCommunity),
			nameof(CreateSignificantProjectCommand.LargeSpecialistBaseJustification),
			nameof(CreateSignificantProjectCommand.LocalAreaSendPlanIntegration)
		]),
		new(AcademyPerformanceConcerns,
		[
			nameof(CreateSignificantProjectCommand.EligibleForInterventionMeasures),
			nameof(CreateSignificantProjectCommand.EligibleForInterventionMeasuresReason),
			nameof(CreateSignificantProjectCommand.ContinueMeetIndependentSchoolStandards),
			nameof(CreateSignificantProjectCommand.NotMeetIndependentSchoolStandardsReason),
			nameof(CreateSignificantProjectCommand.ContinueComplyWithFireSafetyOrder),
			nameof(CreateSignificantProjectCommand.NotComplyWithFireSafetyOrderReason),
			nameof(CreateSignificantProjectCommand.SenMainstreamPupilPlaceChangeType),
			nameof(CreateSignificantProjectCommand.SenProvision)
		]),
		new(PublicSectorEqualityDuty,
		[
			nameof(CreateSignificantProjectCommand.PublicSectorEqualityDutyStatement),
			nameof(CreateSignificantProjectCommand.PsedImpactMitigation),
			nameof(CreateSignificantProjectCommand.PupilEquityConsiderations)
		]),
		new(LandTransactionApplication,
		[
			nameof(CreateSignificantProjectCommand.LandTransactionProposalRequired),
			nameof(CreateSignificantProjectCommand.LandTransactionProposalSubmitted),
			nameof(CreateSignificantProjectCommand.LandTransactionProposalNotSubmittedReason)
		]),
		new(PlanningPermission,
		[
			nameof(CreateSignificantProjectCommand.PlanningPermissionRequired),
			nameof(CreateSignificantProjectCommand.PlanningPermissionObtained),
			nameof(CreateSignificantProjectCommand.PlanningPermissionNotObtainedReason)
		]),
		new(Funding,
		[
			nameof(CreateSignificantProjectCommand.FundingRequired),
			nameof(CreateSignificantProjectCommand.FundingSecured),
			nameof(CreateSignificantProjectCommand.FundingDetails)
		])
	];

	private static readonly Dictionary<string, string> PropertyToGroupId = Definitions
		.SelectMany(definition => definition.PropertyNames.Select(propertyName => (propertyName, definition.Id)))
		.GroupBy(entry => entry.propertyName, StringComparer.Ordinal)
		.ToDictionary(group => group.Key, group => group.Last().Id, StringComparer.Ordinal);

	private static readonly string[] GroupIds = Definitions
		.Select(definition => definition.Id)
		.ToArray();

	internal static IReadOnlyCollection<string> GetAllGroupIds() => GroupIds;

	internal static string? ResolveGroupId(string propertyName)
	{
		string normalizedPropertyName = NormalizePropertyName(propertyName);
		return PropertyToGroupId.TryGetValue(normalizedPropertyName, out string? groupId)
			? groupId
			: null;
	}

	private static string NormalizePropertyName(string propertyName)
	{
		string baseName = propertyName;
		int collectionIndex = propertyName.IndexOf('[');
		if (collectionIndex >= 0)
		{
			baseName = propertyName[..collectionIndex];
		}

		return baseName switch
		{
			"draftAdmissionsArrangementsFiles" => nameof(CreateSignificantProjectCommand.DraftAdmissionsArrangementsFileIds),
			"consultationEvidenceFiles" => nameof(CreateSignificantProjectCommand.ConsultationEvidenceFileIds),
			"noLocalAuthorityObjectionsEvidenceFiles" => nameof(CreateSignificantProjectCommand.NoLocalAuthorityObjectionsEvidenceFileIds),
			"religiousBodyConsentSecuredEvidenceFiles" => nameof(CreateSignificantProjectCommand.ReligiousBodyConsentSecuredEvidenceFileIds),
			_ => baseName
		};
	}
}
