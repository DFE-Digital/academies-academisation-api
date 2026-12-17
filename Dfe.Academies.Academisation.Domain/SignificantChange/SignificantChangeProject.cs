using Dfe.Academies.Academisation.Domain.Core.SignificantChange;
using Dfe.Academies.Academisation.Domain.SeedWork;

namespace Dfe.Academies.Academisation.Domain.SignificantChange
{

	public record SignificantChangeProjectOptions(
		int urn,
		byte tier,
		string trustName,
		string trustUkprn,
		string typeOfSignificantChange,
		string schoolName,
		string? localAuthorityName = null,
		string? companiesHouseNumber = null,
		string? regionName = null
	);


	public class SignificantChangeProject : Entity, IAggregateRoot
	{
		// Private constructor for EF Core
		private SignificantChangeProject()
		{
		}

		public SignificantChangeProject(SignificantChangeStatus status, SignificantChangeProjectOptions options)
		{
			Status = status;
			Urn = options.urn;
			SchoolName = options.schoolName;
			Tier = options.tier;
			TrustName = options.trustName;
			TrustUkprn = options.trustUkprn;
			TypeOfSignificantChange = options.typeOfSignificantChange;
			LocalAuthorityName = options.localAuthorityName;
			CompaniesHouseNumber = options.companiesHouseNumber;
			RegionName = options.regionName;
		}

		public SignificantChangeStatus Status { get; private set; }
		public int Urn { get; private set; }
		public string SchoolName { get; private set; } = string.Empty;
		public byte Tier { get; private set; }
		public Guid? AssignedUserId { get; private set; }
		public string? AssignedUserFullName { get; private set; }
		public string? AssignedUserEmailAddress { get; private set; }
		public string TrustName { get; private set; } = string.Empty;
		public string TrustUkprn { get; private set; } = string.Empty;
		public string TypeOfSignificantChange { get; private set; } = string.Empty;
		public DateTime? ReadOnlyDate { get; private set; }
		public SignificantChangeProjectDetails Details { get; private set; } = new();
		public SignificantChangeTrustApplication TrustApplication { get; private set; } = new();
		public string? LocalAuthorityName { get; private set; }
		public string? CompaniesHouseNumber { get; private set; }
		public bool ProjectSentToComplete { get; private set; } = false;
		public Guid? CompleteProjectId { get; private set; }
		public string? RegionName { get; private set; }
		public SignificantChangeApplicationImportStatus ApplicationImportStatus { get; private set; } = SignificantChangeApplicationImportStatus.NotAttempted;

		public void AssignUser(Guid userId, string userEmail, string userFullName)
		{
			AssignedUserId = userId;
			AssignedUserEmailAddress = userEmail;
			AssignedUserFullName = userFullName;
		}

		public void SetAdmissionVariationDetails(
			bool? admissionsVariationRequired,
			string? supportingEvidence,
			bool? admissionsVariationLocalAuthoritySupportive,
			bool? admissionsVariationPupilPlacePlanningSupportive,
			bool? admissionsVariationAdmissionsTeamSupportive,
			string? admissionsVariationLocalAuthoritySupportiveAdditionalInformation,
			string? admissionsVariationPupilPlacePlanningSupportiveAdditionalInformation,
			string? admissionsVariationAdmissionsTeamSupportiveAdditionalInformation)
		{
			Details.AdmissionsVariationRequired = admissionsVariationRequired;
			Details.AdmissionsVariationSupportingEvidence = supportingEvidence;
			Details.AdmissionsVariationLocalAuthoritySupportive = admissionsVariationLocalAuthoritySupportive;
			Details.AdmissionsVariationLocalAuthoritySupportiveAdditionalInformation =
				admissionsVariationLocalAuthoritySupportive is false
					? admissionsVariationLocalAuthoritySupportiveAdditionalInformation
					: null;
			Details.AdmissionsVariationPupilPlacePlanningSupportive = admissionsVariationPupilPlacePlanningSupportive;
			Details.AdmissionsVariationPupilPlacePlanningSupportiveAdditionalInformation =
				admissionsVariationPupilPlacePlanningSupportive is false
					? admissionsVariationPupilPlacePlanningSupportiveAdditionalInformation
					: null;
			Details.AdmissionsVariationAdmissionsTeamSupportive = admissionsVariationAdmissionsTeamSupportive;
			Details.AdmissionsVariationAdmissionsTeamSupportiveAdditionalInformation =
				admissionsVariationAdmissionsTeamSupportive is false
					? admissionsVariationAdmissionsTeamSupportiveAdditionalInformation
					: null;

			SetProjectTier();
		}

