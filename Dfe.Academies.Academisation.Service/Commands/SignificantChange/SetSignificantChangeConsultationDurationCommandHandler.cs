using Dfe.Academies.Academisation.Core;
using Dfe.Academies.Academisation.Domain.SignificantChange;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Dfe.Academies.Academisation.Service.Commands.SignificantChange;

public class SetSignificantChangeConsultationDurationCommandHandler(
	ISignificantChangeProjectRepository repository,
	ILogger<SetSignificantChangeConsultationDurationCommandHandler> logger)
	: IRequestHandler<SetSignificantChangeConsultationDurationCommand, CommandResult>
{
	public async Task<CommandResult> Handle(SetSignificantChangeConsultationDurationCommand request, CancellationToken cancellationToken)
	{
		var existingProject = await repository.GetSignificantChangeProjectById(request.Id, cancellationToken);

		if (existingProject is null)
		{
			logger.LogError("Significant change project not found with id: {ProjectId}", request.Id);
			return new NotFoundCommandResult();
		}

		existingProject.SetConsultationDuration(
			request.ConsultationLastedMinimumThreeWeeks,
			request.ConsultationDurationNotMetReason,
			request.SupportingEvidenceSharepointLink);

		repository.Update(existingProject);
		await repository.UnitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

		return new CommandSuccessResult();
	}
}
