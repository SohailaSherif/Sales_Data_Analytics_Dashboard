namespace Sales_Data_Analytics_Dashboard;

public class Models
{
    public record Customer
    {
        public int Id { get; init; }
        public string Name { get; init; } 
        public string Email { get; init; }
    }

    public record Product
    {
        public int Id { get; init; }
        public string Name { get; init; } 
        public int CategoryId { get; init; }
        public decimal Price { get; init; }
    }

    public record Category
    {
        public int Id { get; init; }
        public string Name { get; init; }
    }

    public record Sale
    {
        public int Id { get; init; }
        public int CustomerId { get; init; }
        public int ProductId { get; init; }
        public int Quantity { get; init; }
        public DateTime SaleDate { get; init; }
    }

}