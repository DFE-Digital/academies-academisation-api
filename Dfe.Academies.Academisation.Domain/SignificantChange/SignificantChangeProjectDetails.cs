using Dfe.Academies.Academisation.Domain.Core.SignificantChange;

namespace Dfe.Academies.Academisation.Domain.SignificantChange;

public class SignificantChangeProjectDetails
{
	public string? TrustConsultedReligiousBodyNotConsultedReason { get; set; }
	public YesNoNotApplicableAnswer? TrustConsultedReligiousBodyAnswer { get; set; }
	public YesNoNotApplicableAnswer? ReligiousBodyRaisedObjection { get; set; }
	public string? ReligiousBodyRaisedObjectionReason { get; set; }
	public YesNoNotApplicableAnswer? ReligiousBodyConsentGranted { get; set; }
	public string? ReligiousBodyConsentNotGrantedReason { get; set; }
	public string? ReligiousBodySupportingEvidence { get; set; }
	public bool? WereThereAnyObjectionsRaised { get; set; }
	public string? StakeholderObjectionsDetails { get; set; }
	public YesNoNotApplicableAnswer? RelevantStakeholdersNotifiedOfAdmissionsChanges { get; set; }
	public string? RelevantStakeholdersNotifiedOfAdmissionsChangesReason { get; set; }
	public string? OtherStakeholderEngagementSupportingEvidence { get; set; }
	public bool? TrustConsultedStakeholders { get; set; }
	public string? TrustConsultedStakeholdersNotConsultedReason { get; set; }
	public DateTime? ProposedDecisionDate { get; set; }
	public DateTime? ProposedChangeDate { get; set; }
	public bool? EqualitiesImpactAssessmentCompleted { get; set; }
	public EqualitiesImpact? EqualitiesImpactIdentified { get; set; }
	public string? EqualitiesLikelyDetails { get; set; }
	public string? EqualitiesSomeImpactDetails { get; set; }
	public string? EqualitiesImpactSupportingEvidence { get; set; }
	public ConsultationDurationAnswer? ConsultationLastedMinimumThreeWeeks { get; set; }
	public string? ConsultationDurationNotMetReason { get; set; }
	public string? ConsultationDurationSupportingEvidence { get; set; }
	public FundingAnswer? FundingAnswer { get; set; }
	public string? FundingAdditionalInformation { get; set; }
	public string? FundingSupportingEvidence { get; set; }
	public HqtfConsiderationAnswer? HqtfConsiderationAnswer { get; set; }
	public string? HqtfConsiderationAdditionalInformation { get; set; }
	public string? HqtfConsiderationSupportingEvidence { get; set; }
	public bool? FhaRisksOrIssuesRaised { get; set; }
	public string? FhaRisksOrIssuesRaisedAdditionalInformation { get; set; }
	public string? FhaRisksOrIssuesRaisedSupportingEvidence { get; set; }
	public PlanningPermissionAnswer? PlanningPermission { get; set; }
	public string? PlanningPermissionSupportingEvidence { get; set; }
	public string? PlanningPermissionAdditionalInformation { get; set; }
	public string? EqualitiesImpactAssessmentNoReason { get; set; }
	public DateTime? OfstedInspectionDate { get; set; }
	public bool? MeetsOfstedStandards { get; set; }
	public string? OfstedAdditionalInformation { get; set; }
	public string? OfstedSupportingEvidence { get; set; }
	public YesNoNotApplicableAnswer? LandTransactionConsent { get; set; }
	public string? LandTransactionConsentAdditionalInfo { get; set; }
	public YesNoNotApplicableAnswer? LandTransactionApplication { get; set; }
	public string? LandTransactionApplicationAdditionalInfo { get; set; }
	public string? LandTransactionSupportingEvidence { get; set; }
	public bool? AdmissionsVariationRequired { get; set; }
	public string? AdmissionsVariationSupportingEvidence { get; set; }
	public bool? AdmissionsVariationLocalAuthoritySupportive { get; set; }
	public string? AdmissionsVariationLocalAuthoritySupportiveAdditionalInformation { get; set; }
	public bool? AdmissionsVariationPupilPlacePlanningSupportive { get; set; }
	public string? AdmissionsVariationPupilPlacePlanningSupportiveAdditionalInformation { get; set; }
	public bool? AdmissionsVariationAdmissionsTeamSupportive { get; set; }
	public string? AdmissionsVariationAdmissionsTeamSupportiveAdditionalInformation { get; set; }
	public AdmissionsVariationRecommendationAnswer? AdmissionsVariationRecommendation { get; set; }
	public Recommendation? Recommendation { get; set; }
	public string? RecommendationMoreInformation { get; set; }
	public bool? LocalAuthorityRaisedObjections { get; set; }
	public string? LocalAuthorityObjectionsFurtherInformation { get; set; }
	public string? LocalAuthoritySupportingEvidenceLink { get; set; }
	public string? RegionsGroupClearance { get; set; }
	public string? TrustRegulationClearance { get; set; }
	public YesNoNotApplicableAnswer? SpecialSchoolSatelliteConsiderationsMeetRequirements { get; set; }
	public string? SpecialSchoolSatelliteConsiderationsAdditionalInformation { get; set; }
	public string? SpecialSchoolSatelliteConsiderationsSupportingEvidence { get; set; }
	public YesNoNotApplicableAnswer? SatelliteSiteArrangementAnswer { get; set; }
	public string? SatelliteSiteArrangementAdditionalInformation { get; set; }
	public string? SatelliteSiteArrangementSupportingEvidence { get; set; }
	public YesNoNotApplicableAnswer? LocalSenPlansConflict { get; set; }
	public string? LocalSenPlansAdditionalInformation { get; set; }
	public string? LocalSenPlansSupportingEvidence { get; set; }
	public YesNoNotApplicableAnswer? ImpactOnSenProvisionImprovesProvision { get; set; }
	public string? ImpactOnSenProvisionAdditionalInformation { get; set; }
	public string? ImpactOnSenProvisionSupportingEvidence { get; set; }
	public YesNoNotApplicableAnswer? AcademyPerformanceConcernsAnswer { get; set; }
	public string? AcademyPerformanceConcernsAdditionalInformation { get; set; }
	public string? AcademyPerformanceConcernsSupportingEvidence { get; set; }
	public SignificantChangeSubtype? Subtype { get; set; }