		public void SetConsultationDuration(
			ConsultationDurationAnswer? consultationLastedMinimumThreeWeeks,
			string? consultationDurationNotMetReason)
		{
			Details.ConsultationLastedMinimumThreeWeeks = consultationLastedMinimumThreeWeeks;
			Details.ConsultationDurationNotMetReason =
				consultationLastedMinimumThreeWeeks is ConsultationDurationAnswer.No
					? consultationDurationNotMetReason
					: null;

			SetProjectTier();
		}

		public void SetFunding(FundingAnswer? fundingAnswer, string? additionalInformation, string? supportingEvidence)
		{
			Details.FundingAnswer = fundingAnswer;
			Details.FundingAdditionalInformation = fundingAnswer is FundingAnswer.No
				? additionalInformation
				: null;
			Details.FundingSupportingEvidence = supportingEvidence;

			SetProjectTier();
		}

		public void SetHqtfConsideration(
			HqtfConsiderationAnswer? hqtfConsiderationAnswer,
			string? additionalInformation,
			string? supportingEvidence)
		{
			Details.HqtfConsiderationAnswer = hqtfConsiderationAnswer;
			Details.HqtfConsiderationAdditionalInformation = hqtfConsiderationAnswer is HqtfConsiderationAnswer.Yes
				? additionalInformation
				: null;
			Details.HqtfConsiderationSupportingEvidence = supportingEvidence;

			SetProjectTier();
		}

		public void SetFhaRisksOrIssuesRaised(
			bool? fhaRisksOrIssuesRaised,
			string? additionalInformation,
			string? supportingEvidence)
		{
			Details.FhaRisksOrIssuesRaised = fhaRisksOrIssuesRaised;
			Details.FhaRisksOrIssuesRaisedAdditionalInformation = fhaRisksOrIssuesRaised is true
				? additionalInformation
				: null;
			Details.FhaRisksOrIssuesRaisedSupportingEvidence = supportingEvidence;
			SetProjectTier();
		}

		public void SetReligiousBodyConsultation(
			YesNoNotApplicableAnswer? trustConsultedReligiousBody,
			string? trustConsultedReligiousBodyNotConsultedReason,
			YesNoNotApplicableAnswer? religiousBodyRaisedObjection,
			string? religiousBodyRaisedObjectionReason,
			YesNoNotApplicableAnswer? religiousBodyConsentGranted,
			string? religiousBodyConsentNotGrantedReason,
			string? supportingEvidence)
		{
			Details.TrustConsultedReligiousBodyAnswer = trustConsultedReligiousBody;
			Details.TrustConsultedReligiousBodyNotConsultedReason =
				trustConsultedReligiousBody is YesNoNotApplicableAnswer.No ? trustConsultedReligiousBodyNotConsultedReason : null;
			Details.ReligiousBodyRaisedObjection = religiousBodyRaisedObjection;
			Details.ReligiousBodyRaisedObjectionReason =
				religiousBodyRaisedObjection is YesNoNotApplicableAnswer.Yes ? religiousBodyRaisedObjectionReason : null;
			Details.ReligiousBodyConsentGranted = religiousBodyConsentGranted;
			Details.ReligiousBodyConsentNotGrantedReason =
				religiousBodyConsentGranted is YesNoNotApplicableAnswer.No ? religiousBodyConsentNotGrantedReason : null;
			Details.ReligiousBodySupportingEvidence = supportingEvidence;

			SetProjectTier();
		}

		public void SetLocalAuthorityObjections(bool? localAuthorityRaisedObjections,
			string? localAuthorityObjectionsFurtherInformation,
			string? supportingEvidenceLink)
		{
			Details.LocalAuthorityRaisedObjections = localAuthorityRaisedObjections;
			Details.LocalAuthorityObjectionsFurtherInformation = localAuthorityRaisedObjections is true
				? localAuthorityObjectionsFurtherInformation
				: null;
			Details.LocalAuthoritySupportingEvidenceLink = supportingEvidenceLink;

			SetProjectTier();
		}

