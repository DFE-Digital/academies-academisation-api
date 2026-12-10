using Dfe.Academies.Academisation.Domain.SeedWork;

namespace Dfe.Academies.Academisation.Domain.SignificantChange;

public interface ISignificantChangeApplicationImportLogRepository
	: IRepository<SignificantChangeApplicationImportLog>, IGenericRepository<SignificantChangeApplicationImportLog>
{
	Task<int> CountForApplicationId(string applicationId, CancellationToken cancellationToken);
}
