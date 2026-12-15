using Dfe.Academies.Academisation.Domain.SignificantChange;

namespace Dfe.Academies.Academisation.IService.ServiceModels.SignificantChange;

public sealed record SignificantChangeSpecialistBaseConsiderationsResponse
{
	public YesNoNotApplicableAnswer? Answer { get; init; }
	public string? AdditionalInformation { get; init; }
	public string? SupportingEvidence { get; init; }
	public SignificantChangeSpecialistBaseConsiderationsApplicationDataResponse? ApplicationData { get; set; }
	public string Status { get; init; } = string.Empty;
}
