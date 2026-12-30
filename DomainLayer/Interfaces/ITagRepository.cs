using DomainLayer.Models.Profiles;
using DomainLayer.ViewModels.Common;
using DomainLayer.ViewModels.Tags;

namespace DomainLayer.Interfaces
{
    public interface ITagRepository
    {
        Task<Tag?> GetByCode(string code, CancellationToken cancellationToken);
        Task<List<Tag>> GetByUserId(long userId, CancellationToken cancellationToken);
        Task<List<Tag>> GetUnclaimed(CancellationToken cancellationToken);
        Task AddRange(IEnumerable<Tag> tags, CancellationToken cancellationToken);
        Task IncreaseScanCount(long id, CancellationToken cancellationToken);
        Task FilterTags(PagingViewModel<TagViewModel> filter, CancellationToken cancellationToken);
        /// <returns>false اگر هم‌زمان درخواست دیگری رکورد را تغییر داده باشد</returns>
        Task<bool> TrySaveChanges(CancellationToken cancellationToken);
    }
}
