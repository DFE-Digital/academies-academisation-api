using System;
using Dfe.Academies.Academisation.Domain.SignificantChange;
using FluentAssertions;
using Xunit;

namespace Dfe.Academies.Academisation.Domain.UnitTest.SignificantChange
{
	public class SignificantChangeProjectTierTests
	{
		public enum TierTwoTrigger
		{
			AdmissionsVariationLocalAuthorityNotSupportive,
			AdmissionsVariationPupilPlacePlanningNotSupportive,
			AdmissionsVariationAdmissionsTeamNotSupportive,
			ConsultationDurationExplicitNo,
			TrustNotConsultedStakeholders,
			StakeholderObjectionsRaised,
			RelevantStakeholdersNotNotifiedOfAdmissionsChanges,
			LocalAuthorityRaisedObjections,
			ReligiousBodyNotConsulted,
			ReligiousBodyRaisedObjection,
			ReligiousBodyConsentNotGranted,
			OfstedStandardsNotMet,
			EqualitiesImpactAssessmentNotCompleted,
			EqualitiesImpactLikely,
			EqualitiesImpactSomeImpact,
			LandTransactionApplicationNotSubmitted,
			LandTransactionConsentNotGranted,
			PlanningPermissionNotSecured,
			FundingNotSecured,
			FhaRisksOrIssuesRaised,
			HqtfIssuesOrRisksIdentified,
			SpecialSchoolSatelliteConsiderations
		}

		[Fact]
		public void SetProjectTier_WhenAllAnswersAreTierOne_SetsTierOne()
		{
			var project = CreateTierOneProject(tier: 2);

			project.SetProjectTier();

			project.Tier.Should().Be(1);
		}

		[Theory]
		[InlineData(YesNoNotApplicableAnswer.Yes)]
		[InlineData(YesNoNotApplicableAnswer.NotApplicable)]
		[InlineData(null)]
		public void SetMainstreamSchoolSatelliteConsiderations_WhenNoLongerNo_ClearsDetailsAndRecalculatesTier(YesNoNotApplicableAnswer? answer)
		{
			var project = CreateTierOneProject();
			project.SetMainstreamSchoolSatelliteConsiderations(YesNoNotApplicableAnswer.No, "Requirements gap", "Evidence");
			project.Tier.Should().Be(2);
			project.Details.MainstreamSchoolSatelliteConsiderationsAdditionalInformation.Should().Be("Requirements gap");

			project.SetMainstreamSchoolSatelliteConsiderations(answer, "Stale details", "Updated evidence");

			project.Tier.Should().Be(1);
			project.Details.MainstreamSchoolSatelliteConsiderationsMeetRequirements.Should().Be(answer);
			project.Details.MainstreamSchoolSatelliteConsiderationsAdditionalInformation.Should().BeNull();
			project.Details.MainstreamSchoolSatelliteConsiderationsSupportingEvidence.Should().Be("Updated evidence");
		}

		[Theory]
		[InlineData(3, false, 3)]
		[InlineData(1, true, 2)]
		public void SetMainstreamSchoolSatelliteConsiderations_PreservesOtherTierTriggers(byte tier, bool otherTrigger, byte expected)
		{
			var project = CreateTierOneProject(tier);
			project.Details.FhaRisksOrIssuesRaised = otherTrigger;

			project.SetMainstreamSchoolSatelliteConsiderations(YesNoNotApplicableAnswer.No, "Details", null);
			project.SetMainstreamSchoolSatelliteConsiderations(YesNoNotApplicableAnswer.Yes, null, null);

			project.Tier.Should().Be(expected);
		}

