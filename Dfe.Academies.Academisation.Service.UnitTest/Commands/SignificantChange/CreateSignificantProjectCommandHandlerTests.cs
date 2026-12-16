
using Dfe.Academies.Academisation.Core;
using Dfe.Academies.Academisation.Core.Utils;
using Dfe.Academies.Academisation.Domain.SeedWork;
using Dfe.Academies.Academisation.Domain.SignificantChange;
using Dfe.Academies.Academisation.IService.Query;
using Dfe.Academies.Academisation.IService.ServiceModels.SignificantChange;
using Dfe.Academies.Academisation.Service.Commands.SignificantChange;
using FluentAssertions;
using GovUK.Dfe.CoreLibs.Contracts.Academies.V4.Establishments;
using GovUK.Dfe.CoreLibs.Contracts.Academies.V4.Trusts;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using System.Collections.Generic;
using Xunit;

namespace Dfe.Academies.Academisation.Service.UnitTest.Commands.SignificantChange
{
	public class CreateSignificantProjectCommandHandlerTests
	{
		private readonly MockRepository _mockRepository;
		private readonly Mock<ISignificantChangeProjectRepository> _mockSignificantChangeProjectRepository;
		private readonly Mock<ISignificantChangeApplicationImportLogRepository> _mockTransmissionLogRepository;
		private readonly Mock<IAcademiesQueryService> _mockAcademiesQueryService;
		private readonly Mock<IDateTimeProvider> _mockDateTimeProvider;
		private readonly Mock<ILogger<CreateSignificantProjectCommandHandler>> _mockLogger;
		private readonly IOptions<SignificantChangeImportSimulationOptions> _simulationOptions;

		private static readonly string trustUkprn = "12345678";
		private static readonly string trustName = "a trust name";
		private static readonly int urn = 123456;
		private static readonly string schoolName = "a school name";
		private static readonly string companiesHouseNumber = "12345678";
		private static readonly string localAuthorityName = "a local authority";
		private static readonly string regionName = "a region";


		public CreateSignificantProjectCommandHandlerTests()
		{
			_mockRepository = new MockRepository(MockBehavior.Default);

			_mockSignificantChangeProjectRepository = _mockRepository.Create<ISignificantChangeProjectRepository>();
			_mockTransmissionLogRepository = _mockRepository.Create<ISignificantChangeApplicationImportLogRepository>();
			_mockAcademiesQueryService = _mockRepository.Create<IAcademiesQueryService>();
			_mockDateTimeProvider = _mockRepository.Create<IDateTimeProvider>();
			_mockLogger = _mockRepository.Create<ILogger<CreateSignificantProjectCommandHandler>>();
			_simulationOptions = Options.Create(new SignificantChangeImportSimulationOptions());

			_mockAcademiesQueryService.Setup(x => x.GetTrustWithStatus(trustUkprn))
				.ReturnsAsync(new AcademiesApiLookupResult<TrustDto>(
					AcademiesApiLookupStatus.Success,
					new TrustDto { Name = trustName, Ukprn = trustUkprn, CompaniesHouseNumber = companiesHouseNumber }));

			_mockAcademiesQueryService.Setup(x => x.GetTrustByEstablishmentUrnWithStatus(urn))
				.ReturnsAsync(new AcademiesApiLookupResult<TrustDto>(
					AcademiesApiLookupStatus.Success,
					new TrustDto { Name = trustName, Ukprn = trustUkprn, CompaniesHouseNumber = companiesHouseNumber }));

			_mockAcademiesQueryService.Setup(x => x.GetEstablishmentWithStatus(urn))
				.ReturnsAsync(new AcademiesApiLookupResult<EstablishmentDto>(
					AcademiesApiLookupStatus.Success,
					new EstablishmentDto
					{
						Name = schoolName,
						LocalAuthorityName = localAuthorityName,
						Gor = new NameAndCodeDto { Name = regionName },
						EstablishmentGroupType = new NameAndCodeDto { Code = trustUkprn }
					}));

			_mockTransmissionLogRepository
				.Setup(x => x.CountForApplicationId(It.IsAny<string>(), It.IsAny<CancellationToken>()))
				.ReturnsAsync(0);
			_mockTransmissionLogRepository
				.Setup(x => x.GetLatestCompletedForApplicationId(It.IsAny<string>(), It.IsAny<CancellationToken>()))
				.ReturnsAsync((SignificantChangeApplicationImportLog?)null);

			_mockSignificantChangeProjectRepository
				.Setup(x => x.GetByApplicationId(It.IsAny<string>(), It.IsAny<CancellationToken>()))
				.ReturnsAsync((SignificantChangeProject?)null);

			var mockContext = new Mock<IUnitOfWork>();
			_mockSignificantChangeProjectRepository.Setup(x => x.UnitOfWork).Returns(mockContext.Object);
			_mockTransmissionLogRepository.Setup(x => x.UnitOfWork).Returns(mockContext.Object);
		}