	public SignificantChangeTaskStatus GetSatelliteSiteArrangementTaskStatus()
	{
		if (!SatelliteSiteArrangementAnswer.HasValue
		    && string.IsNullOrWhiteSpace(SatelliteSiteArrangementSupportingEvidence)
		    && string.IsNullOrWhiteSpace(SatelliteSiteArrangementAdditionalInformation))
			return SignificantChangeTaskStatus.NotStarted;

		if (SatelliteSiteArrangementAnswer.HasValue
		    && (SatelliteSiteArrangementAnswer != YesNoNotApplicableAnswer.No
		        || !string.IsNullOrWhiteSpace(SatelliteSiteArrangementAdditionalInformation)))
			return SignificantChangeTaskStatus.Completed;

		return SignificantChangeTaskStatus.InProgress;
	}
	public YesNoNotApplicableAnswer? MainstreamSchoolSatelliteConsiderationsMeetRequirements { get; set; }
	public string? MainstreamSchoolSatelliteConsiderationsAdditionalInformation { get; set; }
	public string? MainstreamSchoolSatelliteConsiderationsSupportingEvidence { get; set; }
	public YesNoNotApplicableAnswer? SpecialistBaseConsiderationsMeetRequirements { get; set; }
	public string? SpecialistBaseConsiderationsAdditionalInformation { get; set; }
	public string? SpecialistBaseConsiderationsSupportingEvidence { get; set; }
	public YesNoNotApplicableAnswer? TrustExperienceAndGovernanceAnswer { get; set; }
	public string? TrustExperienceAndGovernanceAdditionalInformation { get; set; }
	public string? TrustExperienceAndGovernanceSupportingEvidence { get; set; }

	public SignificantChangeTaskStatus GetEqualitiesTaskStatus()
	{
		if (EqualitiesImpactAssessmentCompleted is null && EqualitiesImpactIdentified is null)
		{
			return SignificantChangeTaskStatus.NotStarted;
		}

		if (EqualitiesImpactAssessmentCompleted.HasValue && EqualitiesImpactIdentified.HasValue)
		{
			return SignificantChangeTaskStatus.Completed;
		}

		return SignificantChangeTaskStatus.InProgress;
	}