		[Theory]
		[InlineData(null, null, SignificantChangeTaskStatus.NotStarted)]
		[InlineData(YesNoNotApplicableAnswer.No, null, SignificantChangeTaskStatus.InProgress)]
		[InlineData(YesNoNotApplicableAnswer.No, " ", SignificantChangeTaskStatus.InProgress)]
		[InlineData(YesNoNotApplicableAnswer.No, "Details", SignificantChangeTaskStatus.Completed)]
		[InlineData(YesNoNotApplicableAnswer.Yes, null, SignificantChangeTaskStatus.Completed)]
		[InlineData(YesNoNotApplicableAnswer.NotApplicable, null, SignificantChangeTaskStatus.Completed)]
		public void GetMainstreamSchoolSatelliteConsiderationsTaskStatus_RequiresDetailsOnlyForNo(
			YesNoNotApplicableAnswer? answer, string? details, SignificantChangeTaskStatus expected)
		{
			var project = CreateTierOneProject();
			project.SetMainstreamSchoolSatelliteConsiderations(answer, details, null);

			project.Details.GetMainstreamSchoolSatelliteConsiderationsTaskStatus().Should().Be(expected);
		}

		[Theory]
		[InlineData(YesNoNotApplicableAnswer.Yes)]
		[InlineData(YesNoNotApplicableAnswer.NotApplicable)]
		[InlineData(null)]
		public void SetSpecialistBaseConsiderations_WhenNoLongerNo_ClearsDetailsAndRecalculatesTier(YesNoNotApplicableAnswer? answer)
		{
			var project = CreateTierOneProject();
			project.SetSpecialistBaseConsiderations(YesNoNotApplicableAnswer.No, "Requirements gap", "Evidence");
			project.Tier.Should().Be(2);
			project.Details.SpecialistBaseConsiderationsAdditionalInformation.Should().Be("Requirements gap");

			project.SetSpecialistBaseConsiderations(answer, "Stale details", "Updated evidence");

			project.Tier.Should().Be(1);
			project.Details.SpecialistBaseConsiderationsMeetRequirements.Should().Be(answer);
			project.Details.SpecialistBaseConsiderationsAdditionalInformation.Should().BeNull();
			project.Details.SpecialistBaseConsiderationsSupportingEvidence.Should().Be("Updated evidence");
		}

		[Theory]
		[InlineData(3, false, 3)]
		[InlineData(1, true, 2)]
		public void SetSpecialistBaseConsiderations_PreservesOtherTierTriggers(byte tier, bool otherTrigger, byte expected)
		{
			var project = CreateTierOneProject(tier);
			project.Details.FhaRisksOrIssuesRaised = otherTrigger;

			project.SetSpecialistBaseConsiderations(YesNoNotApplicableAnswer.No, "Details", null);
			project.SetSpecialistBaseConsiderations(YesNoNotApplicableAnswer.Yes, null, null);

			project.Tier.Should().Be(expected);
		}

		[Theory]
		[InlineData(null, null, SignificantChangeTaskStatus.NotStarted)]
		[InlineData(YesNoNotApplicableAnswer.No, null, SignificantChangeTaskStatus.InProgress)]
		[InlineData(YesNoNotApplicableAnswer.No, " ", SignificantChangeTaskStatus.InProgress)]
		[InlineData(YesNoNotApplicableAnswer.No, "Details", SignificantChangeTaskStatus.Completed)]
		[InlineData(YesNoNotApplicableAnswer.Yes, null, SignificantChangeTaskStatus.Completed)]
		[InlineData(YesNoNotApplicableAnswer.NotApplicable, null, SignificantChangeTaskStatus.Completed)]
		public void GetSpecialistBaseConsiderationsTaskStatus_RequiresDetailsOnlyForNo(
			YesNoNotApplicableAnswer? answer, string? details, SignificantChangeTaskStatus expected)
		{
			var project = CreateTierOneProject();
			project.SetSpecialistBaseConsiderations(answer, details, null);

			project.Details.GetSpecialistBaseConsiderationsTaskStatus().Should().Be(expected);
		}

