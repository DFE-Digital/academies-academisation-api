using System.Net;

namespace Dfe.Academies.Academisation.IService.Query
{
	public enum AcademiesApiLookupStatus
	{
		Success,
		NotFound,
		Failed
	}

	public record AcademiesApiLookupResult<T>(
		AcademiesApiLookupStatus Status,
		T? Value = default,
		HttpStatusCode? StatusCode = null);
}