	public SignificantChangeTaskStatus GetReligiousBodyConsultationTaskStatus()
	{
		if (TrustConsultedReligiousBodyAnswer is null
		    && ReligiousBodyRaisedObjection is null
		    && ReligiousBodyConsentGranted is null
		    && string.IsNullOrWhiteSpace(ReligiousBodySupportingEvidence))
			return SignificantChangeTaskStatus.NotStarted;

		if (TrustConsultedReligiousBodyAnswer.HasValue
		    && (TrustConsultedReligiousBodyAnswer is not YesNoNotApplicableAnswer.No || !string.IsNullOrWhiteSpace(TrustConsultedReligiousBodyNotConsultedReason))
		    && ReligiousBodyRaisedObjection.HasValue
		    && (ReligiousBodyRaisedObjection is not YesNoNotApplicableAnswer.Yes || !string.IsNullOrWhiteSpace(ReligiousBodyRaisedObjectionReason))
		    && ReligiousBodyConsentGranted.HasValue
		    && (ReligiousBodyConsentGranted is not YesNoNotApplicableAnswer.No || !string.IsNullOrWhiteSpace(ReligiousBodyConsentNotGrantedReason)))
			return SignificantChangeTaskStatus.Completed;

		return SignificantChangeTaskStatus.InProgress;
	}

	public SignificantChangeTaskStatus GetOtherStakeholderEngagementTaskStatus()
	{
		if (TrustConsultedStakeholders is null
		    && WereThereAnyObjectionsRaised is null
		    && RelevantStakeholdersNotifiedOfAdmissionsChanges is null
		    && string.IsNullOrWhiteSpace(OtherStakeholderEngagementSupportingEvidence))
			return SignificantChangeTaskStatus.NotStarted;

		if (
			(TrustConsultedStakeholders is true || TrustConsultedStakeholders is false && !string.IsNullOrWhiteSpace(TrustConsultedStakeholdersNotConsultedReason))
			&& (WereThereAnyObjectionsRaised is false || WereThereAnyObjectionsRaised is true && !string.IsNullOrWhiteSpace(StakeholderObjectionsDetails))
			&& (RelevantStakeholdersNotifiedOfAdmissionsChanges is YesNoNotApplicableAnswer.Yes
				|| RelevantStakeholdersNotifiedOfAdmissionsChanges is YesNoNotApplicableAnswer.NotApplicable
				|| RelevantStakeholdersNotifiedOfAdmissionsChanges is YesNoNotApplicableAnswer.No && !string.IsNullOrWhiteSpace(RelevantStakeholdersNotifiedOfAdmissionsChangesReason))
		)
			return SignificantChangeTaskStatus.Completed;

		return SignificantChangeTaskStatus.InProgress;
	}

	public SignificantChangeTaskStatus GetConfirmProjectDatesTaskStatus()
	{
		if (!ProposedDecisionDate.HasValue && !ProposedChangeDate.HasValue)
		{
			return SignificantChangeTaskStatus.NotStarted;
		}

		if (ProposedDecisionDate.HasValue && ProposedChangeDate.HasValue)
		{
			return SignificantChangeTaskStatus.Completed;
		}

		return SignificantChangeTaskStatus.InProgress;
	}

	public SignificantChangeTaskStatus GetLandTransactionTaskStatus()
	{
		if (!LandTransactionApplication.HasValue
			&& string.IsNullOrWhiteSpace(LandTransactionApplicationAdditionalInfo)
			&& !LandTransactionConsent.HasValue
			&& string.IsNullOrWhiteSpace(LandTransactionConsentAdditionalInfo)
			&& string.IsNullOrWhiteSpace(LandTransactionSupportingEvidence) )
			return SignificantChangeTaskStatus.NotStarted;

		if (LandTransactionApplication.HasValue
			&& (LandTransactionApplication != YesNoNotApplicableAnswer.No || !string.IsNullOrWhiteSpace(LandTransactionApplicationAdditionalInfo))
			&& LandTransactionConsent.HasValue
			&& (LandTransactionConsent != YesNoNotApplicableAnswer.No || !string.IsNullOrWhiteSpace(LandTransactionConsentAdditionalInfo)))
			return SignificantChangeTaskStatus.Completed;

		return SignificantChangeTaskStatus.InProgress;
	}

	public SignificantChangeTaskStatus GetConsultationDurationTaskStatus()
	{
		if (!ConsultationLastedMinimumThreeWeeks.HasValue
		    && string.IsNullOrWhiteSpace(ConsultationDurationNotMetReason)
		    && string.IsNullOrWhiteSpace(ConsultationDurationSupportingEvidence))
			return SignificantChangeTaskStatus.NotStarted;

		if (ConsultationLastedMinimumThreeWeeks is ConsultationDurationAnswer.Yes)
			return SignificantChangeTaskStatus.Completed;

		if (ConsultationLastedMinimumThreeWeeks is ConsultationDurationAnswer.No
		    && !string.IsNullOrWhiteSpace(ConsultationDurationNotMetReason))
			return SignificantChangeTaskStatus.Completed;

		return SignificantChangeTaskStatus.InProgress;
	}