		public void SetOtherStakeholderEngagement(
			bool? trustConsultedStakeholders,
			string? trustConsultedStakeholdersNotConsultedReason,
			bool? wereThereAnyObjectionsRaised,
			string? stakeholderObjectionsDetails,
			YesNoNotApplicableAnswer? relevantStakeholdersNotifiedOfAdmissionsChanges,
			string? relevantStakeholdersNotifiedOfAdmissionsChangesReason,
			string? supportingEvidence)
		{
			Details.TrustConsultedStakeholders = trustConsultedStakeholders;
			Details.TrustConsultedStakeholdersNotConsultedReason =
				trustConsultedStakeholders is false ? trustConsultedStakeholdersNotConsultedReason : null;
			Details.WereThereAnyObjectionsRaised = wereThereAnyObjectionsRaised;
			Details.StakeholderObjectionsDetails =
				wereThereAnyObjectionsRaised is true ? stakeholderObjectionsDetails : null;
			Details.RelevantStakeholdersNotifiedOfAdmissionsChanges = relevantStakeholdersNotifiedOfAdmissionsChanges;
			Details.RelevantStakeholdersNotifiedOfAdmissionsChangesReason =
				relevantStakeholdersNotifiedOfAdmissionsChanges is YesNoNotApplicableAnswer.No
					? relevantStakeholdersNotifiedOfAdmissionsChangesReason
					: null;
			Details.OtherStakeholderEngagementSupportingEvidence = supportingEvidence;

			SetProjectTier();
		}

		public void SetRecommendation(Recommendation? recommendation, string? recommendationMoreInformation)
		{
			Details.Recommendation = recommendation;
			Details.RecommendationMoreInformation = recommendationMoreInformation;
		}

		public static SignificantChangeProject Create(SignificantChangeProjectOptions options, DateTime createdOn)
		{
			return new SignificantChangeProject(SignificantChangeStatus.PreDecision, options) { CreatedOn = createdOn };
		}

		public void SetReadOnlyDate(DateTime readOnlyDate)
		{
			this.ReadOnlyDate = readOnlyDate;
		}

		public void SetTrustApplication(string? applicationId, string? applicationReference)
		{
			TrustApplication.ApplicationId = applicationId;
			TrustApplication.ApplicationReference = applicationReference;
		}

		public void SetTrustApplication(SignificantChangeTrustApplication trustApplication)
		{
			TrustApplication = trustApplication;
		}

		public void MarkApplicationImportSucceeded()
		{
			SetApplicationImportStatus(SignificantChangeApplicationImportStatus.Succeeded);
		}

		public void MarkApplicationImportFailed()
		{
			SetApplicationImportStatus(SignificantChangeApplicationImportStatus.Failed);
		}

		public void MarkApplicationImportPartiallySucceeded()
		{
			SetApplicationImportStatus(SignificantChangeApplicationImportStatus.PartiallySucceeded);
		}

		public void SetApplicationImportStatus(SignificantChangeApplicationImportStatus status)
		{
			ApplicationImportStatus = status;
		}

		public void SetEqualitiesImpactAssessment(bool? equalitiesImpactAssessmentCompleted, string? equalitiesImpactAssessmentNoReason,
			EqualitiesImpact? equalitiesImpactIdentified, string? equalitiesLikelyDetails, string? equalitiesSomeImpactDetails,
			string? equalitiesImpactSupportingEvidence)
		{
			Details.EqualitiesImpactAssessmentCompleted = equalitiesImpactAssessmentCompleted;
			Details.EqualitiesImpactAssessmentNoReason = equalitiesImpactAssessmentCompleted is false ? equalitiesImpactAssessmentNoReason : null;
			Details.EqualitiesImpactIdentified = equalitiesImpactIdentified;
			Details.EqualitiesLikelyDetails = equalitiesLikelyDetails;
			Details.EqualitiesSomeImpactDetails = equalitiesSomeImpactDetails;
			Details.EqualitiesImpactSupportingEvidence = equalitiesImpactSupportingEvidence;
			SetProjectTier();
		}