		[Theory]
		[InlineData(YesNoNotApplicableAnswer.Yes)]
		[InlineData(YesNoNotApplicableAnswer.NotApplicable)]
		[InlineData(null)]
		public void SetTrustExperienceAndGovernance_WhenNoLongerNo_ClearsDetailsAndRecalculatesTier(YesNoNotApplicableAnswer? answer)
		{
			var project = CreateTierOneProject();
			project.SetTrustExperienceAndGovernance(YesNoNotApplicableAnswer.No, "Governance gap", "Evidence");
			project.Tier.Should().Be(2);

			project.SetTrustExperienceAndGovernance(answer, "Stale details", "Updated evidence");

			project.Tier.Should().Be(1);
			project.Details.TrustExperienceAndGovernanceAnswer.Should().Be(answer);
			project.Details.TrustExperienceAndGovernanceAdditionalInformation.Should().BeNull();
			project.Details.TrustExperienceAndGovernanceSupportingEvidence.Should().Be("Updated evidence");
		}

		[Theory]
		[InlineData(YesNoNotApplicableAnswer.No)]
		[InlineData(YesNoNotApplicableAnswer.NotApplicable)]
		[InlineData(null)]
		public void SetLocalSenPlans_WhenNoLongerYes_ClearsDetailsAndRecalculatesTier(YesNoNotApplicableAnswer? answer)
		{
			var project = CreateTierOneProject();
			project.SetLocalSenPlans(YesNoNotApplicableAnswer.Yes, "Conflicts with plan", "Evidence");
			project.Tier.Should().Be(2);
			project.Details.LocalSenPlansAdditionalInformation.Should().Be("Conflicts with plan");

			project.SetLocalSenPlans(answer, "Stale details", "Updated evidence");

			project.Tier.Should().Be(1);
			project.Details.LocalSenPlansConflict.Should().Be(answer);
			project.Details.LocalSenPlansAdditionalInformation.Should().BeNull();
			project.Details.LocalSenPlansSupportingEvidence.Should().Be("Updated evidence");
		}

		[Theory]
		[InlineData(3, false, 3)]
		[InlineData(1, true, 2)]
		public void SetLocalSenPlans_PreservesOtherTierTriggers(byte tier, bool otherTrigger, byte expected)
		{
			var project = CreateTierOneProject(tier);
			project.Details.FhaRisksOrIssuesRaised = otherTrigger;

			project.SetLocalSenPlans(YesNoNotApplicableAnswer.Yes, "Details", null);
			project.SetLocalSenPlans(YesNoNotApplicableAnswer.No, null, null);

			project.Tier.Should().Be(expected);
		}

		[Theory]
		[InlineData(null, null, SignificantChangeTaskStatus.NotStarted)]
		[InlineData(YesNoNotApplicableAnswer.No, null, SignificantChangeTaskStatus.InProgress)]
		[InlineData(YesNoNotApplicableAnswer.No, "Details", SignificantChangeTaskStatus.Completed)]
		[InlineData(YesNoNotApplicableAnswer.Yes, null, SignificantChangeTaskStatus.Completed)]
		public void GetTrustExperienceAndGovernanceTaskStatus_RequiresDetailsOnlyForNo(
			YesNoNotApplicableAnswer? answer, string? details, SignificantChangeTaskStatus expected)
		{
			var project = CreateTierOneProject();
			project.SetTrustExperienceAndGovernance(answer, details, null);

			project.Details.GetTrustExperienceAndGovernanceTaskStatus().Should().Be(expected);
		}

		[Theory]
		[InlineData(null, null, SignificantChangeTaskStatus.NotStarted)]
		[InlineData(YesNoNotApplicableAnswer.Yes, null, SignificantChangeTaskStatus.InProgress)]
		[InlineData(YesNoNotApplicableAnswer.Yes, " ", SignificantChangeTaskStatus.InProgress)]
		[InlineData(YesNoNotApplicableAnswer.Yes, "Details", SignificantChangeTaskStatus.Completed)]
		[InlineData(YesNoNotApplicableAnswer.No, null, SignificantChangeTaskStatus.Completed)]
		[InlineData(YesNoNotApplicableAnswer.NotApplicable, null, SignificantChangeTaskStatus.Completed)]
		public void GetLocalSenPlansTaskStatus_RequiresDetailsOnlyForYes(
			YesNoNotApplicableAnswer? answer, string? details, SignificantChangeTaskStatus expected)
		{
			var project = CreateTierOneProject();
			project.SetLocalSenPlans(answer, details, null);

			project.Details.GetLocalSenPlansTaskStatus().Should().Be(expected);
		}