	public SignificantChangeTaskStatus GetPlanningPermissionTaskStatus()
	{
		if (PlanningPermission is null)
		{
			return SignificantChangeTaskStatus.NotStarted;
		}

		return SignificantChangeTaskStatus.Completed;
	}

	public SignificantChangeTaskStatus GetAdmissionVariationTaskStatus()
	{
		if (AdmissionsVariationRequired is false) return SignificantChangeTaskStatus.Completed;
		if (
			AdmissionsVariationAdmissionsTeamSupportive is not null
			&& AdmissionsVariationLocalAuthoritySupportive is not null
			&& AdmissionsVariationPupilPlacePlanningSupportive is not null
		)
		{
			if (AdmissionsVariationLocalAuthoritySupportive is false
			    && string.IsNullOrWhiteSpace(AdmissionsVariationLocalAuthoritySupportiveAdditionalInformation)
			    || AdmissionsVariationPupilPlacePlanningSupportive is false
			    && string.IsNullOrWhiteSpace(AdmissionsVariationPupilPlacePlanningSupportiveAdditionalInformation)
			    || AdmissionsVariationAdmissionsTeamSupportive is false
			    && string.IsNullOrWhiteSpace(AdmissionsVariationAdmissionsTeamSupportiveAdditionalInformation))
			{
				return SignificantChangeTaskStatus.InProgress;
			}

			return SignificantChangeTaskStatus.Completed;
		}

		return SignificantChangeTaskStatus.NotStarted;
	}

	public SignificantChangeTaskStatus GetFundingTaskStatus()
	{
		if (!FundingAnswer.HasValue && string.IsNullOrWhiteSpace(FundingAdditionalInformation) &&
		    string.IsNullOrWhiteSpace(FundingSupportingEvidence))
		{
			return SignificantChangeTaskStatus.NotStarted;
		}

		if (FundingAnswer is SignificantChange.FundingAnswer.No &&
		    string.IsNullOrWhiteSpace(FundingAdditionalInformation))
		{
			return SignificantChangeTaskStatus.InProgress;
		}

		return FundingAnswer.HasValue
			? SignificantChangeTaskStatus.Completed
			: SignificantChangeTaskStatus.InProgress;
	}

	public SignificantChangeTaskStatus GetRecommendationTaskStatus()
	{
		if (!Recommendation.HasValue && string.IsNullOrWhiteSpace(RecommendationMoreInformation))
			return SignificantChangeTaskStatus.NotStarted;

		if (Recommendation.HasValue)
			return SignificantChangeTaskStatus.Completed;

		return SignificantChangeTaskStatus.InProgress;
	}

	public SignificantChangeTaskStatus GetHqtfConsiderationTaskStatus()
	{
		if (HqtfConsiderationAnswer is null)
		{
			return SignificantChangeTaskStatus.NotStarted;
		}

		return SignificantChangeTaskStatus.Completed;
	}

	public SignificantChangeTaskStatus GetOfstedTaskStatus()
	{
		if (OfstedInspectionDate is null)
		{
			return SignificantChangeTaskStatus.NotStarted;
		}

		return SignificantChangeTaskStatus.Completed;
	}

	public SignificantChangeTaskStatus GetFhaRisksOrIssuesRaisedTaskStatus()
	{
		return FhaRisksOrIssuesRaised.HasValue
			? SignificantChangeTaskStatus.Completed
			: SignificantChangeTaskStatus.NotStarted;
	}

	public SignificantChangeTaskStatus GetAdmissionsVariationRecommendationTaskStatus()
	{
		if (AdmissionsVariationRecommendation.HasValue)
		{
			return SignificantChangeTaskStatus.Completed;
		}

		return SignificantChangeTaskStatus.NotStarted;
	}

	public SignificantChangeTaskStatus GetLocalAuthorityObjectionsTaskStatus()
	{
		if (!LocalAuthorityRaisedObjections.HasValue
		    && string.IsNullOrWhiteSpace(LocalAuthorityObjectionsFurtherInformation)
		    && string.IsNullOrWhiteSpace(LocalAuthoritySupportingEvidenceLink))
		{
			return SignificantChangeTaskStatus.NotStarted;
		}
		
		if (LocalAuthorityRaisedObjections is false)
		{
			return SignificantChangeTaskStatus.Completed;
		}

		if (LocalAuthorityRaisedObjections is true
		    && !string.IsNullOrWhiteSpace(LocalAuthorityObjectionsFurtherInformation))
		{
			return SignificantChangeTaskStatus.Completed;
		}

		return SignificantChangeTaskStatus.InProgress;
	}