		public void SetProjectDates(DateTime? proposedDecisionDate, DateTime? proposedChangeDate)
		{
			Details.ProposedDecisionDate = proposedDecisionDate;
			Details.ProposedChangeDate = proposedChangeDate;
		}

		public void SetLandTransaction(
			YesNoNotApplicableAnswer? landTransactionApplication, 
			string? landTransactionApplicationAdditionalInfo,
			YesNoNotApplicableAnswer? landTransactionConsent, 
			string? landTransactionConsentAdditionalInfo,  
			string? landTransactionSupportingEvidence)
		{
			Details.LandTransactionApplication = landTransactionApplication;
			Details.LandTransactionApplicationAdditionalInfo = landTransactionApplicationAdditionalInfo;
			Details.LandTransactionConsent = landTransactionConsent;
			Details.LandTransactionConsentAdditionalInfo = landTransactionConsentAdditionalInfo;
			Details.LandTransactionSupportingEvidence = landTransactionSupportingEvidence;

			SetProjectTier();
		}
		public void SetProjectSentToComplete(Guid? completeProjectId)
		{
			ProjectSentToComplete = true;
			CompleteProjectId = completeProjectId;
    	}
      
		public void SetStatus(SignificantChangeStatus requestStatus)
		{
			Status = requestStatus;
		}

		public void SetPlanningPermission(PlanningPermissionAnswer planningPermissionAnswer,
			string? additionalInformation, string? supportingEvidence)
		{
			Details.PlanningPermission = planningPermissionAnswer;
			Details.PlanningPermissionAdditionalInformation = additionalInformation;
			Details.PlanningPermissionSupportingEvidence = supportingEvidence;
			SetProjectTier();
		}

		public void SetOfstedInspection(DateTime? inspectionDate, bool? meetsOfstedStandards,
			string? additionalInformation, string? supportingEvidence)
		{
			Details.OfstedInspectionDate = inspectionDate;
			Details.MeetsOfstedStandards = meetsOfstedStandards;
			Details.OfstedAdditionalInformation = meetsOfstedStandards == true ? null : additionalInformation;
			Details.OfstedSupportingEvidence = supportingEvidence;
			SetProjectTier();
		}

		public void SetAdmissionsVariationRecommendation(AdmissionsVariationRecommendationAnswer admissionsVariationRecommendation)
		{
			Details.AdmissionsVariationRecommendation = admissionsVariationRecommendation;
		}

		public void SetClearance(string? regionsGroupClearance, string? trustRegulationClearance)
		{
			Details.RegionsGroupClearance = regionsGroupClearance;
			Details.TrustRegulationClearance = trustRegulationClearance;
		}

		public void SetSpecialSchoolSatelliteConsiderations(YesNoNotApplicableAnswer? answer, string? additionalInformation, string? supportingEvidence)
		{
			Details.SpecialSchoolSatelliteConsiderationsMeetRequirements = answer;
			Details.SpecialSchoolSatelliteConsiderationsAdditionalInformation = answer is YesNoNotApplicableAnswer.No ? additionalInformation : null;
			Details.SpecialSchoolSatelliteConsiderationsSupportingEvidence = supportingEvidence;
			SetProjectTier();
		}

		public void SetSatelliteSiteArrangement(YesNoNotApplicableAnswer? answer, string? additionalInformation, string? supportingEvidence)
		{
			Details.SatelliteSiteArrangementAnswer = answer;
			Details.SatelliteSiteArrangementAdditionalInformation = answer is YesNoNotApplicableAnswer.No ? additionalInformation : null;
			Details.SatelliteSiteArrangementSupportingEvidence = supportingEvidence;
			SetProjectTier();
		}

		public void SetMainstreamSchoolSatelliteConsiderations(YesNoNotApplicableAnswer? answer, string? additionalInformation, string? supportingEvidence)
		{
			Details.MainstreamSchoolSatelliteConsiderationsMeetRequirements = answer;
			Details.MainstreamSchoolSatelliteConsiderationsAdditionalInformation = answer is YesNoNotApplicableAnswer.No ? additionalInformation : null;
			Details.MainstreamSchoolSatelliteConsiderationsSupportingEvidence = supportingEvidence;
			SetProjectTier();
		}