		[Theory]
		[InlineData(YesNoNotApplicableAnswer.Yes)]
		[InlineData(YesNoNotApplicableAnswer.NotApplicable)]
		[InlineData(null)]
		public void SetImpactOnSenProvision_WhenNoLongerNo_ClearsDetailsAndRecalculatesTier(YesNoNotApplicableAnswer? answer)
		{
			var project = CreateTierOneProject();
			project.SetImpactOnSenProvision(YesNoNotApplicableAnswer.No, "Provision reduced", "Evidence");
			project.Tier.Should().Be(2);
			project.Details.ImpactOnSenProvisionAdditionalInformation.Should().Be("Provision reduced");

			project.SetImpactOnSenProvision(answer, "Stale details", "Updated evidence");

			project.Tier.Should().Be(1);
			project.Details.ImpactOnSenProvisionImprovesProvision.Should().Be(answer);
			project.Details.ImpactOnSenProvisionAdditionalInformation.Should().BeNull();
			project.Details.ImpactOnSenProvisionSupportingEvidence.Should().Be("Updated evidence");
		}

		[Theory]
		[InlineData(3, false, 3)]
		[InlineData(1, true, 2)]
		public void SetImpactOnSenProvision_PreservesOtherTierTriggers(byte tier, bool otherTrigger, byte expected)
		{
			var project = CreateTierOneProject(tier);
			project.Details.FhaRisksOrIssuesRaised = otherTrigger;

			project.SetImpactOnSenProvision(YesNoNotApplicableAnswer.No, "Details", null);
			project.SetImpactOnSenProvision(YesNoNotApplicableAnswer.Yes, null, null);

			project.Tier.Should().Be(expected);
		}

		[Theory]
		[InlineData(null, null, SignificantChangeTaskStatus.NotStarted)]
		[InlineData(YesNoNotApplicableAnswer.No, null, SignificantChangeTaskStatus.InProgress)]
		[InlineData(YesNoNotApplicableAnswer.No, " ", SignificantChangeTaskStatus.InProgress)]
		[InlineData(YesNoNotApplicableAnswer.No, "Details", SignificantChangeTaskStatus.Completed)]
		[InlineData(YesNoNotApplicableAnswer.Yes, null, SignificantChangeTaskStatus.Completed)]
		[InlineData(YesNoNotApplicableAnswer.NotApplicable, null, SignificantChangeTaskStatus.Completed)]
		public void GetImpactOnSenProvisionTaskStatus_RequiresDetailsOnlyForNo(
			YesNoNotApplicableAnswer? answer, string? details, SignificantChangeTaskStatus expected)
		{
			var project = CreateTierOneProject();
			project.SetImpactOnSenProvision(answer, details, null);

			project.Details.GetImpactOnSenProvisionTaskStatus().Should().Be(expected);
		}

		[Theory]
		[InlineData(YesNoNotApplicableAnswer.No)]
		[InlineData(YesNoNotApplicableAnswer.NotApplicable)]
		[InlineData(null)]
		public void SetAcademyPerformanceConcerns_WhenNoLongerYes_ClearsDetailsAndRecalculatesTier(YesNoNotApplicableAnswer? answer)
		{
			var project = CreateTierOneProject();
			project.SetAcademyPerformanceConcerns(YesNoNotApplicableAnswer.Yes, "Performance concerns", "Evidence");
			project.Tier.Should().Be(2);
			project.Details.AcademyPerformanceConcernsAdditionalInformation.Should().Be("Performance concerns");

			project.SetAcademyPerformanceConcerns(answer, "Stale details", "Updated evidence");

			project.Tier.Should().Be(1);
			project.Details.AcademyPerformanceConcernsAnswer.Should().Be(answer);
			project.Details.AcademyPerformanceConcernsAdditionalInformation.Should().BeNull();
			project.Details.AcademyPerformanceConcernsSupportingEvidence.Should().Be("Updated evidence");
		}

