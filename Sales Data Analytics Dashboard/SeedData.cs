using System;
using System.Collections.Generic;
using System.Text;
using static Sales_Data_Analytics_Dashboard.Models;


namespace Sales_Data_Analytics_Dashboard
{
    public static class SeedData
    {
        public static (
            List<Customer> Customers,
            List<Category> Categories,
            List<Product> Products,
            List<Sale> Sales) Create()
        {
            var categories = new List<Category>
        {
            new() { Id = 1, Name = "Electronics" },
            new() { Id = 2, Name = "Groceries" },
            new() { Id = 3, Name = "Home & Kitchen" },
            new() { Id = 4, Name = "Books" },
        };

            var products = new List<Product>
        {
            new() { Id = 1, Name = "Laptop", CategoryId = 1, Price = 25000m },
            new() { Id = 2, Name = "Smartphone", CategoryId = 1, Price = 15000m },
            new() { Id = 3, Name = "Headphones", CategoryId = 1, Price = 2000m },
            new() { Id = 4, Name = "Coffee", CategoryId = 2, Price = 250m },
            new() { Id = 5, Name = "Olive Oil", CategoryId = 2, Price = 600m },
            new() { Id = 6, Name = "Desk Lamp", CategoryId = 3, Price = 900m },
            new() { Id = 7, Name = "Notebook", CategoryId = 4, Price = 80m },
            new() { Id = 8, Name = "Novel", CategoryId = 4, Price = 350m },
            new() { Id = 9, Name = "Blender", CategoryId = 3, Price = 1800m },
            new() { Id = 10, Name = "Monitor", CategoryId = 1, Price = 7000m },
        };

            var customers = new List<Customer>
        {
            new() { Id = 1, Name = "Ahmed Ali", Email = "ahmed.ali@example.com" },
            new() { Id = 2, Name = "Mona Hassan", Email = "mona.hassan@example.com" },
            new() { Id = 3, Name = "Sara Ibrahim", Email = "sara.ibrahim@example.com" },
            new() { Id = 4, Name = "Omar Khaled", Email = "omar.khaled@example.com" },
            new() { Id = 5, Name = "Nour Adel", Email = "nour.adel@example.com" },
            new() { Id = 6, Name = "Youssef Samir", Email = "youssef.samir@example.com" },
            new() { Id = 7, Name = "Salma Tarek", Email = "salma.tarek@example.com" },
            new() { Id = 8, Name = "Karim Mostafa", Email = "karim.mostafa@example.com" },
        };

            // 23 sales. Sara (Id 3) and Salma (Id 7) have no sales,
            // so the customer report must still show them with 0 / 0.
            var sales = new List<Sale>
        {
            new() { Id = 1, CustomerId = 1, ProductId = 1, Quantity = 1, SaleDate = new DateTime(2026, 1, 3) },
            new() { Id = 2, CustomerId = 2, ProductId = 4, Quantity = 4, SaleDate = new DateTime(2026, 1, 5) },
            new() { Id = 3, CustomerId = 4, ProductId = 10, Quantity = 1, SaleDate = new DateTime(2026, 1, 7) },
            new() { Id = 4, CustomerId = 5, ProductId = 4, Quantity = 2, SaleDate = new DateTime(2026, 1, 9) },
            new() { Id = 5, CustomerId = 6, ProductId = 2, Quantity = 1, SaleDate = new DateTime(2026, 1, 12) },
            new() { Id = 6, CustomerId = 8, ProductId = 1, Quantity = 1, SaleDate = new DateTime(2026, 1, 15) },
            new() { Id = 7, CustomerId = 1, ProductId = 3, Quantity = 3, SaleDate = new DateTime(2026, 1, 18) },
            new() { Id = 8, CustomerId = 4, ProductId = 6, Quantity = 2, SaleDate = new DateTime(2026, 1, 20) },
            new() { Id = 9, CustomerId = 5, ProductId = 5, Quantity = 1, SaleDate = new DateTime(2026, 1, 22) },
            new() { Id = 10, CustomerId = 6, ProductId = 3, Quantity = 1, SaleDate = new DateTime(2026, 1, 25) },
            new() { Id = 11, CustomerId = 8, ProductId = 10, Quantity = 2, SaleDate = new DateTime(2026, 1, 28) },
            new() { Id = 12, CustomerId = 4, ProductId = 7, Quantity = 10, SaleDate = new DateTime(2026, 2, 1) },
            new() { Id = 13, CustomerId = 5, ProductId = 8, Quantity = 1, SaleDate = new DateTime(2026, 2, 3) },
            new() { Id = 14, CustomerId = 6, ProductId = 4, Quantity = 3, SaleDate = new DateTime(2026, 2, 6) },
            new() { Id = 15, CustomerId = 8, ProductId = 6, Quantity = 1, SaleDate = new DateTime(2026, 2, 9) },
            new() { Id = 16, CustomerId = 4, ProductId = 8, Quantity = 2, SaleDate = new DateTime(2026, 2, 12) },
            new() { Id = 17, CustomerId = 6, ProductId = 5, Quantity = 2, SaleDate = new DateTime(2026, 2, 15) },
            new() { Id = 18, CustomerId = 8, ProductId = 9, Quantity = 2, SaleDate = new DateTime(2026, 2, 18) },
            new() { Id = 19, CustomerId = 4, ProductId = 9, Quantity = 1, SaleDate = new DateTime(2026, 2, 21) },
            new() { Id = 20, CustomerId = 6, ProductId = 7, Quantity = 5, SaleDate = new DateTime(2026, 2, 24) },
            new() { Id = 21, CustomerId = 8, ProductId = 2, Quantity = 1, SaleDate = new DateTime(2026, 2, 26) },
            new() { Id = 22, CustomerId = 6, ProductId = 8, Quantity = 1, SaleDate = new DateTime(2026, 2, 28) },
            new() { Id = 23, CustomerId = 8, ProductId = 4, Quantity = 1, SaleDate = new DateTime(2026, 3, 2) },
        };

            return (customers, categories, products, sales);
        }
    }

}