		private CreateSignificantProjectCommandHandler CreateHandler()
		{
			return CreateHandler(_simulationOptions);
		}

		private CreateSignificantProjectCommandHandler CreateHandler(IOptions<SignificantChangeImportSimulationOptions> simulationOptions)
		{
			return new CreateSignificantProjectCommandHandler(
				_mockSignificantChangeProjectRepository.Object,
				_mockTransmissionLogRepository.Object,
				_mockAcademiesQueryService.Object,
				_mockDateTimeProvider.Object,
				simulationOptions,
				_mockLogger.Object);
		}

		[Fact]
		public async Task Handle_ValidCommand_PersistsExpectedSignificantProject()
		{
			_mockSignificantChangeProjectRepository
				.Setup(x => x.Insert(It.IsAny<SignificantChangeProject>()));

			var handler = CreateHandler();
			var request = CreateValidCommand();
			CancellationToken cancellationToken = default;

			var result = await handler.Handle(request, cancellationToken);

			result.Should().BeOfType<CreateSuccessResult<SignificantChangeProjectResponse>>();

			_mockSignificantChangeProjectRepository.Verify(x => x.Insert(It.Is<SignificantChangeProject>(p =>
				p.Urn == request.Urn &&
				p.Tier == request.Tier &&
				p.TrustName == trustName &&
				p.TrustUkprn == trustUkprn &&
				p.SchoolName == schoolName &&
				p.TypeOfSignificantChange == request.Route &&
				p.Status == SignificantChangeStatus.PreDecision &&
				p.LocalAuthorityName == localAuthorityName &&
				p.CompaniesHouseNumber == companiesHouseNumber &&
				p.RegionName == regionName &&
				p.TrustApplication.SubmittedByUserId == request.SubmittedByUserId &&
				p.TrustApplication.SignificantChangeDate == request.SignificantChangeDate &&
				p.TrustApplication.FundingDetails == request.FundingDetails
			)), Times.Once);

			_mockAcademiesQueryService.Verify(x => x.GetEstablishmentWithStatus(request.Urn), Times.Once);
			_mockAcademiesQueryService.Verify(x => x.GetTrustByEstablishmentUrnWithStatus(request.Urn), Times.Once);
			_mockAcademiesQueryService.Verify(x => x.GetTrustWithStatus(It.IsAny<string>()), Times.Never);

			_mockSignificantChangeProjectRepository.Verify(x =>
				x.UnitOfWork.SaveChangesAsync(It.Is<CancellationToken>(c => c == cancellationToken)), Times.AtLeastOnce);
		}

		[Fact]
		public async Task Handle_ValidCommand_ReturnsCreateSuccessResponse()
		{
			_mockSignificantChangeProjectRepository
				.Setup(x => x.Insert(It.IsAny<SignificantChangeProject>()));

			var handler = CreateHandler();
			var request = CreateValidCommand();
			CancellationToken cancellationToken = default;

			var result = await handler.Handle(request, cancellationToken);

			result.Should().BeOfType<CreateSuccessResult<SignificantChangeProjectResponse>>();

			var payload = ((CreateSuccessResult<SignificantChangeProjectResponse>)result).Payload;
			payload.Urn.Should().Be(request.Urn);
			payload.Tier.Should().Be(request.Tier);
			payload.TrustName.Should().Be(trustName);
			payload.TrustUkprn.Should().Be(trustUkprn);
			payload.CompaniesHouseNumber.Should().Be(companiesHouseNumber);
			payload.SchoolName.Should().Be(schoolName);
			payload.LocalAuthorityName.Should().Be(localAuthorityName);
			payload.TypeOfSignificantChange.Should().Be(request.Route);
			payload.Status.Should().Be(nameof(SignificantChangeStatus.PreDecision));
		}

