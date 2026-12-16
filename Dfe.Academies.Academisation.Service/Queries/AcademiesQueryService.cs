using System.Net;
using System.Net.Http.Json;
using Dfe.Academies.Academisation.IService.Query; 
using Dfe.Academisation.CorrelationIdMiddleware;
using Microsoft.Extensions.Logging;
using Dfe.Academies.Academisation.Service.Extensions;
using Dfe.Academies.Academisation.Data.Http;
using Dfe.Academies.Academisation.Service.Queries.Models;
using GovUK.Dfe.CoreLibs.Contracts.Academies.V4.Establishments;
using GovUK.Dfe.CoreLibs.Contracts.Academies.V4.Trusts;

namespace Dfe.Academies.Academisation.Service.Queries
{
	public class AcademiesQueryService(ILogger<AcademiesQueryService> logger, IAcademiesApiClientFactory academiesApiClientFactory, ICorrelationContext correlationContext) : IAcademiesQueryService
	{
		public async Task<EstablishmentDto?> GetEstablishmentByUkprn(string ukprn)
		{
			var client = academiesApiClientFactory.Create(correlationContext);
			var response = await client.GetAsync($"/v4/establishment/{ukprn}");

			if (!response.IsSuccessStatusCode)
			{
				logger.LogError("Request for establishment failed for ukprn - {Ukprn}, statuscode - {StatusCode}", ukprn, response!.StatusCode);
				return null;
			}

			return await response.Content.ReadFromJsonAsync<EstablishmentDto>();
		}

		public async Task<EstablishmentDto?> GetEstablishment(int urn)
		{
			AcademiesApiLookupResult<EstablishmentDto> result = await GetEstablishmentWithStatus(urn);
			return result.Status == AcademiesApiLookupStatus.Success ? result.Value : null;
		}

		public async Task<AcademiesApiLookupResult<EstablishmentDto>> GetEstablishmentWithStatus(int urn)
		{
			var client = academiesApiClientFactory.Create(correlationContext);
			var response = await client.GetAsync($"/v4/establishment/urn/{urn}");

			if (response.StatusCode == HttpStatusCode.NotFound)
			{
				return new AcademiesApiLookupResult<EstablishmentDto>(AcademiesApiLookupStatus.NotFound, StatusCode: response.StatusCode);
			}

			if (!response.IsSuccessStatusCode)
			{
				logger.LogError("Request for establishment failed for urn - {Urn}, statuscode - {StatusCode}", urn, response!.StatusCode);
				return new AcademiesApiLookupResult<EstablishmentDto>(AcademiesApiLookupStatus.Failed, StatusCode: response.StatusCode);
			}

			EstablishmentDto? establishment = await response.Content.ReadFromJsonAsync<EstablishmentDto>();
			return new AcademiesApiLookupResult<EstablishmentDto>(AcademiesApiLookupStatus.Success, establishment, response.StatusCode);
		}

		public async Task<TrustDto?> GetTrust(string ukprn)
		{
			AcademiesApiLookupResult<TrustDto> result = await GetTrustWithStatus(ukprn);
			return result.Status == AcademiesApiLookupStatus.Success ? result.Value : null;
		}

		public async Task<AcademiesApiLookupResult<TrustDto>> GetTrustByEstablishmentUrnWithStatus(int urn)
		{
			var client = academiesApiClientFactory.Create(correlationContext);
			var request = new UrnRequestModel
			{
				Urns = [urn]
			};

			var response = await client.PostAsJsonAsync("v4/trusts/establishments/urns", request);

			if (response.StatusCode == HttpStatusCode.NotFound)
			{
				return new AcademiesApiLookupResult<TrustDto>(AcademiesApiLookupStatus.NotFound, StatusCode: response.StatusCode);
			}

			if (!response.IsSuccessStatusCode)
			{
				logger.LogError("Request for trust by establishment urn failed for urn - {Urn}, statuscode - {StatusCode}", urn, response!.StatusCode);
				return new AcademiesApiLookupResult<TrustDto>(AcademiesApiLookupStatus.Failed, StatusCode: response.StatusCode);
			}

			Dictionary<string, TrustDto>? trustsByUrn = await response.Content.ReadFromJsonAsync<Dictionary<string, TrustDto>>();
			if (trustsByUrn is null || trustsByUrn.Count == 0)
			{
				return new AcademiesApiLookupResult<TrustDto>(AcademiesApiLookupStatus.NotFound, StatusCode: response.StatusCode);
			}

			string urnKey = urn.ToString();
			if (trustsByUrn.TryGetValue(urnKey, out TrustDto? trustByUrn) && trustByUrn is not null)
			{
				return new AcademiesApiLookupResult<TrustDto>(AcademiesApiLookupStatus.Success, trustByUrn, response.StatusCode);
			}

			TrustDto? trust = trustsByUrn.Values.FirstOrDefault(trust => trust is not null);
			return trust is not null
				? new AcademiesApiLookupResult<TrustDto>(AcademiesApiLookupStatus.Success, trust, response.StatusCode)
				: new AcademiesApiLookupResult<TrustDto>(AcademiesApiLookupStatus.NotFound, StatusCode: response.StatusCode);
		}

