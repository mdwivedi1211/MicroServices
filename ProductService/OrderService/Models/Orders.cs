namespace OrderService.Models
{
    public class Orders
    {
        public int Id { get; set; }

        public int ProductId { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        public string CustomerEmail { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public decimal TotalAmount { get; set; }

        public string OrderStatus { get; set; } = "Pending";

        public DateTime OrderDate { get; set; } = DateTime.UtcNow;

        public bool IsActive { get; set; } = true;
    }
}