		[Theory]
		[InlineData(3, false, 3)]
		[InlineData(1, true, 2)]
		public void SetAcademyPerformanceConcerns_PreservesOtherTierTriggers(byte tier, bool otherTrigger, byte expected)
		{
			var project = CreateTierOneProject(tier);
			project.Details.FhaRisksOrIssuesRaised = otherTrigger;

			project.SetAcademyPerformanceConcerns(YesNoNotApplicableAnswer.Yes, "Details", null);
			project.SetAcademyPerformanceConcerns(YesNoNotApplicableAnswer.No, null, null);

			project.Tier.Should().Be(expected);
		}

		[Theory]
		[InlineData(null, null, SignificantChangeTaskStatus.NotStarted)]
		[InlineData(YesNoNotApplicableAnswer.Yes, null, SignificantChangeTaskStatus.InProgress)]
		[InlineData(YesNoNotApplicableAnswer.Yes, " ", SignificantChangeTaskStatus.InProgress)]
		[InlineData(YesNoNotApplicableAnswer.Yes, "Details", SignificantChangeTaskStatus.Completed)]
		[InlineData(YesNoNotApplicableAnswer.No, null, SignificantChangeTaskStatus.Completed)]
		[InlineData(YesNoNotApplicableAnswer.NotApplicable, null, SignificantChangeTaskStatus.Completed)]
		public void GetAcademyPerformanceConcernsTaskStatus_RequiresDetailsOnlyForYes(
			YesNoNotApplicableAnswer? answer, string? details, SignificantChangeTaskStatus expected)
		{
			var project = CreateTierOneProject();
			project.SetAcademyPerformanceConcerns(answer, details, null);

			project.Details.GetAcademyPerformanceConcernsTaskStatus().Should().Be(expected);
		}

		[Fact]
		public void SetProjectTier_WhenConsultationIsNoSatisfactoryConsultationCarriedOut_SetsTierOne()
		{
			var project = CreateTierOneProject();
			project.Details.ConsultationLastedMinimumThreeWeeks = ConsultationDurationAnswer.NoSatisfactoryConsultationCarriedOut;

			project.SetProjectTier();

			project.Tier.Should().Be(1);
		}

		[Theory]
		[MemberData(nameof(TierTwoTriggerScenarios))]
		public void SetProjectTier_WhenSingleTierTwoTriggerIsMet_SetsTierTwo(
			string scenario,
			TierTwoTrigger trigger)
		{
			var project = CreateTierOneProject();
			ApplyTierTwoTrigger(project, trigger);

			project.SetProjectTier();

			project.Tier.Should().Be(2, scenario);
		}

