using Azure.Core;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.SqlServer.Query.Internal;
using OrderService.DTO;
using OrderService.Models;
using OrderService.Repositories;

namespace OrderService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderRepository _orderRepository;
        public OrdersController(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        [HttpGet("GetAllOrders")]
        public async Task<ActionResult<IEnumerable<Orders>>> GetAllOrders()
        {
            var orders = await _orderRepository.GetOrdersAsync();
            return Ok(orders);
        }

        [HttpGet("GetOrderById")]
        public async Task<ActionResult<Orders>> GetOrderById(int id)
        {
            var order = await _orderRepository.GetOrderByIdAsync(id);
            return Ok(order);
        }

        [HttpPost("SaveAndUpdateOrders")]
        public async Task<ActionResult<int>> SaveOrders(OrderDTO order)
        {
            if(order.Id == 0)
            {
                var result = await _orderRepository.CreateOrderAsync(order);
                return Ok(result);
            }
            else
            {
                var result = await _orderRepository.UpdateOrderAsync(order);
                return Ok(result);
            }
        }

        [HttpDelete("DeleteOrders")]
        public async Task<ActionResult<bool>> DeleteOrders(int id)
        {
            var result = await _orderRepository.DeleteOrderAsync(id);
            return Ok(result);
        }
    }
}
