using Dfe.Academies.Academisation.Domain.SeedWork;

namespace Dfe.Academies.Academisation.Domain.SignificantChange;

public interface ISignificantChangeApplicationTransmissionLogRepository
	: IRepository<SignificantChangeApplicationTransmissionLog>, IGenericRepository<SignificantChangeApplicationTransmissionLog>
{
	Task<int> CountForApplicationId(string applicationId, CancellationToken cancellationToken);
}
