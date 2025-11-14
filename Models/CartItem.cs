namespace WebApplication3.Models
{
    public class CartItem
    {
        public int Id { get; set; }

        // For now we'll just use a simple string user id
        public string UserId { get; set; } = "demo-user";

        public int ProductId { get; set; }
        public int Quantity { get; set; }

        // Navigation
        public Product Product { get; set; } = null!;
    }
}