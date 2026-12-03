namespace OrderService.DTO
{
    public class OrderDTO
    {
        public int Id { get; set; }

        public int ProductId { get; set; }

        public string? CustomerName { get; set; } 

        public string? CustomerEmail { get; set; }

        public int Quantity { get; set; }

        public decimal TotalAmount { get; set; }

        public string? OrderStatus { get; set; } 

        public DateTime OrderDate { get; set; } = DateTime.UtcNow;

        public bool IsActive { get; set; } = true;
    }
}