		[Fact]
		public async Task Handle_FileIdListsAndPsedStatement_AreMappedToTrustApplication()
		{
			SignificantChangeProject? persisted = null;
			_mockSignificantChangeProjectRepository
				.Setup(x => x.Insert(It.IsAny<SignificantChangeProject>()))
				.Callback<SignificantChangeProject>(p => persisted = p);

			var handler = CreateHandler();
			var request = CreateValidCommand() with
			{
				DraftAdmissionsArrangementsFileIds = ["draft-1", "draft-2"],
				ConsultationEvidenceFileIds = ["consultation-1"],
				NoLocalAuthorityObjectionsEvidenceFileIds = [],
				ReligiousBodyConsentSecuredEvidenceFileIds = ["religious-1", "religious-2", "religious-3"],
				PublicSectorEqualityDutyStatement = "impactsNotDisproportionateOnBalance"
			};

			await handler.Handle(request, default);

			persisted.Should().NotBeNull();
			var trustApplication = persisted!.TrustApplication;
			trustApplication.DraftAdmissionsArrangementsFileIds.Should().Equal("draft-1", "draft-2");
			trustApplication.ConsultationEvidenceFileIds.Should().Equal("consultation-1");
			trustApplication.NoLocalAuthorityObjectionsEvidenceFileIds.Should().BeEmpty();
			trustApplication.ReligiousBodyConsentSecuredEvidenceFileIds.Should().Equal("religious-1", "religious-2", "religious-3");
			trustApplication.PublicSectorEqualityDutyStatement.Should().Be("impactsNotDisproportionateOnBalance");
		}

		[Fact]
		public async Task Handle_NullFileIdLists_AreMappedAsNull()
		{
			SignificantChangeProject? persisted = null;
			_mockSignificantChangeProjectRepository
				.Setup(x => x.Insert(It.IsAny<SignificantChangeProject>()))
				.Callback<SignificantChangeProject>(p => persisted = p);

			var handler = CreateHandler();
			var request = CreateValidCommand() with
			{
				DraftAdmissionsArrangementsFileIds = null,
				ConsultationEvidenceFileIds = null,
				NoLocalAuthorityObjectionsEvidenceFileIds = null,
				ReligiousBodyConsentSecuredEvidenceFileIds = null,
				PublicSectorEqualityDutyStatement = null
			};

			await handler.Handle(request, default);

			persisted.Should().NotBeNull();
			persisted!.TrustApplication.DraftAdmissionsArrangementsFileIds.Should().BeNull();
			persisted.TrustApplication.ConsultationEvidenceFileIds.Should().BeNull();
			persisted.TrustApplication.NoLocalAuthorityObjectionsEvidenceFileIds.Should().BeNull();
			persisted.TrustApplication.ReligiousBodyConsentSecuredEvidenceFileIds.Should().BeNull();
			persisted.TrustApplication.PublicSectorEqualityDutyStatement.Should().BeNull();
		}

		[Fact]
		public async Task Handle_TypeOfSignificantChangeMissing_ReturnsValidationErrorAndDoesNotPersist()
		{
			var handler = CreateHandler();
			var request = CreateValidCommand() with { Route = string.Empty };
			CancellationToken cancellationToken = default;
			var result = await handler.Handle(request, cancellationToken);

			_mockLogger.Verify(
				x => x.Log(
					LogLevel.Warning,
					It.IsAny<EventId>(),
					It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains($"Type of significant change missing for application {request.ApplicationId}")),
					null,
					It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
				Times.Once);

			result.Should().BeOfType<CreateValidationErrorResult>();
			((CreateValidationErrorResult)result).ValidationErrors
				.Should().ContainSingle(e => e.PropertyName == "Route");

			_mockAcademiesQueryService.Verify(x => x.GetTrustByEstablishmentUrnWithStatus(It.IsAny<int>()), Times.Never);
			_mockAcademiesQueryService.Verify(x => x.GetTrustWithStatus(It.IsAny<string>()), Times.Never);
			_mockSignificantChangeProjectRepository.Verify(x => x.Insert(It.IsAny<SignificantChangeProject>()), Times.Never);
			_mockTransmissionLogRepository.Verify(x =>
				x.UnitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.AtLeastOnce);
		}

