using Dfe.Academies.Academisation.Core;
using Dfe.Academies.Academisation.Service.Commands.SignificantChange;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Dfe.Academies.Academisation.WebApi.Controllers
{
	[Route("significant-change")]
	[ApiController]
	[ProducesResponseType(StatusCodes.Status401Unauthorized)]
	public class SignificantChangeSubtypeController(IMediator mediator) : ControllerBase
	{
		/// <summary>Sets the subtype that best describes the significant change.</summary>
		[HttpPut("{id:int}/Subtype", Name = "SetSignificantChangeSubtype")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		[ProducesResponseType(StatusCodes.Status400BadRequest)]
		[ProducesResponseType(StatusCodes.Status404NotFound)]
		public async Task<ActionResult> SetSignificantChangeSubtype(
			int id,
			[FromBody] SetSignificantChangeSubtypePublicCommand request,
			CancellationToken cancellationToken = default)
		{
			var command = new SetSignificantChangeSubtypeCommand(id, request.Subtype);

			CommandResult result = await mediator.Send(command, cancellationToken);

			return result switch
			{
				CommandSuccessResult => Ok(),
				NotFoundCommandResult => NotFound(),
				CommandValidationErrorResult validationErrorResult =>
					BadRequest(validationErrorResult.ValidationErrors),
				_ => throw new NotImplementedException()
			};
		}
	}
}
