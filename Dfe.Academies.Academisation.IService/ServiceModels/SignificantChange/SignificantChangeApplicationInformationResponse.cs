using Dfe.Academies.Academisation.Domain.SignificantChange;

namespace Dfe.Academies.Academisation.IService.ServiceModels.SignificantChange;

public class SignificantChangeApplicationInformationResponse : SignificantChangeApplicationData
{
	public SignificantChangeApplicationImportStatus ApplicationImportStatus { get; set; }
}