		[Fact]
		public async Task Handle_TrustNotFound_ReturnsValidationErrorAndDoesNotPersist()
		{
			_mockAcademiesQueryService.Setup(x => x.GetTrustByEstablishmentUrnWithStatus(urn))
				.ReturnsAsync(new AcademiesApiLookupResult<TrustDto>(
					AcademiesApiLookupStatus.NotFound,
					StatusCode: System.Net.HttpStatusCode.NotFound));

			_mockAcademiesQueryService.Setup(x => x.GetTrustWithStatus(trustUkprn))
				.ReturnsAsync(new AcademiesApiLookupResult<TrustDto>(
					AcademiesApiLookupStatus.NotFound,
					StatusCode: System.Net.HttpStatusCode.NotFound));

			var handler = CreateHandler();
			var request = CreateValidCommand();
			CancellationToken cancellationToken = default;
			var result = await handler.Handle(request, cancellationToken);

			_mockLogger.Verify(
				x => x.Log(
					LogLevel.Warning,
					It.IsAny<EventId>(),
					It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains($"Trust with UKPRN {trustUkprn} not found")),
					null,
					It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
				Times.Once);

			result.Should().BeOfType<CreateValidationErrorResult>();
			((CreateValidationErrorResult)result).ValidationErrors
				.Should().ContainSingle(e => e.PropertyName == "TrustUkprn");
		}

		[Fact]
		public async Task Handle_SchoolNotFound_ReturnsValidationErrorAndDoesNotPersist()
		{
			_mockAcademiesQueryService.Setup(x => x.GetEstablishmentWithStatus(urn))
				.ReturnsAsync(new AcademiesApiLookupResult<EstablishmentDto>(
					AcademiesApiLookupStatus.NotFound,
					StatusCode: System.Net.HttpStatusCode.NotFound));

			var handler = CreateHandler();
			var request = CreateValidCommand();
			CancellationToken cancellationToken = default;
			var result = await handler.Handle(request, cancellationToken);

			_mockLogger.Verify(
				x => x.Log(
					LogLevel.Warning,
					It.IsAny<EventId>(),
					It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains($"School with URN {urn} not found")),
					null,
					It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
				Times.Once);

			result.Should().BeOfType<CreateValidationErrorResult>();
			((CreateValidationErrorResult)result).ValidationErrors
				.Should().ContainSingle(e => e.PropertyName == "Urn");

			_mockSignificantChangeProjectRepository.Verify(x => x.Insert(It.IsAny<SignificantChangeProject>()), Times.Never);
			_mockTransmissionLogRepository.Verify(x =>
				x.UnitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.AtLeastOnce);
		}

		[Fact]
		public async Task Handle_SchoolWithoutTrustAssociation_ReturnsValidationErrorAndDoesNotPersist()
		{
			_mockAcademiesQueryService.Setup(x => x.GetEstablishmentWithStatus(urn))
				.ReturnsAsync(new AcademiesApiLookupResult<EstablishmentDto>(
					AcademiesApiLookupStatus.Success,
					new EstablishmentDto
					{
						Name = schoolName,
						LocalAuthorityName = localAuthorityName,
						Gor = new NameAndCodeDto { Name = regionName },
						EstablishmentGroupType = new NameAndCodeDto { Code = null! }
					}));
			_mockAcademiesQueryService.Setup(x => x.GetTrustByEstablishmentUrnWithStatus(urn))
				.ReturnsAsync(new AcademiesApiLookupResult<TrustDto>(
					AcademiesApiLookupStatus.NotFound,
					StatusCode: System.Net.HttpStatusCode.NotFound));

			var handler = CreateHandler();
			var request = CreateValidCommand();
			var result = await handler.Handle(request, default);

			result.Should().BeOfType<CreateValidationErrorResult>();
			((CreateValidationErrorResult)result).ValidationErrors
				.Should().ContainSingle(e => e.PropertyName == "TrustUkprn");

			_mockAcademiesQueryService.Verify(x => x.GetTrustByEstablishmentUrnWithStatus(request.Urn), Times.Once);
			_mockAcademiesQueryService.Verify(x => x.GetTrustWithStatus(It.IsAny<string>()), Times.Never);
			_mockSignificantChangeProjectRepository.Verify(x => x.Insert(It.IsAny<SignificantChangeProject>()), Times.Never);
		}

		[Fact]
		public async Task Handle_EstablishmentLookupFailure_ReturnsValidationErrorAndDoesNotPersist()
		{
			_mockAcademiesQueryService.Setup(x => x.GetEstablishmentWithStatus(urn))
				.ReturnsAsync(new AcademiesApiLookupResult<EstablishmentDto>(
					AcademiesApiLookupStatus.Failed,
					StatusCode: System.Net.HttpStatusCode.ServiceUnavailable));

			var handler = CreateHandler();
			var request = CreateValidCommand();
			var result = await handler.Handle(request, default);

			result.Should().BeOfType<CreateValidationErrorResult>();
			((CreateValidationErrorResult)result).ValidationErrors
				.Should().ContainSingle(e => e.PropertyName == "UrnLookup");

			_mockAcademiesQueryService.Verify(x => x.GetTrustByEstablishmentUrnWithStatus(It.IsAny<int>()), Times.Never);
			_mockAcademiesQueryService.Verify(x => x.GetTrustWithStatus(It.IsAny<string>()), Times.Never);
			_mockSignificantChangeProjectRepository.Verify(x => x.Insert(It.IsAny<SignificantChangeProject>()), Times.Never);
		}

