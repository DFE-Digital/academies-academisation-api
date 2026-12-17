using AutoMapper;
using Dfe.Academies.Academisation.Domain.Core.SignificantChange;
using Dfe.Academies.Academisation.Domain.SignificantChange;
using Dfe.Academies.Academisation.IService.ServiceModels.Legacy.ProjectAggregate;
using Dfe.Academies.Academisation.IService.ServiceModels.SignificantChange;
using Dfe.Academies.Academisation.Service.Mappers.SignificantChange;
using Dfe.Academies.Academisation.Service.Queries.SignificantChange;
using FluentAssertions;
using MediatR;
using Moq;
using Xunit;

namespace Dfe.Academies.Academisation.Service.UnitTest.Queries.SignificantChange
{
	public class GetSignificantChangeProjectByIdQueryHandlerTests
	{
		private readonly Mock<ISignificantChangeProjectRepository> _repositoryMock;
		private readonly Mock<ISignificantChangeApplicationImportLogRepository> _importLogRepositoryMock;
		private readonly Mock<ISender> _senderMock;
		private readonly GetSignificantChangeProjectByIdQueryHandler _handler;

		public GetSignificantChangeProjectByIdQueryHandlerTests()
		{
			_repositoryMock = new Mock<ISignificantChangeProjectRepository>();
			_importLogRepositoryMock = new Mock<ISignificantChangeApplicationImportLogRepository>();
			var mapperConfiguration = new MapperConfiguration(configuration =>
				configuration.AddProfile<SignificantChangeProjectMappingProfile>());
			mapperConfiguration.AssertConfigurationIsValid();
			var mapper = mapperConfiguration.CreateMapper();
			_senderMock = new Mock<ISender>();
			_importLogRepositoryMock
				.Setup(repository => repository.GetLatestCompletedForProjectId(It.IsAny<int>(), It.IsAny<CancellationToken>()))
				.ReturnsAsync((SignificantChangeApplicationImportLog?)null);

			_handler = new GetSignificantChangeProjectByIdQueryHandler(
				_repositoryMock.Object,
				_importLogRepositoryMock.Object,
				mapper,
				_senderMock.Object);
		}

