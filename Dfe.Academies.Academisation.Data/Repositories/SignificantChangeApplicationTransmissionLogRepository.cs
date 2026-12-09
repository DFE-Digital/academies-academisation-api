using Dfe.Academies.Academisation.Domain.SeedWork;
using Dfe.Academies.Academisation.Domain.SignificantChange;
using Microsoft.EntityFrameworkCore;

namespace Dfe.Academies.Academisation.Data.Repositories;

public class SignificantChangeApplicationTransmissionLogRepository(AcademisationContext context)
	: GenericRepository<SignificantChangeApplicationTransmissionLog>(context), ISignificantChangeApplicationTransmissionLogRepository
{
	private readonly AcademisationContext _context = context;

	public IUnitOfWork UnitOfWork => _context;

	public Task<int> CountForApplicationId(string applicationId, CancellationToken cancellationToken)
	{
		return dbSet.CountAsync(log => log.ApplicationId == applicationId, cancellationToken);
	}
}