		public static TheoryData<string, TierTwoTrigger> TierTwoTriggerScenarios =>
			new()
			{
				{
					"admissions variation local authority is not supportive",
					TierTwoTrigger.AdmissionsVariationLocalAuthorityNotSupportive
				},
				{
					"admissions variation pupil place planning team is not supportive",
					TierTwoTrigger.AdmissionsVariationPupilPlacePlanningNotSupportive
				},
				{
					"admissions variation admissions team is not supportive",
					TierTwoTrigger.AdmissionsVariationAdmissionsTeamNotSupportive
				},
				{
					"consultation duration explicit no",
					TierTwoTrigger.ConsultationDurationExplicitNo
				},
				{
					"trust has not consulted stakeholders",
					TierTwoTrigger.TrustNotConsultedStakeholders
				},
				{
					"stakeholder objections were raised",
					TierTwoTrigger.StakeholderObjectionsRaised
				},
				{
					"relevant stakeholders were not notified of admissions changes",
					TierTwoTrigger.RelevantStakeholdersNotNotifiedOfAdmissionsChanges
				},
				{
					"local authority has raised objections",
					TierTwoTrigger.LocalAuthorityRaisedObjections
				},
				{
					"religious body was not consulted",
					TierTwoTrigger.ReligiousBodyNotConsulted
				},
				{
					"religious body has raised an objection",
					TierTwoTrigger.ReligiousBodyRaisedObjection
				},
				{
					"religious body consent was not granted",
					TierTwoTrigger.ReligiousBodyConsentNotGranted
				},
				{
					"ofsted standards are not met",
					TierTwoTrigger.OfstedStandardsNotMet
				},
				{
					"equalities impact assessment has not been completed",
					TierTwoTrigger.EqualitiesImpactAssessmentNotCompleted
				},
				{
					"equalities impact is likely",
					TierTwoTrigger.EqualitiesImpactLikely
				},
				{
					"equalities impact has some impact",
					TierTwoTrigger.EqualitiesImpactSomeImpact
				},
				{
					"land transaction application has not been submitted",
					TierTwoTrigger.LandTransactionApplicationNotSubmitted
				},
				{
					"land transaction consent has not been granted",
					TierTwoTrigger.LandTransactionConsentNotGranted
				},
				{
					"planning permission has not been secured",
					TierTwoTrigger.PlanningPermissionNotSecured
				},
				{
					"funding has not been secured",
					TierTwoTrigger.FundingNotSecured
				},
				{
					"fha risks or issues have been raised",
					TierTwoTrigger.FhaRisksOrIssuesRaised
				},
				{
					"hqtf issues or risks have been identified",
					TierTwoTrigger.HqtfIssuesOrRisksIdentified
				},
				{
					"does not meet the requirements for satellite sites",
					TierTwoTrigger.SpecialSchoolSatelliteConsiderations
				}
			};

		private static void ApplyTierTwoTrigger(SignificantChangeProject project, TierTwoTrigger trigger)
		{
			switch (trigger)
			{
				case TierTwoTrigger.AdmissionsVariationLocalAuthorityNotSupportive:
					project.Details.AdmissionsVariationLocalAuthoritySupportive = false;
					break;
				case TierTwoTrigger.AdmissionsVariationPupilPlacePlanningNotSupportive:
					project.Details.AdmissionsVariationPupilPlacePlanningSupportive = false;
					break;
				case TierTwoTrigger.AdmissionsVariationAdmissionsTeamNotSupportive:
					project.Details.AdmissionsVariationAdmissionsTeamSupportive = false;
					break;
				case TierTwoTrigger.ConsultationDurationExplicitNo:
					project.Details.ConsultationLastedMinimumThreeWeeks = ConsultationDurationAnswer.No;
					break;
				case TierTwoTrigger.TrustNotConsultedStakeholders:
					project.Details.TrustConsultedStakeholders = false;
					break;
				case TierTwoTrigger.StakeholderObjectionsRaised:
					project.Details.WereThereAnyObjectionsRaised = true;
					break;
				case TierTwoTrigger.RelevantStakeholdersNotNotifiedOfAdmissionsChanges:
					project.Details.RelevantStakeholdersNotifiedOfAdmissionsChanges = YesNoNotApplicableAnswer.No;
					break;
				case TierTwoTrigger.LocalAuthorityRaisedObjections:
					project.Details.LocalAuthorityRaisedObjections = true;
					break;
				case TierTwoTrigger.ReligiousBodyNotConsulted:
					project.Details.TrustConsultedReligiousBodyAnswer = YesNoNotApplicableAnswer.No;
					break;
				case TierTwoTrigger.ReligiousBodyRaisedObjection:
					project.Details.ReligiousBodyRaisedObjection = YesNoNotApplicableAnswer.Yes;
					break;
				case TierTwoTrigger.ReligiousBodyConsentNotGranted:
					project.Details.ReligiousBodyConsentGranted = YesNoNotApplicableAnswer.No;
					break;
				case TierTwoTrigger.OfstedStandardsNotMet:
					project.Details.MeetsOfstedStandards = false;
					break;
				case TierTwoTrigger.EqualitiesImpactAssessmentNotCompleted:
					project.Details.EqualitiesImpactAssessmentCompleted = false;
					break;
				case TierTwoTrigger.EqualitiesImpactLikely:
					project.Details.EqualitiesImpactIdentified = EqualitiesImpact.Likely;
					break;
				case TierTwoTrigger.EqualitiesImpactSomeImpact:
					project.Details.EqualitiesImpactIdentified = EqualitiesImpact.SomeImpact;
					break;
				case TierTwoTrigger.LandTransactionApplicationNotSubmitted:
					project.Details.LandTransactionApplication = YesNoNotApplicableAnswer.No;
					break;
				case TierTwoTrigger.LandTransactionConsentNotGranted:
					project.Details.LandTransactionConsent = YesNoNotApplicableAnswer.No;
					break;
				case TierTwoTrigger.PlanningPermissionNotSecured:
					project.Details.PlanningPermission = PlanningPermissionAnswer.No;
					break;
				case TierTwoTrigger.FundingNotSecured:
					project.Details.FundingAnswer = FundingAnswer.No;
					break;
				case TierTwoTrigger.FhaRisksOrIssuesRaised:
					project.Details.FhaRisksOrIssuesRaised = true;
					break;
				case TierTwoTrigger.HqtfIssuesOrRisksIdentified:
					project.Details.HqtfConsiderationAnswer = HqtfConsiderationAnswer.Yes;
					break;
				case TierTwoTrigger.SpecialSchoolSatelliteConsiderations:
					project.Details.SpecialSchoolSatelliteConsiderationsMeetRequirements = YesNoNotApplicableAnswer.No;
					break;
				default:
					throw new ArgumentOutOfRangeException(nameof(trigger), trigger, "Unknown tier-two trigger");
			}
		}

