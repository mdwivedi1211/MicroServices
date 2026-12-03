using OrderService.Data;
using OrderService.Models;
using OrderService.DTO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;

namespace OrderService.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly AppDBContext _context;
        public OrderRepository(AppDBContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Orders>> GetOrdersAsync()
        {
            return await _context.Orders.ToListAsync();
        }

        public async Task<Orders?> GetOrderByIdAsync(int Id)
        {
            return await _context.Orders.Where(a => a.Id == Id).FirstOrDefaultAsync();
        }

        public async Task<string> CreateOrderAsync(OrderDTO orders)
        {
            try
            {
                var orderEntity = new Orders
                {
                    ProductId = orders.ProductId,
                    CustomerName = orders.CustomerName ?? string.Empty,
                    CustomerEmail = orders.CustomerEmail ?? string.Empty,
                    Quantity = orders.Quantity,
                    TotalAmount = orders.TotalAmount,
                    OrderDate = orders.OrderDate,
                    OrderStatus = orders.OrderStatus ?? string.Empty,
                };

                _context.Orders.Add(orderEntity);
                await _context.SaveChangesAsync();

                return "Record inserted successfully";
            }
            catch(Exception)
            {
                return "Error while inserting records";
            }
        }

        public async Task<string> UpdateOrderAsync(OrderDTO orders)
        {
            try
            {
                var existingOrders = await _context.Orders.Where(o => o.Id == orders.Id).FirstOrDefaultAsync();
                existingOrders.CustomerName = orders.CustomerName;
                existingOrders.CustomerEmail = orders.CustomerEmail;
                existingOrders.Quantity = orders.Quantity;
                existingOrders.TotalAmount = orders.TotalAmount;
                existingOrders.OrderStatus = orders.OrderStatus;
                _context.Orders.Update(existingOrders);
                await _context.SaveChangesAsync();

                return "Order update successfully";
            }
            catch(Exception ex)
            {
                return "Order not updated"+" "+ex;
            }

        }

        public async Task<bool> DeleteOrderAsync(int id)
        {
            var order = await _context.Orders.Where(o => o.Id == id).FirstOrDefaultAsync();
            if(order == null)
            {
                return false;
            }
            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
