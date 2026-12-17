using Dfe.Academies.Academisation.Service.Commands.SignificantChange;
using FluentValidation;

namespace Dfe.Academies.Academisation.Service.CommandValidations
{
	public class CreateSignificantProjectCommandValidator : AbstractValidator<CreateSignificantProjectCommand>
	{
		private const int MaxOptionalTextLength = 5000;

		public CreateSignificantProjectCommandValidator()
		{

			RuleFor(x => x.Route)
				.NotEmpty()
				.WithMessage("Route must not be empty");

			RuleFor(x => x.Tier)
				.InclusiveBetween((byte)1, (byte)3)
				.WithMessage("Tier must be 1, 2 or 3");

			RuleFor(x => x.Urn)
				.InclusiveBetween(100000, 199999)
				.WithMessage("Urn must be 6 digits and start with a 1");

			RuleFor(x => x.ApplicationId)
				.NotEmpty()
				.MaximumLength(MaxOptionalTextLength);
			RuleFor(x => x.ApplicationReference)
				.NotEmpty()
				.MaximumLength(MaxOptionalTextLength);
		}
	}
}