		[Fact]
		public async Task Handle_TrustLookupFailure_ReturnsValidationErrorAndDoesNotPersist()
		{
			_mockAcademiesQueryService.Setup(x => x.GetTrustByEstablishmentUrnWithStatus(urn))
				.ReturnsAsync(new AcademiesApiLookupResult<TrustDto>(
					AcademiesApiLookupStatus.NotFound,
					StatusCode: System.Net.HttpStatusCode.NotFound));

			_mockAcademiesQueryService.Setup(x => x.GetTrustWithStatus(trustUkprn))
				.ReturnsAsync(new AcademiesApiLookupResult<TrustDto>(
					AcademiesApiLookupStatus.Failed,
					StatusCode: System.Net.HttpStatusCode.ServiceUnavailable));

			var handler = CreateHandler();
			var request = CreateValidCommand();
			var result = await handler.Handle(request, default);

			result.Should().BeOfType<CreateValidationErrorResult>();
			((CreateValidationErrorResult)result).ValidationErrors
				.Should().ContainSingle(e => e.PropertyName == "TrustLookup");

			_mockSignificantChangeProjectRepository.Verify(x => x.Insert(It.IsAny<SignificantChangeProject>()), Times.Never);
		}

		[Fact]
		public async Task Handle_SimulationEnabledAndRouteMatchesTotalFailure_Throws()
		{
			IOptions<SignificantChangeImportSimulationOptions> simulationOptions = Options.Create(new SignificantChangeImportSimulationOptions
			{
				Enabled = true
			});
			var handler = CreateHandler(simulationOptions);
			var request = CreateValidCommand() with { Route = "Add or remove sixth form" };

			await Assert.ThrowsAsync<InvalidOperationException>(() => handler.Handle(request, default));
		}

		[Fact]
		public async Task Handle_SimulationEnabledAndRouteMatchesSupplementaryFailure_ReturnsSucceededWithWarnings()
		{
			_mockSignificantChangeProjectRepository
				.Setup(x => x.Insert(It.IsAny<SignificantChangeProject>()));

			IOptions<SignificantChangeImportSimulationOptions> simulationOptions = Options.Create(new SignificantChangeImportSimulationOptions
			{
				Enabled = true
			});
			var handler = CreateHandler(simulationOptions);
			var request = CreateValidCommand() with { Route = "Add or remove satellite site" };

			var result = await handler.Handle(request, default);

			result.Should().BeOfType<CreateSuccessResult<SignificantChangeProjectResponse>>();
			CreateSuccessResult<SignificantChangeProjectResponse> successResult = (CreateSuccessResult<SignificantChangeProjectResponse>)result;
			successResult.Payload.ApplicationImportStatus.Should().Be(SignificantChangeApplicationImportStatus.PartiallySucceeded);
			successResult.Payload.ValidationErrorCount.Should().Be(1);
		}

		[Fact]
		public async Task Handle_InvalidPublicSectorEqualityDutyStatement_ReturnsSucceededWithWarnings()
		{
			_mockSignificantChangeProjectRepository
				.Setup(x => x.Insert(It.IsAny<SignificantChangeProject>()));

			var handler = CreateHandler();
			var request = CreateValidCommand() with
			{
				PublicSectorEqualityDutyStatement = "unknownImpactValue"
			};

			var result = await handler.Handle(request, default);

			result.Should().BeOfType<CreateSuccessResult<SignificantChangeProjectResponse>>();
			CreateSuccessResult<SignificantChangeProjectResponse> successResult = (CreateSuccessResult<SignificantChangeProjectResponse>)result;
			successResult.Payload.ApplicationImportStatus.Should().Be(SignificantChangeApplicationImportStatus.Succeeded);
			successResult.Payload.ValidationErrorCount.Should().Be(1);
		}