		[Fact]
		public async Task Handle_ProjectExists_ReturnsMappedResponse()
		{
			var proposedDecisionDate = DateTime.UtcNow.AddDays(10);
			var proposedChangeDate = DateTime.UtcNow.AddDays(20);
			var landTransactionApplication = YesNoNotApplicableAnswer.NotApplicable;
			string landTransactionApplicationAdditionalInfo = "application details";
			var landTransactionConsent = YesNoNotApplicableAnswer.Yes;
			string landtransactionConsentAdditionalInfo = "consent details";
			string landTransactionSupportingEvidence = "evidence link";

			var query = new GetSignificantChangeProjectByIdQuery(10);
			var cancellationToken = CancellationToken.None;
			var assignedUserId = Guid.NewGuid();

			var project = new SignificantChangeProject(
				SignificantChangeStatus.PreDecision,
				new SignificantChangeProjectOptions(
					urn: 123456,
					tier: 2,
					trustName: "Trust A",
					trustUkprn: "10000001",
					typeOfSignificantChange: "Change of age range",
					schoolName: "School A"
				)
			)
			{
				Id = query.Id
			};

			project.AssignUser(assignedUserId, "assigned.user@test.local", "Assigned User");
			project.SetEqualitiesImpactAssessment(true, null, EqualitiesImpact.Likely, "Mitigation", null, null);
			project.SetLocalAuthorityObjections(true, "Local authority objections details", "https://example.org/evidence");
			project.SetOtherStakeholderEngagement(
				false,
				"Trust has not consulted stakeholders yet",
				true,
				"Stakeholders objected",
				YesNoNotApplicableAnswer.No,
				"Admissions stakeholders not notified",
				"https://example.com/stakeholder-evidence");
			project.SetConsultationDuration(ConsultationDurationAnswer.No, "Consultation was too short");
			project.SetEqualitiesImpactAssessment(true, null, EqualitiesImpact.SomeImpact, null, "Mitigation", "sharepoint.edu.gov.uk/evidence");
			project.SetReligiousBodyConsultation(
				YesNoNotApplicableAnswer.No,
				"Trust has not consulted religious bodies",
				YesNoNotApplicableAnswer.Yes,
				"A religious body objected",
				YesNoNotApplicableAnswer.Yes,
				null,
				"https://example.com/religious-evidence");
			project.SetProjectDates(proposedDecisionDate, proposedChangeDate);
			project.SetLandTransaction(landTransactionApplication, landTransactionApplicationAdditionalInfo, landTransactionConsent, landtransactionConsentAdditionalInfo, landTransactionSupportingEvidence);
			project.SetPlanningPermission(PlanningPermissionAnswer.No, "Awaiting final approval", "Planning permission evidence uploaded");
			project.SetAdmissionsVariationRecommendation(AdmissionsVariationRecommendationAnswer.Approve);
			project.SetRecommendation(Recommendation.Approve, "Recommendation details");
			project.SetOfstedInspection(proposedDecisionDate, false, "Ofsted standards not met", "Ofsted evidence");
			project.SetFhaRisksOrIssuesRaised(true, "Risks need consideration", "FHA evidence");
			project.SetLocalAuthorityObjections(true, "bad things n stuff", "i-did-do-it.com");
			project.SetSpecialSchoolSatelliteConsiderations(YesNoNotApplicableAnswer.No, "Additional info", "Evidence");
			project.SetTrustApplication(new SignificantChangeTrustApplication
			{
				ApplicationId = "APP-123",
				ApplicationReference = "APP-REF-123",
				FundingDetails = "Funding details",
				ConsultationEvidenceFileIds = ["FILE-1", "FILE-2"]
			});
			project.MarkApplicationImportSucceeded();

			_repositoryMock
				.Setup(x => x.GetSignificantChangeProjectById(query.Id, cancellationToken))
				.ReturnsAsync(project);

			var expectedDecisionDate = DateTime.UtcNow.AddDays(-5);
			_senderMock
				.Setup(x => x.Send(It.IsAny<GetSignificantChangeDecisionQuery>(), cancellationToken))
				.ReturnsAsync(new SignificantChangeDecisionServiceModel
				{
					Decision = Decision.Approved,
					DecisionDate = expectedDecisionDate
				});
			var result = await _handler.Handle(query, cancellationToken);

			result.Should().NotBeNull();
			result!.Id.Should().Be(10);
			result.Urn.Should().Be(123456);
			result.SchoolName.Should().Be("School A");
			result.Tier.Should().Be(2);
			result.TrustName.Should().Be("Trust A");
			result.TrustUkprn.Should().Be("10000001");
			result.AssignedUser.Should().BeEquivalentTo(new User(assignedUserId, "Assigned User", "assigned.user@test.local"));
			result.TypeOfSignificantChange.Should().Be("Change of age range");
			result.Status.Should().Be(nameof(SignificantChangeStatus.PreDecision));
			result.Decision.Should().Be(Decision.Approved);
			result.DecisionDate.Should().Be(expectedDecisionDate);
			result.ApplicationImportStatus.Should().Be(SignificantChangeApplicationImportStatus.Succeeded);
			result.ApplicationInformation.ApplicationImportStatus.Should().Be(SignificantChangeApplicationImportStatus.Succeeded);
			result.ApplicationInformation.ApplicationId.Should().Be("APP-123");
			result.ApplicationInformation.ApplicationReference.Should().Be("APP-REF-123");
			result.ApplicationInformation.FundingDetails.Should().Be("Funding details");
			result.ApplicationInformation.ConsultationEvidenceFileIds.Should().Equal("FILE-1", "FILE-2");
			result.Funding.ApplicationData.Should().NotBeNull();
			result.Funding.ApplicationData!.ImportStatus.Should().Be(SignificantChangeApplicationImportGroupStatus.Succeeded);
			result.Funding.ApplicationData.FundingDetails.Should().Be("Funding details");

			result.ConsultationDuration.ConsultationLastedMinimumThreeWeeks.Should().Be((int)ConsultationDurationAnswer.No);
			result.ConsultationDuration.ConsultationDurationNotMetReason.Should().Be("Consultation was too short");
			result.ConsultationDuration.Status.Should().Be(nameof(SignificantChangeTaskStatus.Completed));

			result.EqualitiesImpactAssessment.EqualitiesImpactAssessmentCompleted.Should().BeTrue();
			result.EqualitiesImpactAssessment.EqualitiesImpactAssessmentNoReason.Should().BeNull();
			result.EqualitiesImpactAssessment.EqualitiesImpactIdentified.Should().Be(nameof(EqualitiesImpact.SomeImpact));
			result.EqualitiesImpactAssessment.EqualitiesSomeImpactDetails.Should().Be("Mitigation");
			result.EqualitiesImpactAssessment.EqualitiesImpactSupportingEvidence.Should().Be("sharepoint.edu.gov.uk/evidence");
			result.EqualitiesImpactAssessment.Status.Should().Be(nameof(SignificantChangeTaskStatus.Completed));
			
			result.ReligiousBodyConsultation.TrustConsultedReligiousBody.Should().Be((int)YesNoNotApplicableAnswer.No);
			result.ReligiousBodyConsultation.TrustConsultedReligiousBodyNotConsultedReason.Should().Be("Trust has not consulted religious bodies");
			result.ReligiousBodyConsultation.ReligiousBodyRaisedObjection.Should().Be((int)YesNoNotApplicableAnswer.Yes);
			result.ReligiousBodyConsultation.ReligiousBodyRaisedObjectionReason.Should().Be("A religious body objected");
			result.ReligiousBodyConsultation.ReligiousBodyConsentGranted.Should().Be((int)YesNoNotApplicableAnswer.Yes);
			result.ReligiousBodyConsultation.SupportingEvidence.Should().Be("https://example.com/religious-evidence");
			result.ReligiousBodyConsultation.Status.Should().Be(nameof(SignificantChangeTaskStatus.Completed));

			result.LocalAuthorityObjections.LocalAuthorityRaisedObjections.Should().BeTrue();
			result.LocalAuthorityObjections.LocalAuthorityObjectionsFurtherInformation.Should().Be("bad things n stuff");
			result.LocalAuthorityObjections.SupportingEvidenceLink.Should().Be("i-did-do-it.com");
			result.LocalAuthorityObjections.Status.Should().Be(nameof(SignificantChangeTaskStatus.Completed));
			result.OtherStakeholderEngagement.TrustConsultedStakeholders.Should().BeFalse();
			result.OtherStakeholderEngagement.TrustConsultedStakeholdersNotConsultedReason.Should().Be("Trust has not consulted stakeholders yet");
			result.OtherStakeholderEngagement.WereThereAnyObjectionsRaised.Should().BeTrue();
			result.OtherStakeholderEngagement.StakeholderObjectionsDetails.Should().Be("Stakeholders objected");
			result.OtherStakeholderEngagement.RelevantStakeholdersNotifiedOfAdmissionsChanges.Should().Be((int)YesNoNotApplicableAnswer.No);
			result.OtherStakeholderEngagement.RelevantStakeholdersNotifiedOfAdmissionsChangesReason.Should().Be("Admissions stakeholders not notified");
			result.OtherStakeholderEngagement.SupportingEvidence.Should().Be("https://example.com/stakeholder-evidence");
			result.OtherStakeholderEngagement.Status.Should().Be(nameof(SignificantChangeTaskStatus.Completed));

			result.ProjectDates.ProposedDecisionDate.Should().Be(proposedDecisionDate);
			result.ProjectDates.ProposedChangeDate.Should().Be(proposedChangeDate);
			result.ProjectDates.Status.Should().Be(nameof(SignificantChangeTaskStatus.Completed));

			result.LandTransaction.LandTransactionApplication.Should().Be(landTransactionApplication);
			result.LandTransaction.LandTransactionApplicationAdditionalInfo.Should().Be(landTransactionApplicationAdditionalInfo);
			result.LandTransaction.LandTransactionConsent.Should().Be(landTransactionConsent);
			result.LandTransaction.LandTransactionConsentAdditionalInfo.Should().Be(landtransactionConsentAdditionalInfo);
			result.LandTransaction.LandTransactionSupportingEvidence.Should().Be(landTransactionSupportingEvidence);
			
			result.PlanningPermission.PlanningPermissionAnswer.Should().Be(PlanningPermissionAnswer.No);
			result.PlanningPermission.AdditionalInformation.Should().Be("Awaiting final approval");
			result.PlanningPermission.SupportingEvidence.Should().Be("Planning permission evidence uploaded");
			result.PlanningPermission.Status.Should().Be(nameof(SignificantChangeTaskStatus.Completed));

			result.OfstedInspection.InspectionDate.Should().Be(proposedDecisionDate);
			result.OfstedInspection.MeetsOfstedStandards.Should().BeFalse();
			result.OfstedInspection.AdditionalInformation.Should().Be("Ofsted standards not met");
			result.OfstedInspection.SupportingEvidence.Should().Be("Ofsted evidence");
			result.OfstedInspection.Status.Should().Be(nameof(SignificantChangeTaskStatus.Completed));
			result.Recommendation.Recommendation.Should().Be(Recommendation.Approve);
			result.Recommendation.RecommendationMoreInformation.Should().Be("Recommendation details");
			result.Recommendation.Status.Should().Be(nameof(SignificantChangeTaskStatus.Completed));
			result.FhaRisksOrIssuesRaised.FhaRisksOrIssuesRaised.Should().BeTrue();
			result.FhaRisksOrIssuesRaised.AdditionalInformation.Should().Be("Risks need consideration");
			result.FhaRisksOrIssuesRaised.SupportingEvidence.Should().Be("FHA evidence");
			result.FhaRisksOrIssuesRaised.Status.Should().Be(nameof(SignificantChangeTaskStatus.Completed));
			result.AdmissionsVariationRecommendation.AdmissionsVariationRecommendationAnswer.Should().Be(AdmissionsVariationRecommendationAnswer.Approve);

			result.SpecialSchoolSatelliteConsiderations.Answer.Should().Be(YesNoNotApplicableAnswer.No);
			result.SpecialSchoolSatelliteConsiderations.AdditionalInformation.Should().Be("Additional info");
			result.SpecialSchoolSatelliteConsiderations.SupportingEvidence.Should().Be("Evidence");
		}

