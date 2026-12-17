namespace Dfe.Academies.Academisation.Service.Commands.SignificantChange
{
	public class SignificantChangeImportSimulationOptions
	{
		public bool Enabled { get; set; }
		public string TotalFailureRoute { get; set; } = "Add or remove sixth form";
		public string SupplementaryFailureRoute { get; set; } = "Add or remove satellite site";
	}
}