		public void SetSpecialistBaseConsiderations(YesNoNotApplicableAnswer? answer, string? additionalInformation, string? supportingEvidence)
		{
			Details.SpecialistBaseConsiderationsMeetRequirements = answer;
			Details.SpecialistBaseConsiderationsAdditionalInformation = answer is YesNoNotApplicableAnswer.No ? additionalInformation : null;
			Details.SpecialistBaseConsiderationsSupportingEvidence = supportingEvidence;
			SetProjectTier();
		}

		public void SetTrustExperienceAndGovernance(YesNoNotApplicableAnswer? answer, string? additionalInformation, string? supportingEvidence)
		{
			Details.TrustExperienceAndGovernanceAnswer = answer;
			Details.TrustExperienceAndGovernanceAdditionalInformation = answer is YesNoNotApplicableAnswer.No ? additionalInformation : null;
			Details.TrustExperienceAndGovernanceSupportingEvidence = supportingEvidence;
			SetProjectTier();
		}

		public void SetLocalSenPlans(YesNoNotApplicableAnswer? answer, string? additionalInformation, string? supportingEvidence)
		{
			Details.LocalSenPlansConflict = answer;
			Details.LocalSenPlansAdditionalInformation = answer is YesNoNotApplicableAnswer.Yes ? additionalInformation : null;
			Details.LocalSenPlansSupportingEvidence = supportingEvidence;
			SetProjectTier();
		}

		public void SetImpactOnSenProvision(YesNoNotApplicableAnswer? answer, string? additionalInformation, string? supportingEvidence)
		{
			Details.ImpactOnSenProvisionImprovesProvision = answer;
			Details.ImpactOnSenProvisionAdditionalInformation = answer is YesNoNotApplicableAnswer.No ? additionalInformation : null;
			Details.ImpactOnSenProvisionSupportingEvidence = supportingEvidence;
			SetProjectTier();
		}

		public void SetAcademyPerformanceConcerns(YesNoNotApplicableAnswer? answer, string? additionalInformation, string? supportingEvidence)
		{
			Details.AcademyPerformanceConcernsAnswer = answer;
			Details.AcademyPerformanceConcernsAdditionalInformation = answer is YesNoNotApplicableAnswer.Yes ? additionalInformation : null;
			Details.AcademyPerformanceConcernsSupportingEvidence = supportingEvidence;
			SetProjectTier();
		}

		public void SetSubtype(SignificantChangeSubtype subtype)
		{
			Details.Subtype = subtype;
		}

		public void SetProjectTier()
		{
			if (Tier == 3) return;
			
			if (ShouldBeTierTwo())
			{
				Tier = 2;
				return;
			}

			Tier = 1;
		}

		private bool ShouldBeTierTwo()
		{
			return HasAdmissionsVariationTierTwoCombination()
				|| ConsultationDurationIsInsufficient()
				|| HasNotConsultedStakeholders()
				|| HasStakeholderObjectionsRaised()
				|| HasNotNotifiedAdmissionVariation()
				|| HasLocalAuthorityObjections()
				|| HasNotConsultedReligiousBody()
				|| HasReligiousBodyObjection()
				|| HasReligiousBodyConsentNotGranted()
				|| OfstedStandardsNotMet()
				|| EqualitiesImpactNotCompleted()
				|| EqualitiesImpactIsLikely()
				|| LandTransactionApplicationNotSubmitted()
				|| LandTransactionConsentNotGranted()
				|| PlanningPermissionNotSecured()
				|| FundingNotSecured()
				|| HasFhaRisksOrIssuesRaised()
				|| HasHqtfIssuesOrRisks()
				|| SatelliteSiteNotAGenuineExpansion()
				|| HasSpecialSchoolSatelliteConsiderationsNotMetRequirements()
				|| HasMainstreamSchoolSatelliteConsiderationsNotMetRequirements()
				|| HasSpecialistBaseConsiderationsNotMetRequirements()
				|| HasTrustExperienceAndGovernanceNotMetRequirements()
				|| HasLocalSenPlansConflict()
				|| SenProvisionNotImproved()
				|| HasAcademyPerformanceConcerns();
		}

