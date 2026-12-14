using Dfe.Academies.Academisation.Core;
using Dfe.Academies.Academisation.Domain.SignificantChange;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Dfe.Academies.Academisation.Service.Commands.SignificantChange;

public class SetSignificantChangeSubtypeCommandHandler(
	ISignificantChangeProjectRepository repository,
	ILogger<SetSignificantChangeSubtypeCommandHandler> logger)
	: IRequestHandler<SetSignificantChangeSubtypeCommand, CommandResult>
{
	public async Task<CommandResult> Handle(SetSignificantChangeSubtypeCommand request, CancellationToken cancellationToken)
	{
		if (request.Subtype is not { } subtype || !Enum.IsDefined(subtype))
		{
			return new CommandValidationErrorResult(new List<ValidationError>
			{
				new(nameof(request.Subtype), "Select a subtype")
			});
		}

		var existingProject = await repository.GetSignificantChangeProjectById(request.Id, cancellationToken);

		if (existingProject is null)
		{
			logger.LogError("Significant change project not found with id: {ProjectId}", request.Id);
			return new NotFoundCommandResult();
		}

		existingProject.SetSubtype(subtype);

		repository.Update(existingProject);
		await repository.UnitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

		return new CommandSuccessResult();
	}
}
