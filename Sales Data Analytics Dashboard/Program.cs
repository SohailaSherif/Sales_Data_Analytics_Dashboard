using System.Linq;
namespace Sales_Data_Analytics_Dashboard
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--------------------------------");
            Console.WriteLine("| Sales Data Analytics Dashboard |");
            Console.WriteLine("--------------------------------");
            Console.WriteLine("\n Overall Sales Report");
            Console.WriteLine("------------------------");
            Console.WriteLine($"Total Sales: {CustomerPurchaseAnalytics.Report().Count()}");
            Console.WriteLine($"Total Revenue: {CustomerPurchaseAnalytics.Report().Sum(r => r.TotalSale)}");
            Console.WriteLine($"Average Sale Amount: {CustomerPurchaseAnalytics.Report().Average(r => r.TotalSale)}");
            Console.WriteLine("========================================");
            Console.WriteLine("Revenue by Category");
            Console.WriteLine("-------------------");
            var revenueByCategory = CustomerPurchaseAnalytics.Report()
            .GroupBy(r => r.CategoryName)
            .Select(g => new
            {
                CategoryName = g.Key,
                TotalRevenue = g.Sum(r => r.TotalSale)
            }).OrderByDescending(r => r.TotalRevenue);
            foreach (var category in revenueByCategory)
            {
                Console.WriteLine($"Category: {category.CategoryName}, Total Revenue: {category.TotalRevenue}");
            }
            Console.WriteLine("========================================");
            Console.WriteLine("Top Selling Products");
            Console.WriteLine("--------------------");
            var topSellingProducts = CustomerPurchaseAnalytics.Report()
                .GroupBy(r => r.ProductName)
                .Select(g => new
                {
                    ProductName = g.Key,
                    TotalSales = g.Sum(r => r.TotalSale)
                })
                .OrderByDescending(r => r.TotalSales)
                .Take(5);

            foreach (var product in topSellingProducts)
            {
                Console.WriteLine($"Product: {product.ProductName}, Total Sales: {product.TotalSales}");
            }
            Console.WriteLine("========================================");
            Console.WriteLine("Revenue By Customer");
            Console.WriteLine("-------------------");
            var revenueByCustomer = CustomerPurchaseAnalytics.Report()
                .GroupBy(r => r.CustomerName)
                .Select(g => new
                {
                    CustomerName = g.Key,
                    TotalRevenue = g.Sum(r => r.TotalSale)
                }).OrderByDescending(r => r.TotalRevenue);

            foreach (var customer in revenueByCustomer)
            {
                Console.WriteLine($"Customer: {customer.CustomerName}, Total Revenue: {customer.TotalRevenue}");
            }
            Console.WriteLine("========================================");
            Console.WriteLine("Customer Without Purchases");
            Console.WriteLine("--------------------------");
            var customersWithoutPurchases = CustomerPurchaseAnalytics.GetCustomersWithNoSales();
            foreach (var customer in customersWithoutPurchases)
            {
                Console.WriteLine($"Customer: {customer.Name}, Email: {customer.Email}");
            }

            Console.WriteLine("========================================");
            Console.WriteLine("Sales Page1");
            Console.WriteLine("------------");
            var salesPage1 = CustomerPurchaseAnalytics.Report()
                .OrderByDescending(s => s.SaleDate)
                .ThenBy(s => s.Id)
                .Take(5);
            foreach (var sale in salesPage1)
            {
                Console.WriteLine($"Customer: {sale.CustomerName}, Product: {sale.ProductName}, Category: {sale.CategoryName}, Quantity: {sale.Quantity}, Total Sale: {sale.TotalSale}, Sale Date: {sale.SaleDate}");
            }
            //CustomerPurchaseAnalytics.T1();
            //CustomerPurchaseAnalytics.T2();
            //CustomerPurchaseAnalytics.T3();
            //CustomerPurchaseAnalytics.T4();
            //CustomerPurchaseAnalytics.Page();
            //CustomerPurchaseAnalytics.T5();
            //CustomerPurchaseAnalytics.T6();
            //CustomerPurchaseAnalytics.T7();
            //CustomerPurchaseAnalytics.T8();
        }
    }
}
