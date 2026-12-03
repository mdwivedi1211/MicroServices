using OrderService.DTO;
using OrderService.Models;

namespace OrderService.Repositories
{
    public interface IOrderRepository
    {
        public Task<IEnumerable<Orders>> GetOrdersAsync();
        public Task<Orders?> GetOrderByIdAsync(int Id);
        public Task<string> CreateOrderAsync(OrderDTO orders);
        public Task<string> UpdateOrderAsync(OrderDTO orders);
        public Task<bool> DeleteOrderAsync(int Id);
    }
}
