using DomainLayer.Interfaces;
using DomainLayer.Models.Profiles;
using InfrastructureLayer.Context;
using Microsoft.EntityFrameworkCore;

namespace InfrastructureLayer.Repositories;

public sealed class ProfileRepository(ApplicationDbContext context) : Repository(context), IProfileRepository
{
    private IQueryable<Profile> Profiles => Db.Profiles.Include(profile => profile.User)
        .Include(profile => profile.Workplaces).Include(profile => profile.ContactLinks)
        .Include(profile => profile.Media).AsSplitQuery();

    public Task<Profile?> GetByUserId(long userId, CancellationToken token) =>
        Profiles.SingleOrDefaultAsync(profile => profile.UserId == userId, token);

    public Task<Profile?> GetBySlug(string slug, CancellationToken token) =>
        Profiles.SingleOrDefaultAsync(profile => profile.Slug == slug, token);

    public Task<bool> IsSlugExist(string slug, long exceptProfileId, CancellationToken token) =>
        Db.Profiles.AnyAsync(profile => profile.Slug == slug && profile.Id != exceptProfileId, token);

    public Task<int> GetWaitingVerificationCount(CancellationToken token) =>
        Db.Profiles.CountAsync(profile => profile.MedicalCouncilNumber != null && !profile.IsVerified, token);

    public async Task AddVisit(ProfileVisit visit, CancellationToken token) => await Db.Visits.AddAsync(visit, token);

    public Task<Dictionary<VisitSource, int>> GetVisits(long profileId, DateTime since, CancellationToken token) =>
        Db.Visits.Where(visit => visit.ProfileId == profileId && visit.CreatedDate >= since)
            .GroupBy(visit => visit.Source).Select(group => new { Source = group.Key, Count = group.Count() })
            .ToDictionaryAsync(row => row.Source, row => row.Count, token);

    public void RemoveContactLink(ContactLink link) => Db.Remove(link);
    public void RemoveWorkplace(Workplace workplace) => Db.Remove(workplace);
}