		private static SignificantChangeProject CreateTierOneProject(byte tier = 1)
		{
			var project = CreateProject(tier);

			project.Details.AdmissionsVariationRequired = true;
			project.Details.AdmissionsVariationLocalAuthoritySupportive = true;
			project.Details.AdmissionsVariationPupilPlacePlanningSupportive = true;
			project.Details.AdmissionsVariationAdmissionsTeamSupportive = true;
			project.Details.ConsultationLastedMinimumThreeWeeks = ConsultationDurationAnswer.Yes;
			project.Details.TrustConsultedStakeholders = true;
			project.Details.WereThereAnyObjectionsRaised = false;
			project.Details.RelevantStakeholdersNotifiedOfAdmissionsChanges = YesNoNotApplicableAnswer.Yes;
			project.Details.LocalAuthorityRaisedObjections = false;
			project.Details.TrustConsultedReligiousBodyAnswer = YesNoNotApplicableAnswer.Yes;
			project.Details.ReligiousBodyRaisedObjection = YesNoNotApplicableAnswer.No;
			project.Details.ReligiousBodyConsentGranted = YesNoNotApplicableAnswer.Yes;
			project.Details.MeetsOfstedStandards = true;
			project.Details.EqualitiesImpactAssessmentCompleted = true;
			project.Details.EqualitiesImpactIdentified = EqualitiesImpact.Unlikely;
			project.Details.LandTransactionApplication = YesNoNotApplicableAnswer.Yes;
			project.Details.LandTransactionConsent = YesNoNotApplicableAnswer.Yes;
			project.Details.PlanningPermission = PlanningPermissionAnswer.Yes;
			project.Details.FundingAnswer = FundingAnswer.Yes;
			project.Details.FhaRisksOrIssuesRaised = false;
			project.Details.HqtfConsiderationAnswer = HqtfConsiderationAnswer.No;
			project.Details.SpecialSchoolSatelliteConsiderationsMeetRequirements = YesNoNotApplicableAnswer.Yes;

			return project;
		}

		private static SignificantChangeProject CreateProject(byte tier = 1)
		{
			return new SignificantChangeProject(
				SignificantChangeStatus.PreDecision,
				new SignificantChangeProjectOptions(
					urn: 123456,
					tier: tier,
					trustName: "Example trust",
					trustUkprn: "10012345",
					typeOfSignificantChange: "example",
					schoolName: "Example school"));
		}
	}
}
