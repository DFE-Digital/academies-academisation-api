using System.Threading;
using System.Threading.Tasks;
using Dfe.Academies.Academisation.Core;
using Dfe.Academies.Academisation.Domain.Core.SignificantChange;
using Dfe.Academies.Academisation.Service.Commands.SignificantChange;
using Dfe.Academies.Academisation.WebApi.Controllers;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace Dfe.Academies.Academisation.WebApi.UnitTest.Controller;

public class SignificantChangeSubtypeControllerTests
{
	private readonly Mock<IMediator> _mockMediator = new();
	private readonly SignificantChangeSubtypeController _controller;

	public SignificantChangeSubtypeControllerTests()
	{
		_controller = new SignificantChangeSubtypeController(_mockMediator.Object);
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
}