		[Fact]
		public async Task Handle_MalformedSupplementaryProperty_FailsOnlyAffectedGroup()
		{
			SignificantChangeProject? persisted = null;
			_mockSignificantChangeProjectRepository
				.Setup(x => x.Insert(It.IsAny<SignificantChangeProject>()))
				.Callback<SignificantChangeProject>(project => persisted = project);

			var handler = CreateHandler();
			var request = CreateValidCommand() with
			{
				FundingRequired = true,
				FundingDetails = new string('x', 5001),
				ConsultationOutcomesSummary = "Consultation summary remains valid"
			};

			var result = await handler.Handle(request, default);

			result.Should().BeOfType<CreateSuccessResult<SignificantChangeProjectResponse>>();
			CreateSuccessResult<SignificantChangeProjectResponse> successResult = (CreateSuccessResult<SignificantChangeProjectResponse>)result;
			successResult.Payload.ApplicationImportStatus.Should().Be(SignificantChangeApplicationImportStatus.PartiallySucceeded);
			successResult.Payload.ValidationErrorCount.Should().Be(1);

			persisted.Should().NotBeNull();
			persisted!.TrustApplication.ConsultationOutcomesSummary.Should().Be("Consultation summary remains valid");
			persisted.TrustApplication.FundingDetails.Should().BeNull();
		}

		[Fact]
		public async Task Handle_AllApplicableSupplementaryGroupsFail_ProjectIsStillCreated()
		{
			SignificantChangeProject? persisted = null;
			_mockSignificantChangeProjectRepository
				.Setup(x => x.Insert(It.IsAny<SignificantChangeProject>()))
				.Callback<SignificantChangeProject>(project => persisted = project);

			var handler = CreateHandler();
			var request = new CreateSignificantProjectCommand(
				Urn: urn,
				Tier: 2,
				Route: "Change of age range",
				ApplicationId: "SC-2026-FAILED-GROUPS",
				ApplicationReference: "SC_FAILED_GROUPS")
			{
				FundingRequired = true,
				FundingDetails = new string('x', 5001)
			};

			var result = await handler.Handle(request, default);

			result.Should().BeOfType<CreateSuccessResult<SignificantChangeProjectResponse>>();
			CreateSuccessResult<SignificantChangeProjectResponse> successResult = (CreateSuccessResult<SignificantChangeProjectResponse>)result;
			successResult.Payload.ApplicationImportStatus.Should().Be(SignificantChangeApplicationImportStatus.Failed);
			successResult.Payload.ValidationErrorCount.Should().Be(1);

			persisted.Should().NotBeNull();
			persisted!.TrustApplication.ApplicationId.Should().Be("SC-2026-FAILED-GROUPS");
			persisted.TrustApplication.FundingDetails.Should().BeNull();
		}

		[Fact]
		public async Task Handle_OnlySupplementaryWarnings_KeepsApplicationImportSucceeded()
		{
			_mockSignificantChangeProjectRepository
				.Setup(x => x.Insert(It.IsAny<SignificantChangeProject>()));

			var handler = CreateHandler();
			var request = CreateValidCommand() with
			{
				SupplementaryImportWarnings = new List<SignificantChangeSupplementaryImportIssue>
				{
					new SignificantChangeSupplementaryImportIssue(
						"consultationEvidenceFiles[1]",
						"INVALID_FILE_ID",
						"File id 'not-a-guid' is not a valid GUID.")
				}
			};

			var result = await handler.Handle(request, default);

			result.Should().BeOfType<CreateSuccessResult<SignificantChangeProjectResponse>>();
			CreateSuccessResult<SignificantChangeProjectResponse> successResult = (CreateSuccessResult<SignificantChangeProjectResponse>)result;
			successResult.Payload.ApplicationImportStatus.Should().Be(SignificantChangeApplicationImportStatus.Succeeded);
			successResult.Payload.ValidationErrorCount.Should().Be(1);
		}

		private static CreateSignificantProjectCommand CreateValidCommand()
		{
			return new CreateSignificantProjectCommand(
				Urn: urn,
				Tier: 2,
				Route: "Change of age range",
				ApplicationId: "SC-2026-0001",
				ApplicationReference: "SC_12345")
			{
				SubmittedByUserId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
				SubmittedByEmail = "submitter@education.gov.uk",
				SubmittedByFullName = "Submitter",
				SubmittedOn = new DateTimeOffset(2026, 12, 7, 0, 0, 0, TimeSpan.Zero),
				SignificantChangeDate = new DateOnly(2027, 1, 15),
				RequestAdmissionsVariation = true,
				FundingRequired = true,
				FundingSecured = false,
				FundingDetails = "Funding to be confirmed"
			};
		}
	}
}