		public async Task<AcademiesApiLookupResult<TrustDto>> GetTrustWithStatus(string ukprn)
		{
			var client = academiesApiClientFactory.Create(correlationContext);
			var response = await client.GetAsync($"/v4/trust/{ukprn}");

			if (response.StatusCode == HttpStatusCode.NotFound)
			{
				return new AcademiesApiLookupResult<TrustDto>(AcademiesApiLookupStatus.NotFound, StatusCode: response.StatusCode);
			}

			if (!response.IsSuccessStatusCode)
			{
				logger.LogError("Request for trust failed for ukprn - {Ukprn}, statuscode - {StatusCode}", ukprn, response!.StatusCode);
				return new AcademiesApiLookupResult<TrustDto>(AcademiesApiLookupStatus.Failed, StatusCode: response.StatusCode);
			}
			var trust = await response.Content.ReadFromJsonAsync<TrustDto>();

			return new AcademiesApiLookupResult<TrustDto>(AcademiesApiLookupStatus.Success, trust, response.StatusCode);
		}

		public async Task<TrustDto?> GetTrustByReferenceNumber(string trustReferenceNumber)
		{
			var client = academiesApiClientFactory.Create(correlationContext);
			var response = await client.GetAsync($"/v4/trust/trustReferenceNumber/{trustReferenceNumber}");

			if (!response.IsSuccessStatusCode)
			{
				logger.LogError("Request for trust failed for trustReferenceNumber - {TrustReferenceNumber}, statuscode - {StatusCode}", trustReferenceNumber, response!.StatusCode);
				return null;
			}
			var trust = await response.Content.ReadFromJsonAsync<TrustDto>();

			return trust;
		}

		public async Task<IEnumerable<EstablishmentDto>> GetBulkEstablishmentsByUkprn(IEnumerable<string> ukprns)
		{
			var client = academiesApiClientFactory.Create(correlationContext);

			string queryParameters = ukprns.Select(ukprn =>
			{
				return new KeyValuePair<string, string>("Ukprn", ukprn);
			})
			.ToList()
			.ToQueryString();

			var response = await client.GetAsync($"v4/establishments/ukprn/bulk{queryParameters}");

			if (!response.IsSuccessStatusCode)
			{
				logger.LogError("Request for establishments failed , statuscode - {StatusCode}", response!.StatusCode);
				return null!;
			}
			var establishments = await response.Content.ReadFromJsonAsync<IEnumerable<EstablishmentDto>>();

			return establishments!;
		}

		public async Task<IEnumerable<EstablishmentDto>> PostBulkEstablishmentsByUkprns(IEnumerable<string> ukprns)
		{
			var client = academiesApiClientFactory.Create(correlationContext);

			// the model here
			var request = new UkprnRequestModel
			{ 
				Ukprns = ukprns
			};

			var response = await client.PostAsJsonAsync("v4/establishments/bulk/ukprns", request);

			if (!response.IsSuccessStatusCode)
			{
				logger.LogError("Request for establishments failed , statuscode - {StatusCode}", response!.StatusCode);
				return null!;
			}

			var establishments = await response.Content.ReadFromJsonAsync<IEnumerable<EstablishmentDto>>();

			return establishments!;
		}

		public async Task<IEnumerable<EstablishmentDto>> PostBulkEstablishmentsByUrns(IEnumerable<int> urns)
		{
			var client = academiesApiClientFactory.Create(correlationContext);

			// the model here
			var request = new UrnRequestModel
			{
				Urns = urns
			};

			var response = await client.PostAsJsonAsync("v4/establishments/bulk/urns", request);

			if (!response.IsSuccessStatusCode)
			{
				logger.LogError("Request for establishments failed , statuscode - {StatusCode}", response!.StatusCode);
				return null!;
			}

			var establishments = await response.Content.ReadFromJsonAsync<IEnumerable<EstablishmentDto>>();

			return establishments!;
		}
	}
}
