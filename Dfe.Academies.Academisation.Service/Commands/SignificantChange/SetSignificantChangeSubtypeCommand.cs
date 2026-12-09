using Dfe.Academies.Academisation.Domain.Core.SignificantChange;
using Dfe.Academies.Academisation.Core;
using MediatR;

namespace Dfe.Academies.Academisation.Service.Commands.SignificantChange;

public record SetSignificantChangeSubtypePublicCommand(SignificantChangeSubtype? Subtype);

public record SetSignificantChangeSubtypeCommand(
	int Id,
	SignificantChangeSubtype? Subtype)
	: SetSignificantChangeSubtypePublicCommand(Subtype), IRequest<CommandResult>;
