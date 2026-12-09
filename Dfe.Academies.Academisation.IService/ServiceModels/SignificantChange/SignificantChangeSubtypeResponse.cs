using Dfe.Academies.Academisation.Domain.Core.SignificantChange;

namespace Dfe.Academies.Academisation.IService.ServiceModels.SignificantChange;

public class SignificantChangeSubtypeResponse
{
	public SignificantChangeSubtype? Subtype { get; set; }
	public string Status { get; set; } = string.Empty;
}