		[Fact]
		public async Task Handle_UnansweredTasks_ReturnsNullAnswersAndNotStartedStatuses()
		{
			var query = new GetSignificantChangeProjectByIdQuery(10);
			var project = new SignificantChangeProject(
				SignificantChangeStatus.PreDecision,
				new SignificantChangeProjectOptions(123456, 1, "Trust A", "10000001", "Change of age range", "School A"))
			{
				Id = query.Id
			};

			_repositoryMock.Setup(repository => repository.GetSignificantChangeProjectById(query.Id, CancellationToken.None))
				.ReturnsAsync(project);
			_senderMock.Setup(sender => sender.Send(It.IsAny<GetSignificantChangeDecisionQuery>(), CancellationToken.None))
				.ReturnsAsync(new SignificantChangeDecisionServiceModel());

			var response = await _handler.Handle(query, CancellationToken.None);

			response!.ConsultationDuration.ConsultationLastedMinimumThreeWeeks.Should().BeNull();
			response.ConsultationDuration.Status.Should().Be(nameof(SignificantChangeTaskStatus.NotStarted));
			response.ReligiousBodyConsultation.TrustConsultedReligiousBody.Should().BeNull();
			response.ReligiousBodyConsultation.ReligiousBodyRaisedObjection.Should().BeNull();
			response.ReligiousBodyConsultation.ReligiousBodyConsentGranted.Should().BeNull();
			response.ReligiousBodyConsultation.Status.Should().Be(nameof(SignificantChangeTaskStatus.NotStarted));
			response.OtherStakeholderEngagement.TrustConsultedStakeholders.Should().BeNull();
			response.OtherStakeholderEngagement.WereThereAnyObjectionsRaised.Should().BeNull();
			response.OtherStakeholderEngagement.RelevantStakeholdersNotifiedOfAdmissionsChanges.Should().BeNull();
			response.OtherStakeholderEngagement.Status.Should().Be(nameof(SignificantChangeTaskStatus.NotStarted));
			response.Recommendation.Recommendation.Should().BeNull();
			response.Recommendation.RecommendationMoreInformation.Should().BeNull();
			response.Recommendation.Status.Should().Be(nameof(SignificantChangeTaskStatus.NotStarted));
			response.Funding.ApplicationData.Should().NotBeNull();
			response.Funding.ApplicationData!.ImportStatus.Should().Be(SignificantChangeApplicationImportGroupStatus.NotAttempted);
		}

