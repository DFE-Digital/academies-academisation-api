using Dfe.Academies.Academisation.Domain.SeedWork;
using Dfe.Academies.Academisation.Domain.SignificantChange;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Dfe.Academies.Academisation.Data.Repositories;

public class SignificantChangeApplicationImportLogRepository(AcademisationContext context)
	: GenericRepository<SignificantChangeApplicationImportLog>(context), ISignificantChangeApplicationImportLogRepository
{
	private readonly AcademisationContext _context = context;

	public IUnitOfWork UnitOfWork => _context;

	public Task<int> CountForApplicationId(string applicationId, CancellationToken cancellationToken)
	{
		return dbSet.CountAsync(log => log.ApplicationId == applicationId, cancellationToken);
	}

	public Task<SignificantChangeApplicationImportLog?> GetLatestCompletedForApplicationId(
		string applicationId,
		CancellationToken cancellationToken)
	{
		return dbSet
			.Where(log => log.ApplicationId == applicationId && log.CompletedAt.HasValue)
			.OrderByDescending(log => log.AttemptNumber)
			.FirstOrDefaultAsync(cancellationToken);
	}

	public Task<SignificantChangeApplicationImportLog?> GetLatestCompletedForProjectId(
		int projectId,
		CancellationToken cancellationToken)
	{
		return dbSet
			.Where(log => log.SignificantChangeProjectId == projectId && log.CompletedAt.HasValue)
			.OrderByDescending(log => log.AttemptNumber)
			.FirstOrDefaultAsync(cancellationToken);
	}
}
