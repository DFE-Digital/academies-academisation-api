using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Dfe.Academies.Academisation.Core;
using Dfe.Academies.Academisation.IService.ServiceModels.Legacy.ProjectAggregate;
using Dfe.Academies.Academisation.IService.ServiceModels.SignificantChange;
using Dfe.Academies.Academisation.Service.Commands.SignificantChange;
using Dfe.Academies.Academisation.Service.Queries.SignificantChange;
using Dfe.Academies.Academisation.WebApi.Controllers;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using System;
using Dfe.Academies.Academisation.Domain.SignificantChange;
using Dfe.Academies.Academisation.Domain.Core.SignificantChange;

namespace Dfe.Academies.Academisation.WebApi.UnitTest.Controller
{
    public class SignificantChangeControllerTests
    {
        private readonly Mock<IMediator> _mockMediator;
        private readonly Mock<ILogger<SignificantChangeController>> _loggerMock;
        private readonly SignificantChangeController _controller;

        public SignificantChangeControllerTests()
        {
            _mockMediator = new Mock<IMediator>();
            _loggerMock = new Mock<ILogger<SignificantChangeController>>();
            _controller = new SignificantChangeController(_mockMediator.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task CreateSignificantProject_ReturnsCreated_WhenCreateIsSuccessful()
        {
            var command = CreateValidCommand();
            var payload = new SignificantChangeProjectResponse
            {
                Urn = command.Urn,
                SchoolName = "Test School",
                Tier = command.Tier,
                TrustName = "Test Trust",
                TrustUkprn = command.TrustUkprn,
                TypeOfSignificantChange = command.Route,
                ApplicationId = command.ApplicationId ?? string.Empty,
                ApplicationReference = command.ApplicationReference ?? string.Empty,
                Status = "InProgress"
            };

            _mockMediator
                .Setup(m => m.Send(It.IsAny<CreateSignificantProjectCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new CreateSuccessResult<SignificantChangeProjectResponse>(payload));

            var result = await _controller.CreateSignificantProject(command, CancellationToken.None);

            result.Result.Should().BeOfType<CreatedResult>()
                .Which.Value.Should().BeEquivalentTo(payload);
        }

        [Fact]
        public async Task CreateSignificantProject_ReturnsBadRequest_WhenMediatorReturnsNull()
        {
            var command = CreateValidCommand();

            _mockMediator
                .Setup(m => m.Send(It.IsAny<CreateSignificantProjectCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((CreateResult)null!);

            var result = await _controller.CreateSignificantProject(command, CancellationToken.None);

            result.Result.Should().BeOfType<BadRequestResult>();
        }

        [Fact]
        public async Task CreateSignificantProject_ReturnsNotFound_WhenValidationErrorReturned()
        {
            var command = CreateValidCommand();

            _mockMediator
                .Setup(m => m.Send(It.IsAny<CreateSignificantProjectCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new CreateValidationErrorResult(
                    [new ValidationError("TrustUkprn", $"Trust with UKPRN {command.TrustUkprn} not found")]));

            var result = await _controller.CreateSignificantProject(command, CancellationToken.None);

            result.Result.Should().BeOfType<NotFoundResult>();
        }

        [Fact]
        public async Task GetSignificantProjects_ReturnsResults_WhenFound()
        {
            var query = CreateValidQuery();
            var assignedUserId = Guid.NewGuid();
            var results = new List<SignificantChangeProjectSearchResponse>
            {
                new SignificantChangeProjectSearchResponse
                {
                    Urn = 123456,
                    SchoolName = "Test School",
                    Tier = 2,
                    TrustName = "Test Trust",
                    TrustUkprn = "12345678",
                    AssignedUser = new User(assignedUserId, "Assigned User", "assigned.user@test.local"),
                    TypeOfSignificantChange = "Change of age range",
                    ApplicationId = string.Empty,
                    ApplicationReference = string.Empty,
                    Status = "InProgress"
                }
            };

            var expectedResponse = new PagedDataResponse<SignificantChangeProjectSearchResponse>(
                results,
                new PagingResponse { Page = query.Page, RecordCount = 1, NextPageUrl = null });

            _mockMediator
                .Setup(m => m.Send(It.IsAny<GetSignificantProjectsQuery>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedResponse);

            var result = await _controller.GetSignificantChangeProjects(query, CancellationToken.None);

            result.Result.Should().BeOfType<OkObjectResult>()
                .Which.Value.Should().BeEquivalentTo(expectedResponse);
        }

        [Fact]
        public async Task GetSignificantProjects_ReturnsEmptyArray_WhenNoResultsFound()
        {
            var query = CreateValidQuery();
            var expectedResponse = new PagedDataResponse<SignificantChangeProjectSearchResponse>(
                [],
                new PagingResponse { Page = query.Page, RecordCount = 0, NextPageUrl = null });

            _mockMediator
                .Setup(m => m.Send(It.IsAny<GetSignificantProjectsQuery>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedResponse);

            var result = await _controller.GetSignificantChangeProjects(query, CancellationToken.None);

            result.Result.Should().BeOfType<OkObjectResult>()
                .Which.Value.Should().BeEquivalentTo(expectedResponse);
        }

        [Fact]
        public async Task GetSignificantProjects_PassesRegionFilter_ToMediator()
        {
            var query = new GetSignificantProjectsQuery(
                Page: 1,
                Count: 10,
                Region: ["North West"]);

            var expectedResponse = new PagedDataResponse<SignificantChangeProjectSearchResponse>(
                [],
                new PagingResponse { Page = query.Page, RecordCount = 0, NextPageUrl = null });

            _mockMediator
                .Setup(m => m.Send(It.IsAny<GetSignificantProjectsQuery>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedResponse);

            await _controller.GetSignificantChangeProjects(query, CancellationToken.None);

            _mockMediator.Verify(m => m.Send(
                It.Is<GetSignificantProjectsQuery>(q =>
                    q.Region != null &&
                    q.Region.SequenceEqual(new List<string> { "North West" })),
                It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task GetSignificantChangeProject_ReturnsProject_WhenFound()
        {
            var assignedUserId = Guid.NewGuid();
            var expectedResponse = new SignificantChangeProjectGetByIdResponse
            {
                Id = 100,
                Urn = 123456,
                SchoolName = "Test School",
                Tier = 2,
                TrustName = "Test Trust",
                TrustUkprn = "12345678",
                AssignedUser = new User(assignedUserId, "Assigned User", "assigned.user@test.local"),
                TypeOfSignificantChange = "Change of age range",
                ApplicationId = string.Empty,
                ApplicationReference = string.Empty,
                Status = "InProgress"
            };

            _mockMediator
				.Setup(m => m.Send(It.IsAny<GetSignificantChangeProjectByIdQuery>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedResponse);

            var result = await _controller.GetSignificantChangeProject(100, CancellationToken.None);

            result.Result.Should().BeOfType<OkObjectResult>()
                .Which.Value.Should().BeEquivalentTo(expectedResponse);
        }

        [Fact]
        public async Task GetSignificantChangeProject_ReturnsNotFound_WhenProjectDoesNotExist()
        {
            _mockMediator
				.Setup(m => m.Send(It.IsAny<GetSignificantChangeProjectByIdQuery>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((SignificantChangeProjectGetByIdResponse?)null);

            var result = await _controller.GetSignificantChangeProject(999, CancellationToken.None);

            result.Result.Should().BeOfType<NotFoundResult>();
        }

        [Fact]
        public async Task GetFilterParameters_ReturnsOk_WithFilterParameters()
        {
            var expectedResponse = new SignificantChangeFilterParameters
            {
                Statuses = [new FilterValueDisplay("PreDecision", "Pre decision")],
                Tiers =
                [
                    new FilterValueDisplay("1", "1"),
                    new FilterValueDisplay("2", "2"),
                    new FilterValueDisplay("3", "3")
                ],
                AssignedUsers = [new FilterValueDisplay("Assigned User", "Assigned User")],
                Routes = [new FilterValueDisplay("Change of age range", "Change of age range")],
                LocalAuthorities = [new FilterValueDisplay("Leeds", "Leeds")]
            };

            _mockMediator
                .Setup(m => m.Send(It.IsAny<GetSignificantChangeFilterParametersQuery>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedResponse);

            var result = await _controller.GetFilterParameters(CancellationToken.None);

            result.Result.Should().BeOfType<OkObjectResult>()
                .Which.Value.Should().BeEquivalentTo(expectedResponse);
        }

        [Fact]
        public async Task SetAssignedUser_ReturnsOk_AndUsesRouteId_WhenCommandIsSuccessful()
        {
            var routeId = 100;
            var request = new SetSignificantChangeAssignedUserPublicCommand(
                userId: Guid.NewGuid(),
                fullName: "Assigned User",
                emailAddress: "assigned.user@test.local");

            _mockMediator
                .Setup(m => m.Send(It.IsAny<SetSignificantChangeAssignedUserCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new CommandSuccessResult());

            var result = await _controller.SetSignificantChangeAssignedUser(routeId, request);

            result.Should().BeOfType<OkResult>();
            _mockMediator.Verify(m => m.Send(
                It.Is<SetSignificantChangeAssignedUserCommand>(c =>
                    c.Id == routeId
                    && c.UserId == request.UserId
                    && c.FullName == request.FullName
                    && c.EmailAddress == request.EmailAddress),
                It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task SetAssignedUser_ReturnsNotFound_WhenProjectDoesNotExist()
        {
            var request = new SetSignificantChangeAssignedUserPublicCommand(
                userId: Guid.NewGuid(),
                fullName: "Assigned User",
                emailAddress: "assigned.user@test.local");

            _mockMediator
                .Setup(m => m.Send(It.IsAny<SetSignificantChangeAssignedUserCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new NotFoundCommandResult());

            var result = await _controller.SetSignificantChangeAssignedUser(100, request);

            result.Should().BeOfType<NotFoundResult>();
        }

        [Fact]
        public async Task SetAssignedUser_ReturnsBadRequest_WhenValidationFails()
        {
            var request = new SetSignificantChangeAssignedUserPublicCommand(
                userId: Guid.NewGuid(),
                fullName: string.Empty,
                emailAddress: "not-an-email");

            var validationErrors = new[]
            {
                new ValidationError("FullName", "Full name is required")
            };

            _mockMediator
                .Setup(m => m.Send(It.IsAny<SetSignificantChangeAssignedUserCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new CommandValidationErrorResult(validationErrors));

            var result = await _controller.SetSignificantChangeAssignedUser(100, request);

            result.Should().BeOfType<BadRequestObjectResult>()
                .Which.Value.Should().BeEquivalentTo(validationErrors);
        }

        [Fact]
        public async Task SetEqualitiesImpactAssessment_ReturnsOk_AndUsesRouteId_WhenCommandIsSuccessful()
        {
            var routeId = 100;
            var request = new SetSignificantChangeEqualitiesImpactAssessmentPublicCommand(
                EqualitiesImpactAssessmentCompleted: true,
				EqualitiesImpactAssessmentNoReason: null,
                EqualitiesImpactIdentified: EqualitiesImpact.Likely,
                EqualitiesLikelyDetails: "Mitigation plan in place",
                EqualitiesSomeImpactDetails: null,
                EqualitiesImpactSupportingEvidenceSharepointLink: "sharepoint.edu.gov.uk/evidence");

            _mockMediator
                .Setup(m => m.Send(It.IsAny<SetSignificantChangeEqualitiesImpactAssessmentCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new CommandSuccessResult());

            var result = await _controller.SetSignificantChangeEqualitiesImpactAssessment(routeId, request);

            result.Should().BeOfType<OkResult>();
            _mockMediator.Verify(m => m.Send(
                It.Is<SetSignificantChangeEqualitiesImpactAssessmentCommand>(c =>
                    c.Id == routeId
                    && c.EqualitiesImpactAssessmentCompleted == request.EqualitiesImpactAssessmentCompleted
                    && c.EqualitiesImpactIdentified == request.EqualitiesImpactIdentified
                    && c.EqualitiesLikelyDetails == request.EqualitiesLikelyDetails),
                It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task SetEqualitiesImpactAssessment_ReturnsOk_WhenRequestValuesAreNull()
        {
            var request = new SetSignificantChangeEqualitiesImpactAssessmentPublicCommand(
                EqualitiesImpactAssessmentCompleted: null,
                EqualitiesImpactAssessmentNoReason: null,
				EqualitiesImpactIdentified: null,
                EqualitiesLikelyDetails: null,
                EqualitiesSomeImpactDetails: null,
                EqualitiesImpactSupportingEvidenceSharepointLink: null);

            _mockMediator
                .Setup(m => m.Send(It.IsAny<SetSignificantChangeEqualitiesImpactAssessmentCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new CommandSuccessResult());

            var result = await _controller.SetSignificantChangeEqualitiesImpactAssessment(100, request);

            result.Should().BeOfType<OkResult>();
            _mockMediator.Verify(m => m.Send(
                It.Is<SetSignificantChangeEqualitiesImpactAssessmentCommand>(c =>
                    c.Id == 100
                    && c.EqualitiesImpactAssessmentCompleted == null
					&& c.EqualitiesImpactAssessmentNoReason == null
                    && c.EqualitiesImpactIdentified == null
                    && c.EqualitiesLikelyDetails == null
                    && c.EqualitiesImpactSupportingEvidenceSharepointLink == null),
                It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task SetEqualitiesImpactAssessment_ReturnsNotFound_WhenProjectDoesNotExist()
        {
            var request = new SetSignificantChangeEqualitiesImpactAssessmentPublicCommand(
                EqualitiesImpactAssessmentCompleted: true,
                EqualitiesImpactAssessmentNoReason: null,
				EqualitiesImpactIdentified: EqualitiesImpact.Unlikely,
                EqualitiesLikelyDetails: null,
                EqualitiesSomeImpactDetails: null,
                EqualitiesImpactSupportingEvidenceSharepointLink: null);

            _mockMediator
                .Setup(m => m.Send(It.IsAny<SetSignificantChangeEqualitiesImpactAssessmentCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new NotFoundCommandResult());

            var result = await _controller.SetSignificantChangeEqualitiesImpactAssessment(100, request);

            result.Should().BeOfType<NotFoundResult>();
        }

        [Fact]
        public async Task SetEqualitiesImpactAssessment_ReturnsBadRequest_WhenValidationFails()
        {
            var request = new SetSignificantChangeEqualitiesImpactAssessmentPublicCommand(
                EqualitiesImpactAssessmentCompleted: null,
                EqualitiesImpactAssessmentNoReason: null,
				EqualitiesImpactIdentified: null,
                EqualitiesLikelyDetails: null,
                EqualitiesSomeImpactDetails: null,
                EqualitiesImpactSupportingEvidenceSharepointLink: null);

            var validationErrors = new[]
            {
                new ValidationError("EqualitiesImpactAssessmentCompleted", "Equalities impact assessment completed is required")
            };

            _mockMediator
                .Setup(m => m.Send(It.IsAny<SetSignificantChangeEqualitiesImpactAssessmentCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new CommandValidationErrorResult(validationErrors));

            var result = await _controller.SetSignificantChangeEqualitiesImpactAssessment(100, request);

            result.Should().BeOfType<BadRequestObjectResult>()
                .Which.Value.Should().BeEquivalentTo(validationErrors);
        }

        [Fact]
        public async Task SetReligiousBodyConsultation_ReturnsOk_AndUsesRouteId_WhenCommandIsSuccessful()
        {
            var routeId = 100;
            var request = new SetSignificantChangeReligiousBodyConsultationPublicCommand(
                trustConsultedReligiousBody: YesNoNotApplicableAnswer.No,
                trustConsultedReligiousBodyNotConsultedReason: "No consultation",
                religiousBodyRaisedObjection: YesNoNotApplicableAnswer.Yes,
                religiousBodyRaisedObjectionReason: null,
                religiousBodyConsentGranted: YesNoNotApplicableAnswer.NotApplicable,
                religiousBodyConsentNotGrantedReason: null,
                supportingEvidenceSharepointLink: "https://example.com/evidence");

            _mockMediator
                .Setup(m => m.Send(It.IsAny<SetSignificantChangeReligiousBodyConsultationCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new CommandSuccessResult());

            var result = await _controller.SetSignificantChangeReligiousBodyConsultation(routeId, request);

            result.Should().BeOfType<OkResult>();
            _mockMediator.Verify(m => m.Send(
                It.Is<SetSignificantChangeReligiousBodyConsultationCommand>(c =>
                    c.Id == routeId
                    && c.TrustConsultedReligiousBody == request.TrustConsultedReligiousBody
                    && c.TrustConsultedReligiousBodyNotConsultedReason == request.TrustConsultedReligiousBodyNotConsultedReason
                    && c.ReligiousBodyRaisedObjection == request.ReligiousBodyRaisedObjection
                    && c.ReligiousBodyRaisedObjectionReason == request.ReligiousBodyRaisedObjectionReason
                    && c.ReligiousBodyConsentGranted == request.ReligiousBodyConsentGranted
                    && c.ReligiousBodyConsentNotGrantedReason == request.ReligiousBodyConsentNotGrantedReason
                    && c.SupportingEvidenceSharepointLink == request.SupportingEvidenceSharepointLink),
                It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task SetReligiousBodyConsultation_ReturnsNotFound_WhenProjectDoesNotExist()
        {
            var request = new SetSignificantChangeReligiousBodyConsultationPublicCommand(
                trustConsultedReligiousBody: YesNoNotApplicableAnswer.Yes,
                trustConsultedReligiousBodyNotConsultedReason: null,
                religiousBodyRaisedObjection: YesNoNotApplicableAnswer.No,
                religiousBodyRaisedObjectionReason: "An objection",
                religiousBodyConsentGranted: YesNoNotApplicableAnswer.Yes,
                religiousBodyConsentNotGrantedReason: null,
                supportingEvidenceSharepointLink: null);

            _mockMediator
                .Setup(m => m.Send(It.IsAny<SetSignificantChangeReligiousBodyConsultationCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new NotFoundCommandResult());

            var result = await _controller.SetSignificantChangeReligiousBodyConsultation(100, request);

            result.Should().BeOfType<NotFoundResult>();
        }

        [Fact]
        public async Task SetReligiousBodyConsultation_ReturnsBadRequest_WhenValidationFails()
        {
            var request = new SetSignificantChangeReligiousBodyConsultationPublicCommand(
                trustConsultedReligiousBody: null,
                trustConsultedReligiousBodyNotConsultedReason: null,
                religiousBodyRaisedObjection: null,
                religiousBodyRaisedObjectionReason: null,
                religiousBodyConsentGranted: null,
                religiousBodyConsentNotGrantedReason: null,
                supportingEvidenceSharepointLink: null);

            var validationErrors = new[]
            {
                new ValidationError("TrustConsultedReligiousBody", "Trust consulted religious body is required")
            };

            _mockMediator
                .Setup(m => m.Send(It.IsAny<SetSignificantChangeReligiousBodyConsultationCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new CommandValidationErrorResult(validationErrors));

            var result = await _controller.SetSignificantChangeReligiousBodyConsultation(100, request);

            result.Should().BeOfType<BadRequestObjectResult>()
                .Which.Value.Should().BeEquivalentTo(validationErrors);
        }

        [Fact]
        public async Task SetLocalAuthorityObjections_ReturnsOk_AndUsesRouteId_WhenCommandIsSuccessful()
        {
            var routeId = 100;
            var request = new SetSignificantChangeLocalAuthorityObjectionsPublicCommand(
                localAuthorityRaisedObjections: true,
                localAuthorityObjectionsFurtherInformation: "Local authority has raised objections",
                localAuthoritySupportingEvidenceLinkSharepointLink: "https://example.org/evidence");

            _mockMediator
                .Setup(m => m.Send(It.IsAny<SetSignificantChangeLocalAuthorityObjectionsCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new CommandSuccessResult());

            var result = await _controller.SetSignificantChangeLocalAuthorityObjections(routeId, request);

            result.Should().BeOfType<OkResult>();
            _mockMediator.Verify(m => m.Send(
                It.Is<SetSignificantChangeLocalAuthorityObjectionsCommand>(c =>
                    c.Id == routeId
                    && c.LocalAuthorityRaisedObjections == request.LocalAuthorityRaisedObjections
                    && c.LocalAuthorityObjectionsFurtherInformation == request.LocalAuthorityObjectionsFurtherInformation
                    && c.LocalAuthoritySupportingEvidenceLinkSharepointLink == request.LocalAuthoritySupportingEvidenceLinkSharepointLink),
                It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task SetLocalAuthorityObjections_ReturnsNotFound_WhenProjectDoesNotExist()
        {
            var request = new SetSignificantChangeLocalAuthorityObjectionsPublicCommand(
                localAuthorityRaisedObjections: false,
                localAuthorityObjectionsFurtherInformation: null,
                localAuthoritySupportingEvidenceLinkSharepointLink: null);

            _mockMediator
                .Setup(m => m.Send(It.IsAny<SetSignificantChangeLocalAuthorityObjectionsCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new NotFoundCommandResult());

            var result = await _controller.SetSignificantChangeLocalAuthorityObjections(100, request);

            result.Should().BeOfType<NotFoundResult>();
        }

        [Fact]
        public async Task SetLocalAuthorityObjections_ReturnsBadRequest_WhenValidationFails()
        {
            var request = new SetSignificantChangeLocalAuthorityObjectionsPublicCommand(
                localAuthorityRaisedObjections: true,
                localAuthorityObjectionsFurtherInformation: null,
                localAuthoritySupportingEvidenceLinkSharepointLink: null);

            var validationErrors = new[]
            {
                new ValidationError("LocalAuthorityObjectionsFurtherInformation", "Further information is required")
            };

            _mockMediator
                .Setup(m => m.Send(It.IsAny<SetSignificantChangeLocalAuthorityObjectionsCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new CommandValidationErrorResult(validationErrors));

            var result = await _controller.SetSignificantChangeLocalAuthorityObjections(100, request);

            result.Should().BeOfType<BadRequestObjectResult>()
                .Which.Value.Should().BeEquivalentTo(validationErrors);
        }

	    [Fact]
		public async Task SetProjectDates_ReturnsOk_AndUsesRouteId_WhenCommandIsSuccessful()
		{
			var routeId = 100;
			var request = new SetSignificantChangeProjectDatesPublicCommand(
                ProposedDecisionDate: new DateTime(2026, 9, 1, 0, 0, 0, DateTimeKind.Utc),
                ProposedChangeDate: new DateTime(2027, 1, 1, 0, 0, 0, DateTimeKind.Utc));

			_mockMediator
				.Setup(m => m.Send(It.IsAny<SetSignificantChangeProjectDatesCommand>(), It.IsAny<CancellationToken>()))
				.ReturnsAsync(new CommandSuccessResult());

			var result = await _controller.SetSignificantChangeProjectDates(routeId, request);

			result.Should().BeOfType<OkResult>();
			_mockMediator.Verify(m => m.Send(
				It.Is<SetSignificantChangeProjectDatesCommand>(c =>
					c.Id == routeId
					&& c.ProposedDecisionDate == request.ProposedDecisionDate
					&& c.ProposedChangeDate == request.ProposedChangeDate),
				It.IsAny<CancellationToken>()), Times.Once);
		}

		[Fact]
		public async Task SetProjectDates_ReturnsNotFound_WhenProjectDoesNotExist()
		{
			var request = new SetSignificantChangeProjectDatesPublicCommand(
                ProposedDecisionDate: new DateTime(2026, 9, 1, 0, 0, 0, DateTimeKind.Utc),
                ProposedChangeDate: new DateTime(2027, 1, 1, 0, 0, 0, DateTimeKind.Utc));

			_mockMediator
				.Setup(m => m.Send(It.IsAny<SetSignificantChangeProjectDatesCommand>(), It.IsAny<CancellationToken>()))
				.ReturnsAsync(new NotFoundCommandResult());

			var result = await _controller.SetSignificantChangeProjectDates(100, request);

			result.Should().BeOfType<NotFoundResult>();
		}
      
        [Fact]
        public async Task SetAdmissionVariation_ReturnsOk_AndUsesRouteId_WhenCommandIsSuccessful()
        {
            int routeId = 1001;
            var request = new SetSignificantChangeAdmissionVariationPublicCommand(
                AdmissionsVariationRequired: false,
                AdmissionsVariationSupportingEvidenceSharepointLink: "No admission variation required",
                AdmissionsVariationLocalAuthoritySupportive: null,
                AdmissionsVariationLocalAuthoritySupportiveAdditionalInformation: null,
                AdmissionsVariationPupilPlacePlanningSupportive: null,
                AdmissionsVariationPupilPlacePlanningSupportiveAdditionalInformation: null,
                AdmissionsVariationAdmissionsTeamSupportive: null,
                AdmissionsVariationAdmissionsTeamSupportiveAdditionalInformation: null
                );

            _mockMediator
                .Setup(m => m.Send(It.IsAny<SetSignificantChangeAdmissionVariationCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new CommandSuccessResult());

            var result = await _controller.SetSignificantChangeAdmissionsVariation(routeId, request);

            result.Should().BeOfType<OkResult>();
            _mockMediator.Verify(m => m.Send(
                It.Is<SetSignificantChangeAdmissionVariationCommand>(c =>
                    c.Id == routeId
                    && c.AdmissionsVariationRequired == request.AdmissionsVariationRequired
                    && c.AdmissionsVariationSupportingEvidenceSharepointLink == request.AdmissionsVariationSupportingEvidenceSharepointLink
                    && c.AdmissionsVariationLocalAuthoritySupportive == request.AdmissionsVariationLocalAuthoritySupportive
                    && c.AdmissionsVariationLocalAuthoritySupportiveAdditionalInformation == request.AdmissionsVariationLocalAuthoritySupportiveAdditionalInformation
                    && c.AdmissionsVariationPupilPlacePlanningSupportive == request.AdmissionsVariationPupilPlacePlanningSupportive
                    && c.AdmissionsVariationPupilPlacePlanningSupportiveAdditionalInformation == request.AdmissionsVariationPupilPlacePlanningSupportiveAdditionalInformation
                    && c.AdmissionsVariationAdmissionsTeamSupportive == request.AdmissionsVariationAdmissionsTeamSupportive
                    && c.AdmissionsVariationAdmissionsTeamSupportiveAdditionalInformation == request.AdmissionsVariationAdmissionsTeamSupportiveAdditionalInformation),
                It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task SetAdmissionVariation_ReturnsNotFound_WhenProjectDoesNotExist()
        {
            var request = new SetSignificantChangeAdmissionVariationPublicCommand(
                AdmissionsVariationRequired: true,
                AdmissionsVariationSupportingEvidenceSharepointLink: null,
                AdmissionsVariationLocalAuthoritySupportive: null,
                AdmissionsVariationLocalAuthoritySupportiveAdditionalInformation: null,
                AdmissionsVariationPupilPlacePlanningSupportive: null,
                AdmissionsVariationPupilPlacePlanningSupportiveAdditionalInformation: null,
                AdmissionsVariationAdmissionsTeamSupportive: null,
                AdmissionsVariationAdmissionsTeamSupportiveAdditionalInformation: null);

            _mockMediator
                .Setup(m => m.Send(It.IsAny<SetSignificantChangeAdmissionVariationCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new NotFoundCommandResult());

            var result = await _controller.SetSignificantChangeAdmissionsVariation(100, request);

            result.Should().BeOfType<NotFoundResult>();
        }

        [Fact]
        public async Task SetAdmissionVariation_ReturnsBadRequest_WhenValidationFails()
        {
            var request = new SetSignificantChangeAdmissionVariationPublicCommand(
                AdmissionsVariationRequired: null,
                AdmissionsVariationSupportingEvidenceSharepointLink: null,
                AdmissionsVariationLocalAuthoritySupportive: null,
                AdmissionsVariationLocalAuthoritySupportiveAdditionalInformation: null,
                AdmissionsVariationPupilPlacePlanningSupportive: null,
                AdmissionsVariationPupilPlacePlanningSupportiveAdditionalInformation: null,
                AdmissionsVariationAdmissionsTeamSupportive: null,
                AdmissionsVariationAdmissionsTeamSupportiveAdditionalInformation: null);

            var validationErrors = new[]
            {
                new ValidationError("AdmissionsVariationRequired", "Admissions variation required is required")
            };

            _mockMediator
                .Setup(m => m.Send(It.IsAny<SetSignificantChangeAdmissionVariationCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new CommandValidationErrorResult(validationErrors));

            var result = await _controller.SetSignificantChangeAdmissionsVariation(100, request);

            result.Should().BeOfType<BadRequestObjectResult>()
                .Which.Value.Should().BeEquivalentTo(validationErrors);
        }
      
        [Fact]
		public async Task SetConsultationDuration_ReturnsOk_AndUsesRouteId_WhenCommandIsSuccessful()
		{
			var routeId = 100;
			var request = new SetSignificantChangeConsultationDurationPublicCommand(
				consultationLastedMinimumThreeWeeks: ConsultationDurationAnswer.No,
				consultationDurationNotMetReason: "Consultation ran for two weeks only");

			_mockMediator
				.Setup(m => m.Send(It.IsAny<SetSignificantChangeConsultationDurationCommand>(), It.IsAny<CancellationToken>()))
				.ReturnsAsync(new CommandSuccessResult());

			var result = await _controller.SetSignificantChangeConsultationDuration(routeId, request);

			result.Should().BeOfType<OkResult>();
			_mockMediator.Verify(m => m.Send(
				It.Is<SetSignificantChangeConsultationDurationCommand>(c =>
					c.Id == routeId
					&& c.ConsultationLastedMinimumThreeWeeks == request.ConsultationLastedMinimumThreeWeeks
					&& c.ConsultationDurationNotMetReason == request.ConsultationDurationNotMetReason),
				It.IsAny<CancellationToken>()), Times.Once);
		}

		[Fact]
		public async Task SetConsultationDuration_ReturnsNotFound_WhenProjectDoesNotExist()
		{
			var request = new SetSignificantChangeConsultationDurationPublicCommand(
				consultationLastedMinimumThreeWeeks: ConsultationDurationAnswer.Yes,
				consultationDurationNotMetReason: null);

			_mockMediator
				.Setup(m => m.Send(It.IsAny<SetSignificantChangeConsultationDurationCommand>(), It.IsAny<CancellationToken>()))
				.ReturnsAsync(new NotFoundCommandResult());

			var result = await _controller.SetSignificantChangeConsultationDuration(100, request);

			result.Should().BeOfType<NotFoundResult>();
		}

		[Fact]
		public async Task SetConsultationDuration_ReturnsBadRequest_WhenValidationFails()
		{
			var request = new SetSignificantChangeConsultationDurationPublicCommand(
				consultationLastedMinimumThreeWeeks: null,
				consultationDurationNotMetReason: null);

			var validationErrors = new[]
			{
				new ValidationError("ConsultationLastedMinimumThreeWeeks", "Consultation duration is required")
			};

			_mockMediator
				.Setup(m => m.Send(It.IsAny<SetSignificantChangeConsultationDurationCommand>(), It.IsAny<CancellationToken>()))
				.ReturnsAsync(new CommandValidationErrorResult(validationErrors));

			var result = await _controller.SetSignificantChangeConsultationDuration(100, request);

			result.Should().BeOfType<BadRequestObjectResult>()
				.Which.Value.Should().BeEquivalentTo(validationErrors);
		}
        
		[Fact]
		public async Task SetPlanningPermission_ReturnsOk_AndUsesRouteId_WhenCommandIsSuccessful()
		{
			var routeId = 100;
			var request = new SetSignificantChangePlanningPermissionPublicCommand(
				PlanningPermissionAnswer: PlanningPermissionAnswer.Yes,
				AdditionalInformation: "Further detail",
				SupportingEvidenceSharepointLink: "Supporting document");

			_mockMediator
				.Setup(m => m.Send(It.IsAny<SetSignificantChangePlanningPermissionCommand>(), It.IsAny<CancellationToken>()))
				.ReturnsAsync(new CommandSuccessResult());

			var result = await _controller.SetSignificantChangePlanningPermission(routeId, request);

			result.Should().BeOfType<OkResult>();
			_mockMediator.Verify(m => m.Send(
				It.Is<SetSignificantChangePlanningPermissionCommand>(c =>
					c.Id == routeId
					&& c.PlanningPermissionAnswer == request.PlanningPermissionAnswer
					&& c.AdditionalInformation == request.AdditionalInformation
					&& c.SupportingEvidenceSharepointLink == request.SupportingEvidenceSharepointLink),
				It.IsAny<CancellationToken>()), Times.Once);
		}

		[Fact]
		public async Task SetPlanningPermission_ReturnsNotFound_WhenProjectDoesNotExist()
		{
			var request = new SetSignificantChangePlanningPermissionPublicCommand(
				PlanningPermissionAnswer: PlanningPermissionAnswer.No,
				AdditionalInformation: null,
				SupportingEvidenceSharepointLink: null);

			_mockMediator
				.Setup(m => m.Send(It.IsAny<SetSignificantChangePlanningPermissionCommand>(), It.IsAny<CancellationToken>()))
				.ReturnsAsync(new NotFoundCommandResult());

			var result = await _controller.SetSignificantChangePlanningPermission(100, request);

			result.Should().BeOfType<NotFoundResult>();
		}

		[Fact]
		public async Task SetPlanningPermission_ReturnsBadRequest_WhenValidationFails()
		{
			var request = new SetSignificantChangePlanningPermissionPublicCommand(
				PlanningPermissionAnswer: PlanningPermissionAnswer.Yes,
				AdditionalInformation: null,
				SupportingEvidenceSharepointLink: null);

			var validationErrors = new[]
			{
				new ValidationError("PlanningPermissionAnswer", "Planning permission answer is required")
			};

			_mockMediator
				.Setup(m => m.Send(It.IsAny<SetSignificantChangePlanningPermissionCommand>(), It.IsAny<CancellationToken>()))
				.ReturnsAsync(new CommandValidationErrorResult(validationErrors));

			var result = await _controller.SetSignificantChangePlanningPermission(100, request);

			result.Should().BeOfType<BadRequestObjectResult>()
				.Which.Value.Should().BeEquivalentTo(validationErrors);
		}
        [Fact]
        public async Task SetOtherStakeholderEngagement_ReturnsOk_AndMapsAllAnswers()
        {
            var routeId = 100;
            var request = new SetSignificantChangeOtherStakeholderEngagementPublicCommand(
                trustConsultedStakeholders: false,
                trustConsultedStakeholdersNotConsultedReason: "Consultation details",
                wereThereAnyObjectionsRaised: true,
                stakeholderObjectionsDetails: "Objection details",
                relevantStakeholdersNotifiedOfAdmissionsChanges: YesNoNotApplicableAnswer.No,
                relevantStakeholdersNotifiedOfAdmissionsChangesReason: "Notification details",
                supportingEvidenceSharepointLink: "https://example.com/evidence");

            _mockMediator
                .Setup(m => m.Send(It.IsAny<SetSignificantChangeOtherStakeholderEngagementCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new CommandSuccessResult());

            var result = await _controller.SetSignificantChangeOtherStakeholderEngagement(routeId, request);

            result.Should().BeOfType<OkResult>();
            _mockMediator.Verify(m => m.Send(
                It.Is<SetSignificantChangeOtherStakeholderEngagementCommand>(c =>
                    c.Id == routeId
                    && c.TrustConsultedStakeholders == request.TrustConsultedStakeholders
                    && c.TrustConsultedStakeholdersNotConsultedReason == request.TrustConsultedStakeholdersNotConsultedReason
                    && c.WereThereAnyObjectionsRaised == request.WereThereAnyObjectionsRaised
                    && c.StakeholderObjectionsDetails == request.StakeholderObjectionsDetails
                    && c.RelevantStakeholdersNotifiedOfAdmissionsChanges == request.RelevantStakeholdersNotifiedOfAdmissionsChanges
                    && c.RelevantStakeholdersNotifiedOfAdmissionsChangesReason == request.RelevantStakeholdersNotifiedOfAdmissionsChangesReason
                    && c.SupportingEvidenceSharepointLink == request.SupportingEvidenceSharepointLink),
                It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task SetOtherStakeholderEngagement_ReturnsNotFound_WhenProjectDoesNotExist()
        {
            var request = new SetSignificantChangeOtherStakeholderEngagementPublicCommand(
                trustConsultedStakeholders: true,
                trustConsultedStakeholdersNotConsultedReason: null,
                wereThereAnyObjectionsRaised: false,
                stakeholderObjectionsDetails: null,
                relevantStakeholdersNotifiedOfAdmissionsChanges: YesNoNotApplicableAnswer.Yes,
                relevantStakeholdersNotifiedOfAdmissionsChangesReason: null,
                supportingEvidenceSharepointLink: null);

            _mockMediator
                .Setup(m => m.Send(It.IsAny<SetSignificantChangeOtherStakeholderEngagementCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new NotFoundCommandResult());

            var result = await _controller.SetSignificantChangeOtherStakeholderEngagement(100, request);

            result.Should().BeOfType<NotFoundResult>();
        }

        [Fact]
        public async Task SetFunding_ReturnsOk_AndUsesRouteId_WhenCommandIsSuccessful()
        {
            var request = new SetSignificantChangeFundingPublicCommand(
                FundingAnswer.No,
                "Funding is unavailable",
                "Business case");
            _mockMediator
                .Setup(m => m.Send(It.IsAny<SetSignificantChangeFundingCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new CommandSuccessResult());

            var result = await _controller.SetSignificantChangeFunding(100, request);

            result.Should().BeOfType<OkResult>();
            _mockMediator.Verify(m => m.Send(
                It.Is<SetSignificantChangeFundingCommand>(command =>
                    command.Id == 100
                    && command.FundingAnswer == FundingAnswer.No
                    && command.AdditionalInformation == "Funding is unavailable"
                    && command.SupportingEvidenceSharepointLink == "Business case"),
                It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task SetFunding_ReturnsNotFound_WhenProjectDoesNotExist()
        {
            var request = new SetSignificantChangeFundingPublicCommand(FundingAnswer.Yes, null, "Business case");
            _mockMediator
                .Setup(m => m.Send(It.IsAny<SetSignificantChangeFundingCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new NotFoundCommandResult());

            var result = await _controller.SetSignificantChangeFunding(100, request);

            result.Should().BeOfType<NotFoundResult>();
        }

    [Fact]
        public async Task SetLandTransaction_ReturnsOk_AndUsesRouteId_WhenCommandIsSuccessful()
        {
            var routeId = 100;
            var request = new SetSignificantChangeLandTransactionPublicCommand(
                landTransactionApplication: YesNoNotApplicableAnswer.NotApplicable,
                landTransactionApplicationAdditionalInfo: "Application details",
                landTransactionConsent: YesNoNotApplicableAnswer.Yes,
                landTransactionConsentAdditionalInfo: "Consent details",
                landTransactionSupportingEvidenceSharepointLink: "Evidence link");

            _mockMediator
                .Setup(m => m.Send(It.IsAny<SetSignificantChangeLandTransactionCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new CommandSuccessResult());

            var result = await _controller.SetSignificantChangeLandTransaction(routeId, request);

            result.Should().BeOfType<OkResult>();
            _mockMediator.Verify(m => m.Send(
                It.Is<SetSignificantChangeLandTransactionCommand>(c =>
                    c.Id == routeId
                    && c.LandTransactionApplication == request.LandTransactionApplication
                    && c.LandTransactionApplicationAdditionalInfo == request.LandTransactionApplicationAdditionalInfo
                    && c.LandTransactionConsent == request.LandTransactionConsent
                    && c.LandTransactionConsentAdditionalInfo == request.LandTransactionConsentAdditionalInfo
                    && c.LandTransactionSupportingEvidenceSharepointLink == request.LandTransactionSupportingEvidenceSharepointLink),
                    It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task SetRecommendation_ReturnsOk_AndUsesRouteId_WhenCommandIsSuccessful()
        {
            var request = new SetSignificantChangeRecommendationPublicCommand(
                Recommendation.Approve,
                "Yeah go for it");

            _mockMediator
                .Setup(m => m.Send(It.IsAny<SetSignificantChangeRecommendationCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new CommandSuccessResult());

            var result = await _controller.SetSignificantChangeRecommendation(100, request);

            result.Should().BeOfType<OkResult>();
            _mockMediator.Verify(m => m.Send(
                It.Is<SetSignificantChangeRecommendationCommand>(command =>
                    command.Id == 100
                    && command.Recommendation == Recommendation.Approve
                    && command.RecommendationMoreInformation == "Yeah go for it"),
                It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task SetClearance_ReturnsOk_AndUsesRouteId_WhenCommandIsSuccessful()
        {
            var request = new SetSignificantChangeClearancePublicCommand("Jane Smith", "John Doe");

            _mockMediator
                .Setup(m => m.Send(It.IsAny<SetSignificantChangeClearanceCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new CommandSuccessResult());

            var result = await _controller.SetSignificantChangeClearance(100, request);

            result.Should().BeOfType<OkResult>();
            _mockMediator.Verify(m => m.Send(
                It.Is<SetSignificantChangeClearanceCommand>(command =>
                    command.Id == 100
                    && command.RegionsGroupClearance == "Jane Smith"
                    && command.TrustRegulationClearance == "John Doe"),
                It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task SetOfstedInspection_ReturnsOk_AndUsesRouteId_WhenCommandIsSuccessful()
        {
            var inspectionDate = new DateTime(2026, 10, 20);
            var request = new SetSignificantChangeOfstedInspectionPublicCommand(
                inspectionDate,
                false,
                "Standards were not met",
                "Inspection evidence");
            _mockMediator
                .Setup(m => m.Send(It.IsAny<SetSignificantChangeOfstedInspectionCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new CommandSuccessResult());

            var result = await _controller.SetSignificantChangeOfstedInspection(100, request);

            result.Should().BeOfType<OkResult>();
            _mockMediator.Verify(m => m.Send(
                It.Is<SetSignificantChangeOfstedInspectionCommand>(command =>
                    command.Id == 100
                    && command.InspectionDate == inspectionDate
                    && command.MeetsOfstedStandards == false
                    && command.AdditionalInformation == "Standards were not met"
                    && command.SupportingEvidenceSharepointLink == "Inspection evidence"),
                It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task SetOfstedInspection_ReturnsNotFound_WhenProjectDoesNotExist()
        {
            var request = new SetSignificantChangeOfstedInspectionPublicCommand(null, null, null, null);
            _mockMediator
                .Setup(m => m.Send(It.IsAny<SetSignificantChangeOfstedInspectionCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new NotFoundCommandResult());

            var result = await _controller.SetSignificantChangeOfstedInspection(100, request);

            result.Should().BeOfType<NotFoundResult>();
        }

        [Fact]
        public async Task SetOfstedInspection_ReturnsBadRequest_WhenValidationFails()
        {
            var request = new SetSignificantChangeOfstedInspectionPublicCommand(null, null, null, null);
            var validationErrors = new[]
            {
                new ValidationError("inspectionDate", "inspection date is required")
            };
            _mockMediator
                .Setup(m => m.Send(It.IsAny<SetSignificantChangeOfstedInspectionCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new CommandValidationErrorResult(validationErrors));

            var result = await _controller.SetSignificantChangeOfstedInspection(100, request);

            result.Should().BeOfType<BadRequestObjectResult>()
                .Which.Value.Should().BeEquivalentTo(validationErrors);
        }

        [Fact]
        public async Task SetHqtfConsideration_ReturnsOk_AndUsesRouteId_WhenCommandIsSuccessful()
        {
            var request = new SetSignificantChangeHqtfConsiderationPublicCommand(
                HqtfConsiderationAnswer.No,
                "Not considered",
                "Evidence");
            _mockMediator
                .Setup(m => m.Send(It.IsAny<SetSignificantChangeHqtfConsiderationCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new CommandSuccessResult());

            var result = await _controller.SetSignificantChangeHqtfConsideration(100, request);

            result.Should().BeOfType<OkResult>();
            _mockMediator.Verify(m => m.Send(
                It.Is<SetSignificantChangeHqtfConsiderationCommand>(command =>
                    command.Id == 100
                    && command.HqtfConsiderationAnswer == HqtfConsiderationAnswer.No
                    && command.AdditionalInformation == "Not considered"
                    && command.SupportingEvidenceSharepointLink == "Evidence"),
                It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task SetSubtype_ReturnsOk_AndUsesRouteId_WhenCommandIsSuccessful()
        {
            _mockMediator
                .Setup(m => m.Send(It.IsAny<SetSignificantChangeSubtypeCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new CommandSuccessResult());

            var result = await _controller.SetSignificantChangeSubtype(
                100, new SetSignificantChangeSubtypePublicCommand(SignificantChangeSubtype.AddSatelliteSite));

            result.Should().BeOfType<OkResult>();
            _mockMediator.Verify(m => m.Send(
                It.Is<SetSignificantChangeSubtypeCommand>(c =>
                    c.Id == 100 && c.Subtype == SignificantChangeSubtype.AddSatelliteSite),
                It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task SetSubtype_ReturnsNotFound_WhenProjectDoesNotExist()
        {
            _mockMediator
                .Setup(m => m.Send(It.IsAny<SetSignificantChangeSubtypeCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new NotFoundCommandResult());

            var result = await _controller.SetSignificantChangeSubtype(
                100, new SetSignificantChangeSubtypePublicCommand(SignificantChangeSubtype.AddSatelliteSite));

            result.Should().BeOfType<NotFoundResult>();
        }

        [Fact]
        public async Task SetSubtype_ReturnsBadRequest_WhenValidationFails()
        {
            var validationErrors = new[] { new ValidationError("Subtype", "Select a subtype") };
            _mockMediator
                .Setup(m => m.Send(It.IsAny<SetSignificantChangeSubtypeCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new CommandValidationErrorResult(validationErrors));

            var result = await _controller.SetSignificantChangeSubtype(
                100, new SetSignificantChangeSubtypePublicCommand(null));

            result.Should().BeOfType<BadRequestObjectResult>()
                .Which.Value.Should().BeEquivalentTo(validationErrors);
        }

        [Fact]
        public async Task SetLandTransaction_ReturnsNotFound_WhenProjectDoesNotExist()
        {
            var request = new SetSignificantChangeLandTransactionPublicCommand(
                landTransactionApplication: YesNoNotApplicableAnswer.Yes,
                landTransactionApplicationAdditionalInfo: null,
                landTransactionConsent: YesNoNotApplicableAnswer.No,
                landTransactionConsentAdditionalInfo: null,
                landTransactionSupportingEvidenceSharepointLink: null);

            _mockMediator
                .Setup(m => m.Send(It.IsAny<SetSignificantChangeLandTransactionCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new NotFoundCommandResult());

            var result = await _controller.SetSignificantChangeLandTransaction(100, request);
            
            result.Should().BeOfType<NotFoundResult>();
        }

        [Fact]
        public async Task SetRecommendation_ReturnsNotFound_WhenProjectDoesNotExist()
        {
            var request = new SetSignificantChangeRecommendationPublicCommand(Recommendation.Withdraw, null);
            _mockMediator
                .Setup(m => m.Send(It.IsAny<SetSignificantChangeRecommendationCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new NotFoundCommandResult());

            var result = await _controller.SetSignificantChangeRecommendation(100, request);

            result.Should().BeOfType<NotFoundResult>();
        }

        [Fact]
        public async Task SetClearance_ReturnsNotFound_WhenProjectDoesNotExist()
        {
            var request = new SetSignificantChangeClearancePublicCommand("Jane Smith", null);
            _mockMediator
                .Setup(m => m.Send(It.IsAny<SetSignificantChangeClearanceCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new NotFoundCommandResult());

            var result = await _controller.SetSignificantChangeClearance(100, request);

            result.Should().BeOfType<NotFoundResult>();
        }

        [Fact]
        public async Task SetHqtfConsideration_ReturnsNotFound_WhenProjectDoesNotExist()
        {
            var request = new SetSignificantChangeHqtfConsiderationPublicCommand(
                HqtfConsiderationAnswer.Yes, null, "Evidence");
            _mockMediator
                .Setup(m => m.Send(It.IsAny<SetSignificantChangeHqtfConsiderationCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new NotFoundCommandResult());

            var result = await _controller.SetSignificantChangeHqtfConsideration(100, request);

            result.Should().BeOfType<NotFoundResult>();
        }

        [Fact]
        public async Task SetLandTransactionConsent_ReturnsBadRequest_WhenValidationFails()
        {
            var request = new SetSignificantChangeReligiousBodyConsultationPublicCommand(
                null, null, null, null, null, null, null);

            var validationErrors = new[]
            {
                new ValidationError("TrustConsultedReligiousBody", "Trust consulted religious body is required")
            };

            _mockMediator
                .Setup(m => m.Send(It.IsAny<SetSignificantChangeReligiousBodyConsultationCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new CommandValidationErrorResult(validationErrors));

            var result = await _controller.SetSignificantChangeReligiousBodyConsultation(100, request);

            result.Should().BeOfType<BadRequestObjectResult>()
                .Which.Value.Should().BeEquivalentTo(validationErrors);
        }

        [Fact]
        public async Task SetFhaRisksOrIssuesRaised_ReturnsOk_AndUsesRouteId_WhenCommandIsSuccessfull()
        {
            var request = new SetSignificantChangeFhaRisksOrIssuesRaisedPublicCommand(
                true,
                "Risks need consideration",
                "FHA evidence");
            _mockMediator
                .Setup(m => m.Send(It.IsAny<SetSignificantChangeFhaRisksOrIssuesRaisedCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new CommandSuccessResult());

            var result = await _controller.SetSignificantChangeFhaRisksOrIssuesRaised(100, request);

            result.Should().BeOfType<OkResult>();
            _mockMediator.Verify(m => m.Send(
                It.Is<SetSignificantChangeFhaRisksOrIssuesRaisedCommand>(command =>
                    command.Id == 100
                    && command.FhaRisksOrIssuesRaised == true
                    && command.AdditionalInformation == "Risks need consideration"
                    && command.SupportingEvidenceSharepointLink == "FHA evidence"),
                It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task SetFhaRisksOrIssuesRaised_ReturnsNotFound_WhenProjectDoesNotExist()
        {
            var request = new SetSignificantChangeFhaRisksOrIssuesRaisedPublicCommand(false, null, "FHA evidence");
            _mockMediator
                .Setup(m => m.Send(It.IsAny<SetSignificantChangeFhaRisksOrIssuesRaisedCommand>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new NotFoundCommandResult());

            var result = await _controller.SetSignificantChangeFhaRisksOrIssuesRaised(100, request);

            result.Should().BeOfType<NotFoundResult>();
        }

		[Fact]
		public async Task SetSignificantChangeSpecialSchoolSatelliteConsiderations_ReturnsNotFound_WhenProjectDoesNotExist()
		{
			var request = new SetSignificantChangeSpecialSchoolSatelliteConsiderationsPublicCommand(YesNoNotApplicableAnswer.Yes, null, "Evidence");
			_mockMediator
				.Setup(m => m.Send(It.IsAny<SetSignificantChangeSpecialSchoolSatelliteConsiderationsCommand>(), It.IsAny<CancellationToken>()))
				.ReturnsAsync(new NotFoundCommandResult());

			var result = await _controller.SetSignificantChangeSpecialSchoolSatelliteConsiderations(100, request);

			result.Should().BeOfType<NotFoundResult>();
		}

		[Fact]
		public async Task SetSignificantChangeSpecialSchoolSatelliteConsiderations_ReturnsOk_AndUsesRouteId_WhenCommandIsSuccessfull()
		{
			var request = new SetSignificantChangeSpecialSchoolSatelliteConsiderationsPublicCommand(
				YesNoNotApplicableAnswer.Yes,
				null,
				"Evidence");

			_mockMediator
				.Setup(m => m.Send(It.IsAny<SetSignificantChangeSpecialSchoolSatelliteConsiderationsCommand>(), It.IsAny<CancellationToken>()))
				.ReturnsAsync(new CommandSuccessResult());

			var result = await _controller.SetSignificantChangeSpecialSchoolSatelliteConsiderations(100, request);

			result.Should().BeOfType<OkResult>();
			_mockMediator.Verify(m => m.Send(
				It.Is<SetSignificantChangeSpecialSchoolSatelliteConsiderationsCommand>(command =>
					command.Id == 100
					&& command.Answer == YesNoNotApplicableAnswer.Yes
					&& command.AdditionalInformation == null
					&& command.SupportingEvidenceSharepointLink == "Evidence"),
				It.IsAny<CancellationToken>()), Times.Once);
		}


		private static CreateSignificantProjectCommand CreateValidCommand()
        {
            return new CreateSignificantProjectCommand(
                Urn: 123456,
                Tier: 2,
                Route: "Change of age range",
                TrustUkprn: "12345678",
                ApplicationId: null,
                ApplicationReference: null);
        }

        private static GetSignificantProjectsQuery CreateValidQuery()
        {
            return new GetSignificantProjectsQuery(
                Page: 1,
                Count: 10);
        }
        
    }
}