		[Fact]
		public async Task Handle_Uses_group_outcomes_from_latest_import_log_for_task_application_data_status()
		{
			var query = new GetSignificantChangeProjectByIdQuery(11);
			var project = new SignificantChangeProject(
				SignificantChangeStatus.PreDecision,
				new SignificantChangeProjectOptions(123456, 1, "Trust A", "10000001", "Change of age range", "School A"))
			{
				Id = query.Id
			};

			project.SetTrustApplication(new SignificantChangeTrustApplication
			{
				ApplicationId = "APP-456",
				ApplicationReference = "APP-REF-456",
				FundingRequired = true,
				FundingSecured = false,
				FundingDetails = "Funding details from application"
			});
			project.SetApplicationImportStatus(SignificantChangeApplicationImportStatus.PartiallySucceeded);

			_repositoryMock.Setup(repository => repository.GetSignificantChangeProjectById(query.Id, CancellationToken.None))
				.ReturnsAsync(project);
			_senderMock.Setup(sender => sender.Send(It.IsAny<GetSignificantChangeDecisionQuery>(), CancellationToken.None))
				.ReturnsAsync(new SignificantChangeDecisionServiceModel());

			var importLog = SignificantChangeApplicationImportLog.CreateReceived(
				applicationId: "APP-456",
				applicationReference: "APP-REF-456",
				serviceBusMessageId: null,
				messageSchemaVersion: "2.0",
				attemptNumber: 1,
				receivedAt: DateTime.UtcNow);
			importLog.MarkSucceeded(
				projectId: query.Id,
				completedAt: DateTime.UtcNow,
				recoveryPayloadJson:
				"""
				{
				  "groupOutcomes": [
				    { "groupId": "funding", "status": "Failed" },
				    { "groupId": "consultation", "status": "Succeeded" }
				  ]
				}
				""");

			_importLogRepositoryMock
				.Setup(repository => repository.GetLatestCompletedForProjectId(query.Id, CancellationToken.None))
				.ReturnsAsync(importLog);

			var response = await _handler.Handle(query, CancellationToken.None);

			response.Should().NotBeNull();
			response!.Funding.ApplicationData.Should().NotBeNull();
			response.Funding.ApplicationData!.ImportStatus.Should().Be(SignificantChangeApplicationImportGroupStatus.Failed);
			response.ConsultationDuration.ApplicationData.Should().NotBeNull();
			response.ConsultationDuration.ApplicationData!.ImportStatus.Should().Be(SignificantChangeApplicationImportGroupStatus.Succeeded);
		}
		
		[Fact]
		public async Task Handle_ProjectDoesNotExist_ReturnsNull()
		{
			var query = new GetSignificantChangeProjectByIdQuery(999);
			using var cts = new CancellationTokenSource();
			var cancellationToken = cts.Token;

			_repositoryMock
				.Setup(x => x.GetSignificantChangeProjectById(query.Id, cancellationToken))
				.ReturnsAsync((SignificantChangeProject?)null);

			var result = await _handler.Handle(query, cancellationToken);

			result.Should().BeNull();
		}
	}
}
