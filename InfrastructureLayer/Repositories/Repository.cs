using DomainLayer.ViewModels.Common;
using InfrastructureLayer.Context;
using Microsoft.EntityFrameworkCore;

namespace InfrastructureLayer.Repositories;

public abstract class Repository(ApplicationDbContext context)
{
    protected ApplicationDbContext Db => context;

    public Task SaveChanges(CancellationToken token) => Db.SaveChangesAsync(token);

    public async Task<bool> TrySaveChanges(CancellationToken token)
    {
        try
        {
            await SaveChanges(token);
            return true;
        }
        catch (DbUpdateConcurrencyException)
        {
            Db.ChangeTracker.Clear();
            return false;
        }
    }

    protected static async Task Page<T>(IQueryable<T> query, PagingViewModel<T> filter, CancellationToken token)
    {
        filter.AllEntitiesCount = await query.CountAsync(token);
        filter.PageId = Math.Clamp(filter.PageId, 1, filter.PageCount);
        filter.Entities = await query.Skip((filter.PageId - 1) * filter.TakeEntity).Take(filter.TakeEntity).ToListAsync(token);
    }
}
