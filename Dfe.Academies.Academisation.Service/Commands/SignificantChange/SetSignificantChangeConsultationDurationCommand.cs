using Dfe.Academies.Academisation.Core;
using Dfe.Academies.Academisation.Domain.SignificantChange;
using MediatR;

namespace Dfe.Academies.Academisation.Service.Commands.SignificantChange;

public record SetSignificantChangeConsultationDurationPublicCommand(
	ConsultationDurationAnswer? ConsultationLastedMinimumThreeWeeks,
	string? ConsultationDurationNotMetReason,
	string? SupportingEvidenceSharepointLink);


public record SetSignificantChangeConsultationDurationCommand(
	int Id,
	ConsultationDurationAnswer? ConsultationLastedMinimumThreeWeeks,
	string? ConsultationDurationNotMetReason,
	string? SupportingEvidenceSharepointLink) : IRequest<CommandResult>;

