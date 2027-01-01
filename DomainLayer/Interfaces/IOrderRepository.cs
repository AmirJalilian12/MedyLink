using DomainLayer.Models.Subscriptions;
using DomainLayer.ViewModels.Common;
using DomainLayer.ViewModels.Subscriptions;

namespace DomainLayer.Interfaces
{
    public interface IOrderRepository
    {
        Task AddOrder(Order order, CancellationToken cancellationToken);
        Task<Order?> GetOrder(long id, CancellationToken cancellationToken);
        Task<List<OrderViewModel>> GetUserOrders(long userId, CancellationToken cancellationToken);
        Task FilterOrders(PagingViewModel<OrderViewModel> filter, CancellationToken cancellationToken);
        Task<long> GetPaidAmount(DateTime since, CancellationToken cancellationToken);

        Task<OrderViewModel?> Find(string trackingCode, long? ownerId, CancellationToken token);
        Task SaveChanges(CancellationToken token);
        Task<bool> TrySaveChanges(CancellationToken token);
    }
}
