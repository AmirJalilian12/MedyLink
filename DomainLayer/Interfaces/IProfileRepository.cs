using DomainLayer.Models.Profiles;

namespace DomainLayer.Interfaces
{
    public interface IProfileRepository
    {
        Task<Profile?> GetByUserId(long userId, CancellationToken cancellationToken);
        Task<Profile?> GetBySlug(string slug, CancellationToken cancellationToken);
        Task<bool> IsSlugExist(string slug, long exceptProfileId, CancellationToken cancellationToken);
        Task<int> GetWaitingVerificationCount(CancellationToken cancellationToken);
        Task AddVisit(ProfileVisit visit, CancellationToken cancellationToken);
        Task<Dictionary<VisitSource, int>> GetVisits(long profileId, DateTime since, CancellationToken cancellationToken);
        void RemoveContactLink(ContactLink link);
        void RemoveWorkplace(Workplace workplace);
        Task SaveChanges(CancellationToken cancellationToken);
    }
}
