using DomainLayer.Interfaces;
using DomainLayer.Models.Profiles;
using DomainLayer.ViewModels.Common;
using DomainLayer.ViewModels.Tags;
using InfrastructureLayer.Context;
using Microsoft.EntityFrameworkCore;

namespace InfrastructureLayer.Repositories;

public sealed class TagRepository(ApplicationDbContext context) : Repository(context), ITagRepository
{
    public Task<Tag?> GetByCode(string code, CancellationToken token) =>
        Db.Tags.Include(tag => tag.Profile).SingleOrDefaultAsync(tag => tag.Code == code, token);

    public Task<List<Tag>> GetByUserId(long userId, CancellationToken token) =>
        Db.Tags.Where(tag => tag.Profile!.UserId == userId).OrderBy(tag => tag.Id).ToListAsync(token);

    public Task<List<Tag>> GetUnclaimed(CancellationToken token) =>
        Db.Tags.Where(tag => tag.ProfileId == null && tag.IsActive).ToListAsync(token);

    public Task AddRange(IEnumerable<Tag> tags, CancellationToken token) => Db.Tags.AddRangeAsync(tags, token);

    public Task IncreaseScanCount(long id, CancellationToken token) =>
        Db.Tags.Where(tag => tag.Id == id).ExecuteUpdateAsync(update =>
            update.SetProperty(tag => tag.ScanCount, tag => tag.ScanCount + 1), token);

    public Task FilterTags(PagingViewModel<TagViewModel> filter, CancellationToken token)
    {
        var query = Db.Tags.AsQueryable();
        if (!string.IsNullOrWhiteSpace(filter.Search))
            query = query.Where(tag => tag.Code.Contains(filter.Search) || tag.Label!.Contains(filter.Search)
                || tag.Profile!.DisplayName.Contains(filter.Search));
        return Page(query.OrderByDescending(tag => tag.Id).Select(tag => new TagViewModel
        {
            Id = tag.Id, Code = tag.Code, Label = tag.Label, IsActive = tag.IsActive, ScanCount = tag.ScanCount,
            CreatedDate = tag.CreatedDate, OwnerName = tag.Profile!.DisplayName, OwnerSlug = tag.Profile.Slug
        }), filter, token);
    }
}