	public SignificantChangeTaskStatus GetClearanceTaskStatus()
	{
		var hasRegionsGroupClearance = !string.IsNullOrWhiteSpace(RegionsGroupClearance);
		var hasTrustRegulationClearance = !string.IsNullOrWhiteSpace(TrustRegulationClearance);

		if (!hasRegionsGroupClearance && !hasTrustRegulationClearance)
			return SignificantChangeTaskStatus.NotStarted;

		if (hasRegionsGroupClearance && hasTrustRegulationClearance)
			return SignificantChangeTaskStatus.Completed;

		return SignificantChangeTaskStatus.InProgress;
	}

	public SignificantChangeTaskStatus GetSpecialSchoolSatelliteConsiderationsTaskStatus()
	{
		if (SpecialSchoolSatelliteConsiderationsMeetRequirements.HasValue)
		{
			return SignificantChangeTaskStatus.Completed;
		}

		return SignificantChangeTaskStatus.NotStarted;
	}

	public SignificantChangeTaskStatus GetMainstreamSchoolSatelliteConsiderationsTaskStatus()
	{
		if (!MainstreamSchoolSatelliteConsiderationsMeetRequirements.HasValue)
			return SignificantChangeTaskStatus.NotStarted;

		if (MainstreamSchoolSatelliteConsiderationsMeetRequirements == YesNoNotApplicableAnswer.No
			&& string.IsNullOrWhiteSpace(MainstreamSchoolSatelliteConsiderationsAdditionalInformation))
			return SignificantChangeTaskStatus.InProgress;

		return SignificantChangeTaskStatus.Completed;
	}

	public SignificantChangeTaskStatus GetSpecialistBaseConsiderationsTaskStatus()
	{
		if (!SpecialistBaseConsiderationsMeetRequirements.HasValue)
			return SignificantChangeTaskStatus.NotStarted;

		if (SpecialistBaseConsiderationsMeetRequirements == YesNoNotApplicableAnswer.No
			&& string.IsNullOrWhiteSpace(SpecialistBaseConsiderationsAdditionalInformation))
			return SignificantChangeTaskStatus.InProgress;

		return SignificantChangeTaskStatus.Completed;
	}

	public SignificantChangeTaskStatus GetTrustExperienceAndGovernanceTaskStatus()
	{
		if (!TrustExperienceAndGovernanceAnswer.HasValue)
			return SignificantChangeTaskStatus.NotStarted;

		if (TrustExperienceAndGovernanceAnswer == YesNoNotApplicableAnswer.No
			&& string.IsNullOrWhiteSpace(TrustExperienceAndGovernanceAdditionalInformation))
			return SignificantChangeTaskStatus.InProgress;

		return SignificantChangeTaskStatus.Completed;
	}

	public SignificantChangeTaskStatus GetLocalSenPlansTaskStatus()
	{
		if (!LocalSenPlansConflict.HasValue)
			return SignificantChangeTaskStatus.NotStarted;

		if (LocalSenPlansConflict == YesNoNotApplicableAnswer.Yes
		    && string.IsNullOrWhiteSpace(LocalSenPlansAdditionalInformation))
			return SignificantChangeTaskStatus.InProgress;

		return SignificantChangeTaskStatus.Completed;
	}

	public SignificantChangeTaskStatus GetImpactOnSenProvisionTaskStatus()
	{
		if (!ImpactOnSenProvisionImprovesProvision.HasValue)
			return SignificantChangeTaskStatus.NotStarted;

		if (ImpactOnSenProvisionImprovesProvision == YesNoNotApplicableAnswer.No
		    && string.IsNullOrWhiteSpace(ImpactOnSenProvisionAdditionalInformation))
			return SignificantChangeTaskStatus.InProgress;

		return SignificantChangeTaskStatus.Completed;
	}

	public SignificantChangeTaskStatus GetAcademyPerformanceConcernsTaskStatus()
	{
		if (!AcademyPerformanceConcernsAnswer.HasValue)
			return SignificantChangeTaskStatus.NotStarted;

		if (AcademyPerformanceConcernsAnswer == YesNoNotApplicableAnswer.Yes
		    && string.IsNullOrWhiteSpace(AcademyPerformanceConcernsAdditionalInformation))
			return SignificantChangeTaskStatus.InProgress;

		return SignificantChangeTaskStatus.Completed;
	}
}
