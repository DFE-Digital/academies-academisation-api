using Dfe.Academies.Academisation.Core;
using Dfe.Academies.Academisation.Domain.Core.SignificantChange;
using Dfe.Academies.Academisation.Domain.SeedWork;
using Dfe.Academies.Academisation.Domain.SignificantChange;
using Dfe.Academies.Academisation.Service.Commands.SignificantChange;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Dfe.Academies.Academisation.Service.UnitTest.Commands.SignificantChange;

public class SetSignificantChangeSubtypeCommandHandlerTests
{
	private readonly Mock<ISignificantChangeProjectRepository> _repositoryMock = new();
	private readonly SetSignificantChangeSubtypeCommandHandler _handler;

	public SetSignificantChangeSubtypeCommandHandlerTests()
	{
		_handler = new SetSignificantChangeSubtypeCommandHandler(
			_repositoryMock.Object,
			new Mock<ILogger<SetSignificantChangeSubtypeCommandHandler>>().Object);
	}

	[Fact]
	public async Task Handle_ProjectNotFound_ReturnsNotFoundCommandResult()
	{
		var command = new SetSignificantChangeSubtypeCommand(100, SignificantChangeSubtype.AddSatelliteSite);
		_repositoryMock
			.Setup(x => x.GetSignificantChangeProjectById(command.Id, It.IsAny<CancellationToken>()))
			.ReturnsAsync((SignificantChangeProject?)null);

		var result = await _handler.Handle(command, CancellationToken.None);

		result.Should().BeOfType<NotFoundCommandResult>();
		_repositoryMock.Verify(x => x.Update(It.IsAny<SignificantChangeProject>()), Times.Never);
	}

	[Theory]
	[InlineData(null)]
	[InlineData(999)]
	public async Task Handle_MissingOrUndefinedSubtype_ReturnsValidationError(int? value)
	{
		var command = new SetSignificantChangeSubtypeCommand(1, (SignificantChangeSubtype?)value);

		var result = await _handler.Handle(command, CancellationToken.None);

		result.Should().BeOfType<CommandValidationErrorResult>();
		_repositoryMock.Verify(x => x.Update(It.IsAny<SignificantChangeProject>()), Times.Never);
	}

	[Fact]
	public async Task Handle_ProjectFound_SetsSubtypeAndPersists()
	{
		var command = new SetSignificantChangeSubtypeCommand(200, SignificantChangeSubtype.RemoveBoardingProvision);
		var project = SignificantChangeProject.Create(new SignificantChangeProjectOptions(
			123456, 1, "Test Trust", "12345678", "Change of age range", "Test School"), DateTime.UtcNow);

		var unitOfWorkMock = new Mock<IUnitOfWork>();
		unitOfWorkMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
		_repositoryMock.Setup(x => x.UnitOfWork).Returns(unitOfWorkMock.Object);
		_repositoryMock
			.Setup(x => x.GetSignificantChangeProjectById(command.Id, It.IsAny<CancellationToken>()))
			.ReturnsAsync(project);

		var result = await _handler.Handle(command, CancellationToken.None);

		result.Should().BeOfType<CommandSuccessResult>();
		project.Details.Subtype.Should().Be(SignificantChangeSubtype.RemoveBoardingProvision);
		project.Details.GetSubtypeTaskStatus().Should().Be(SignificantChangeTaskStatus.Completed);
		_repositoryMock.Verify(x => x.Update(project), Times.Once);
		unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
	}
}
