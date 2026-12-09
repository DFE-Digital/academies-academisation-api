using Dfe.Academies.Academisation.Domain.Core.SignificantChange;
using Dfe.Academies.Academisation.Domain.SignificantChange;

namespace Dfe.Academies.Academisation.IService.ServiceModels.SignificantChange;

public class SignificantChangeProjectGetByIdResponse : SignificantChangeProjectSearchResponse
{
	public SignificantChangeConsultationDurationResponse ConsultationDuration { get; set; } = new();
	public EqualitiesImpactAssessmentResponse EqualitiesImpactAssessment { get; init; } = new();
	public SignificantChangeReligiousBodyConsultationResponse ReligiousBodyConsultation { get; set; } = new();
	public SignificantChangeProjectDatesResponse ProjectDates { get; set; } = new();
	public SignificantChangeLandTransactionResponse LandTransaction { get; set; } = new();
	public SignificantChangeOtherStakeholderEngagementResponse OtherStakeholderEngagement { get; set; } = new();
	public SignificantChangeFundingResponse Funding { get; set; } = new();
	public SignificantChangePlanningPermissionResponse PlanningPermission { get; set; } = new();
	public SignificantChangeRecommendationResponse Recommendation { get; set; } = new();
	public SignificantChangeHqtfConsiderationResponse HqtfConsideration { get; set; } = new();
	public SignificantChangeFhaRisksOrIssuesRaisedResponse FhaRisksOrIssuesRaised { get; set; } = new();
	public SignificantChangeAdmissionVariationResponse AdmissionsVariation { get; set; } = new();
	public SignificantChangeOfstedInspectionResponse OfstedInspection { get; set; } = new();
	public SignificantChangeLocalAuthorityObjectionsResponse LocalAuthorityObjections { get; set; } = new();
	public SignificantChangeAdmissionsVariationRecommendationResponse AdmissionsVariationRecommendation { get; set; } = new();
	public SignificantChangeClearanceResponse Clearance { get; set; } = new();
	public SignificantChangeSpecialSchoolSatelliteConsiderationsResponse SpecialSchoolSatelliteConsiderations { get; set; } = new();
	public SignificantChangeSatelliteSiteArrangementResponse SatelliteSiteArrangement { get; set; } = new();
	public SignificantChangeMainstreamSchoolSatelliteConsiderationsResponse MainstreamSchoolSatelliteConsiderations { get; set; } = new();
	public SignificantChangeSpecialistBaseConsiderationsResponse SpecialistBaseConsiderations { get; set; } = new();
	public SignificantChangeTrustExperienceAndGovernanceResponse TrustExperienceAndGovernance { get; set; } = new();
	public SignificantChangeLocalSenPlansResponse LocalSenPlans { get; set; } = new();
	public SignificantChangeImpactOnSenProvisionResponse ImpactOnSenProvision { get; set; } = new();
	public SignificantChangeAcademyPerformanceConcernsResponse AcademyPerformanceConcerns { get; set; } = new();
	public Decision? Decision { get; set; }
	public DateTime? DecisionDate { get; set; }

    public bool AllTasksComplete()
    {
	    string completeText = nameof(SignificantChangeTaskStatus.Completed);

        return ConsultationDuration.Status == completeText
		&& EqualitiesImpactAssessment.Status == completeText
		&& ReligiousBodyConsultation.Status == completeText
		&& ProjectDates.Status == completeText
		&& LandTransaction.Status == completeText
		&& OtherStakeholderEngagement.Status == completeText
		&& Funding.Status == completeText
		&& PlanningPermission.Status == completeText
		&& Recommendation.Status == completeText
		&& HqtfConsideration.Status == completeText
		&& FhaRisksOrIssuesRaised.Status == completeText
		&& AdmissionsVariation.Status == completeText
		&& OfstedInspection.Status == completeText
		&& LocalAuthorityObjections.Status == completeText
		&& AdmissionsVariationRecommendation.Status == completeText
		&& Clearance.Status == completeText
		&& SpecialSchoolSatelliteConsiderations.Status == completeText
		&& SatelliteSiteArrangement.Status == completeText
		&& MainstreamSchoolSatelliteConsiderations.Status == completeText
		&& SpecialistBaseConsiderations.Status == completeText
		&& TrustExperienceAndGovernance.Status == completeText
		&& LocalSenPlans.Status == completeText
		&& ImpactOnSenProvision.Status == completeText
		&& AcademyPerformanceConcerns.Status == completeText;
    }
}