		private bool HasAdmissionsVariationTierTwoCombination()
			=> Details.AdmissionsVariationRequired is true
			   && (Details.AdmissionsVariationLocalAuthoritySupportive is false
			   || Details.AdmissionsVariationPupilPlacePlanningSupportive is false
			   || Details.AdmissionsVariationAdmissionsTeamSupportive is false);

		private bool ConsultationDurationIsInsufficient()
			=> Details.ConsultationLastedMinimumThreeWeeks == ConsultationDurationAnswer.No;

		private bool HasNotConsultedStakeholders()
			=> Details.TrustConsultedStakeholders == false;

		private bool HasStakeholderObjectionsRaised()
			=> Details.WereThereAnyObjectionsRaised == true;

		private bool HasNotNotifiedAdmissionVariation()
			=> Details.RelevantStakeholdersNotifiedOfAdmissionsChanges == YesNoNotApplicableAnswer.No;

		private bool HasLocalAuthorityObjections()
			=> Details.LocalAuthorityRaisedObjections == true;

		private bool HasNotConsultedReligiousBody()
			=> Details.TrustConsultedReligiousBodyAnswer == YesNoNotApplicableAnswer.No;

		private bool HasReligiousBodyObjection()
			=> Details.ReligiousBodyRaisedObjection == YesNoNotApplicableAnswer.Yes;

		private bool HasReligiousBodyConsentNotGranted()
			=> Details.ReligiousBodyConsentGranted == YesNoNotApplicableAnswer.No;

		private bool OfstedStandardsNotMet()
			=> Details.MeetsOfstedStandards == false;

		private bool EqualitiesImpactNotCompleted()
			=> Details.EqualitiesImpactAssessmentCompleted == false;

		private bool EqualitiesImpactIsLikely()
			=> Details.EqualitiesImpactIdentified == EqualitiesImpact.Likely
			|| Details.EqualitiesImpactIdentified == EqualitiesImpact.SomeImpact;

		private bool LandTransactionApplicationNotSubmitted()
			=> Details.LandTransactionApplication == YesNoNotApplicableAnswer.No;

		private bool LandTransactionConsentNotGranted()
			=> Details.LandTransactionConsent == YesNoNotApplicableAnswer.No;

		private bool PlanningPermissionNotSecured()
			=> Details.PlanningPermission == PlanningPermissionAnswer.No;

		private bool FundingNotSecured()
			=> Details.FundingAnswer == FundingAnswer.No;

		private bool HasFhaRisksOrIssuesRaised()
			=> Details.FhaRisksOrIssuesRaised == true;

		private bool HasHqtfIssuesOrRisks()
			=> Details.HqtfConsiderationAnswer == HqtfConsiderationAnswer.Yes;

		private bool HasSpecialSchoolSatelliteConsiderationsNotMetRequirements()
			=> Details.SpecialSchoolSatelliteConsiderationsMeetRequirements == YesNoNotApplicableAnswer.No;

		private bool HasLocalSenPlansConflict()
			=> Details.LocalSenPlansConflict == YesNoNotApplicableAnswer.Yes;

		private bool SatelliteSiteNotAGenuineExpansion()
			=> Details.SatelliteSiteArrangementAnswer == YesNoNotApplicableAnswer.No;

		private bool HasMainstreamSchoolSatelliteConsiderationsNotMetRequirements()
			=> Details.MainstreamSchoolSatelliteConsiderationsMeetRequirements == YesNoNotApplicableAnswer.No;

		private bool HasSpecialistBaseConsiderationsNotMetRequirements()
			=> Details.SpecialistBaseConsiderationsMeetRequirements == YesNoNotApplicableAnswer.No;

		private bool HasTrustExperienceAndGovernanceNotMetRequirements()
			=> Details.TrustExperienceAndGovernanceAnswer == YesNoNotApplicableAnswer.No;

		private bool SenProvisionNotImproved()
			=> Details.ImpactOnSenProvisionImprovesProvision == YesNoNotApplicableAnswer.No;

		private bool HasAcademyPerformanceConcerns()
			=> Details.AcademyPerformanceConcernsAnswer == YesNoNotApplicableAnswer.Yes;
	}
}
