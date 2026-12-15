using Dfe.Academies.Academisation.Domain.SignificantChange;

namespace Dfe.Academies.Academisation.IService.ServiceModels.SignificantChange;

/// <summary>Represents whether existing academy performance concerns make it a risk to increase SEN pupil places.</summary>
public sealed record SignificantChangeAcademyPerformanceConcernsResponse
{
	public YesNoNotApplicableAnswer? Answer { get; init; }
	public string? AdditionalInformation { get; init; }
	public string? SupportingEvidence { get; init; }
	public SignificantChangeAcademyPerformanceConcernsApplicationDataResponse? ApplicationData { get; set; }
	public string Status { get; init; } = string.Empty;
}
