using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using static Sales_Data_Analytics_Dashboard.Models;

namespace Sales_Data_Analytics_Dashboard
{
    public static class CustomerPurchaseAnalytics
    {
        public static void T1()
        {

            var numbers = new List<int> { 1, 2, 3, 4 };

            var deferred = numbers.Where(n => n > 2);
            var immediate = numbers.Where(n => n > 2).ToList();

            numbers.Add(10);
            foreach (var num in deferred)
            {
                Console.WriteLine($"Deferred: {num}");
            }
            foreach (var num in immediate)
            {
                Console.WriteLine($"Immediate: {num}");
            }
        }
        public static void T2()
        {
            var (customers, categories, products, sales) = SeedData.Create();
            var LargestPurchaseByCustomer = sales.Where(s => s.Quantity >= 3).ToList();
            var count = LargestPurchaseByCustomer.Count();
            var result = LargestPurchaseByCustomer.Sum(s => s.Quantity);
            Console.WriteLine(count);
            Console.WriteLine(result);
            var FilterCustomers = sales.Any(s => s.CustomerId == 1);
            Console.WriteLine(FilterCustomers);

            var ValidPrice = products.All(p => p.Price > 0);
            Console.WriteLine(ValidPrice);

            var FindCustomerById = sales.Where(s => s.CustomerId == 7).ToList();
            Console.WriteLine(FindCustomerById.Count);

            object[] mixed = { 10, "Laptop", 3.5, "Coffee", 7, 'x' };
            var numbersOnly = mixed.OfType<int>().ToList();
            Console.WriteLine("Numbers Only:" + string.Join(", ", numbersOnly));
        }
        public static void T3()
        {
            var (customers, categories, products, sales) = SeedData.Create();
            var report = sales.Select(s => new { s.Id, s.CustomerId, Total = products
                .Where(p => p.Id == s.ProductId)
                .Select(p => p.Price * s.Quantity) });

            var SelecteMany = customers.SelectMany(c => sales
            .Where(s => s.CustomerId == c.Id)
            .SelectMany(s => products
            .Where(p => p.Id == s.ProductId)
            .Select(p => new { c.Name, products = p.Name, s.Quantity, Total = p.Price * s.Quantity }))).ToList();
            //Console.WriteLine("Selected Many:");
            //foreach (var item in SelecteMany)
            //{
            //    Console.WriteLine($"Customer: {item.Name}, Product : {item.products}, Quantity: {item.Quantity}, Total: {item.Total}");
            //}

            var OrderdSales = sales
                .OrderBy(s => s.SaleDate)
                .ThenBy(s => s.Quantity).ToList();

            var productMap = products.ToDictionary(p => p.Id);
            var TopProducts = sales
                .GroupBy(s => s.ProductId)
                .Select(g => new
                {
                    ProductName = productMap[g.Key].Name,
                    TotalQuantity = g.Sum(s => s.Quantity),
                    TotalRevenue = g.Sum(s => s.Quantity * productMap[s.ProductId].Price)
                })
                .OrderByDescending(x => x.TotalQuantity)
                .Take(3)
                .ToList();

            foreach (var item in TopProducts)
            {
                Console.WriteLine($"Product: {item.ProductName}, Total Quantity: {item.TotalQuantity}, Revenue: {item.TotalRevenue}");
            }

        }

        public static void T4()
        {
            var (customers, categories, products, sales) = SeedData.Create();
            Console.WriteLine("First Sale:" + products.First(p => p.Id == sales.First().ProductId).Name);
            var MissingSales = sales.FirstOrDefault(s => s.Id == 24);

            var ListOfSales = sales.ToList();
            var ArrayOfProducts = products.ToArray();
            var DictionaryOfCategories = categories.ToDictionary(c => c.Id, c => c.Name);
            var HashSetOfCustomers = customers.Select(c => c.Id).ToHashSet();
            var ILookupOfSalesByCustomer = sales.ToLookup(s => s.CustomerId);
            try
            {
                sales.ToDictionary(s => s.Id);

            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine("Duplicate key error: " + ex.Message);
            }
            Console.WriteLine("Lookup with missing key (no error): " + ILookupOfSalesByCustomer[0].Count());
        }
        public static void Page()
        {
            var (customers, categories, products, sales) = SeedData.Create();
            int pageSize = 5;
            int pageNumber = 1;
            var pagedSales = sales
                .OrderBy(s => s.SaleDate)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();
            Console.WriteLine($"Page {pageNumber} of Sales:");
            foreach (var sale in pagedSales)
            {
                var productName = products.First(p => p.Id == sale.ProductId).Name;
                Console.WriteLine($"Sale Id: {sale.Id}, Product: {productName}, Quantity: {sale.Quantity} ,Sale Date: {sale.SaleDate.ToShortDateString()}");
            }
        }
        public static void T5()
        {
            var (customers, categories, products, sales) = SeedData.Create();
            var productMap = products.ToDictionary(p => p.Id);
            var GroupSalesByCategory = sales
                .GroupBy(s => productMap[s.ProductId].CategoryId)
                .Select(g => new
                {
                    CategoryName = categories.First(c => c.Id == g.Key).Name,
                    TotalQuantity = g.Sum(s => s.Quantity),
                    TotalRevenue = g.Sum(s => s.Quantity * productMap[s.ProductId].Price)
                })
                .OrderByDescending(x => x.TotalRevenue)
                .ToList();
            Console.WriteLine("Sales by Category:");
            foreach (var item in GroupSalesByCategory)
            {
                Console.WriteLine($"Category: {item.CategoryName}, Total Quantity: {item.TotalQuantity}, Total Revenue: {item.TotalRevenue}");
            }

            var GroupSalesByCustomerPerYear = sales
                .GroupBy(s => new { s.CustomerId, Year = s.SaleDate.Year })
                .Select(g => new
                {
                    CustomerName = customers.First(c => c.Id == g.Key.CustomerId).Name,
                    Year = g.Key.Year,
                    TotalQuantity = g.Sum(s => s.Quantity),
                    TotalRevenue = g.Sum(s => s.Quantity * productMap[s.ProductId].Price),
                    TotalSales = g.Count()
                })
                .OrderBy(x => x.CustomerName)
                .ThenBy(x => x.Year)
                .ToList();
            Console.WriteLine("Sales by Customer and Year:");
            foreach (var item in GroupSalesByCustomerPerYear)
            {
                Console.WriteLine($"Customer: {item.CustomerName}, Year: {item.Year}, Total Quantity: {item.TotalQuantity}, Total Sales: {item.TotalSales}, Total Revenue: {item.TotalRevenue}");
            }

            var LookupSalesByCustomer = sales.ToLookup(s => s.CustomerId);
            //Console.WriteLine("Lookup by Customer:");
            //foreach (var group in LookupSalesByCustomer)
            //{
            //    Console.WriteLine($"Customer: {customers.First(c => c.Id == group.Key).Name}, Sales: {group.Count()}");
            //}
        }
        public static void T6()
        {
            var (customers, categories, products, sales) = SeedData.Create();
            var JoinSalesWithCustomer = from sale in sales
                                        join customer in customers on sale.CustomerId equals customer.Id
                                        select new
                                        {
                                            CustomerName = customer.Name,
                                            ProductName = products.First(p => p.Id == sale.ProductId).Name,
                                            sale.Quantity,
                                            sale.SaleDate
                                        };
            foreach (var item in JoinSalesWithCustomer)
            {
                Console.WriteLine($"Customer: {item.CustomerName}, Product: {item.ProductName}, Quantity: {item.Quantity}, Sale Date: {item.SaleDate.ToShortDateString()}");
            }

            var JoinSalesWithProduct = from sale in sales
                                       join product in products on sale.ProductId equals product.Id
                                       select new
                                       {
                                           ProductName = product.Name,
                                           sale.Quantity,
                                           sale.SaleDate
                                       };
            foreach (var item in JoinSalesWithProduct)
            {
                Console.WriteLine($"Product: {item.ProductName}, Quantity: {item.Quantity}, Sale Date: {item.SaleDate.ToShortDateString()}");
            }

            var FullReport = from sale in sales
                             join customer in customers on sale.CustomerId equals customer.Id
                             join product in products on sale.ProductId equals product.Id
                             join category in categories on product.CategoryId equals category.Id
                             select new
                             {
                                 sale.Id,
                                 CustomerName = customer.Name,
                                 ProductName = product.Name,
                                 CategoryName = category.Name,
                                 Quantity = sale.Quantity,
                                 TotalSale = sale.Quantity * product.Price,
                                 sale.SaleDate
                             };
            foreach (var item in FullReport)
            {
                Console.WriteLine($"Customer: {item.CustomerName}, Product: {item.ProductName}, Category: {item.CategoryName}, Quantity: {item.Quantity}, Total Sale: {item.TotalSale}, Sale Date: {item.SaleDate.ToShortDateString()}");
            }

            var GroupJoinCustomerWithSales = customers.GroupJoin(sales, c => c.Id, s => s.CustomerId, (customer, customerSales) => new
            {
                CustomerName = customer.Name,
                Sales = customerSales.Select(sale => new
                {
                    ProductName = products.First(p => p.Id == sale.ProductId).Name,
                    sale.Quantity,
                    sale.SaleDate
                })
            });
            Console.WriteLine("\n Group Join:");
            foreach (var item in GroupJoinCustomerWithSales)
            {
                Console.WriteLine($"Customer: {item.CustomerName}, Sales Count: {item.Sales.Count()}");
                foreach (var sale in item.Sales)
                {
                    Console.WriteLine($"  Product: {sale.ProductName}, Quantity: {sale.Quantity}, Sale Date: {sale.SaleDate.ToShortDateString()}");
                }
            }

            var LeftJoin = from customer in customers
                           join sale in sales on customer.Id equals sale.CustomerId into customerSales
                           from sale in customerSales.DefaultIfEmpty()
                           select new
                           {
                               CustomerName = customer.Name,
                               ProductName = sale != null ? products.First(p => p.Id == sale.ProductId).Name : "No Sale",
                               Quantity = sale != null ? sale.Quantity : 0,
                               SaleDate = sale != null ? sale.SaleDate.ToShortDateString() : "N/A"
                           };
            //Console.WriteLine("\n Left Join:");
            //foreach (var item in LeftJoin)
            //{
            //    Console.WriteLine($"Customer: {item.CustomerName}, Product: {item.ProductName}, Quantity: {item.Quantity}, Sale Date: {item.SaleDate}");
            //}

            var NoSalesCustomers = customers.Where(c => !sales.Any(s => s.CustomerId == c.Id)).ToList();
            //Console.WriteLine("\n Customers with No Sales:");
            //foreach (var customer in NoSalesCustomers)
            //{
            //    Console.WriteLine($"Customer: {customer.Name}");
            //}
        }
        public static void T7()
        {
            var (customers, categories, products, sales) = SeedData.Create();
            var TotalRevenueOrderValue = sales.Sum(s => s.Quantity * products.First(p => p.Id == s.ProductId).Price);
            Console.WriteLine(TotalRevenueOrderValue);
            var AverageRevenuePerSale = sales.Average(s => s.Quantity * products.First(p => p.Id == s.ProductId).Price);
            Console.WriteLine(AverageRevenuePerSale);
            var HighestSale = sales.MaxBy(s => s.Quantity);
            Console.WriteLine(HighestSale);
            var LowestSale = sales.MinBy(s => s.Quantity);
            Console.WriteLine(LowestSale);

            var MostExpensiveProduct = products.MaxBy(p => p.Price);
            Console.WriteLine(MostExpensiveProduct.Name);
            var LeastExpensiveProduct = products.MinBy(p => p.Price);
            Console.WriteLine(LeastExpensiveProduct.Name);
            var aggregateRevenue = sales.Aggregate(0, (total, sale) => total + sale.Quantity);
            Console.WriteLine(aggregateRevenue);

            var JanCustomerSales = sales.Where(s => s.SaleDate.Month == 1)
                .Select(s => s.CustomerId).Distinct().ToList();
            var FebCustomerSales = sales.Where(s => s.SaleDate.Month == 2)
                .Select(s => s.CustomerId).Distinct().ToList();
            var BothMonthsCustomerSales = JanCustomerSales.Intersect(FebCustomerSales).ToList();
            Console.WriteLine("================================================================");
            Console.WriteLine("Customers made purchases in both January and February.");
            foreach (var customerId in BothMonthsCustomerSales)
            {
                var customerName = customers.First(c => c.Id == customerId).Name;
                Console.WriteLine($"Customer:  {customerName}  ");
            }
            var EitherMonthCustomerSales = JanCustomerSales.Union(FebCustomerSales).ToList();
            Console.WriteLine("================================================================");
            Console.WriteLine("Customers made purchases in either January or February.");
            foreach (var customerId in EitherMonthCustomerSales)
            {
                var customerName = customers.First(c => c.Id == customerId).Name;
                Console.WriteLine($"Customer: {customerName} ");
            }
            var JanNotFebCustomerSales = JanCustomerSales.Except(FebCustomerSales).ToList();
            Console.WriteLine("================================================================");
            Console.WriteLine("Customers made purchases in January but not in February.");
            foreach (var customerId in JanNotFebCustomerSales)
            {
                var customerName = customers.First(c => c.Id == customerId).Name;
                Console.WriteLine($"Customer: {customerName} ");
            }
            var AllCustomerSales = JanCustomerSales.Concat(FebCustomerSales).ToList();
            Console.WriteLine("================================================================");
            Console.WriteLine("Customers made purchases in January and February with Repeated Purchases.");
            foreach (var customerId in AllCustomerSales)
            {
                var customerName = customers.First(c => c.Id == customerId).Name;
                Console.WriteLine($"Customer: {customerName} ");
            }

            var UniqueProduct = products.DistinctBy(p => p.Name).ToList();
            Console.WriteLine("================================================================");
            foreach (var product in UniqueProduct)
            {
                Console.WriteLine($"Unique Product: {product.Name}");
            }
        }
        //public static IEnumerable<int>WhereLike<T>(this IEnumerable<int> source, Func<int, bool> predicate)
        //{
        //    foreach (var item in source)
        //    {
        //        if (predicate(item))
        //        {
        //            yield return item;
        //        }
        //    }
        //}
        public static void T8()
        {
            var (customers, categories, products, sales) = SeedData.Create();
            var numbers = Enumerable.Range(1, 10);
            var evenNumbers = numbers.Where(n => n % 2 == 0).Select(n => n*n).ToList();
            foreach (var num in evenNumbers.Take(5))
            {
                Console.WriteLine($"Even Number Taken: {num}");
            }

            Func<Product, bool> getProduct = p => p.Price >1000m;
            Expression<Func<Product, bool>> getProductExpression = p => p.Price > 1000m;
            Console.WriteLine($"Func result: {getProduct(new Product { Price = 1500m })} | Expression body: {getProductExpression.Body}");

            bool HasMarchSales = sales.Any(s => s.SaleDate.Month == 3);
            Console.WriteLine($"Has March Sales: {HasMarchSales}");
            int HasMarchSales2 = sales.Count(s => s.SaleDate.Month == 3);
            Console.WriteLine($"Has March Sales (Alternative): {HasMarchSales2}");

            var UnnecessarySales = sales.Where(s => s.Quantity < 2);
            var cache = UnnecessarySales.ToList();
            Console.WriteLine($"Unnecessary Sales: {cache.Count}, Total: {cache.Sum(s => s.Quantity)}");
        }
        public static List<(int Id, string CustomerName, string ProductName, string CategoryName, int Quantity, decimal TotalSale, DateTime SaleDate)> Report()
        {
            var (customers, categories, products, sales) = SeedData.Create();

            var fullReport =
                from sale in sales
                join customer in customers on sale.CustomerId equals customer.Id
                join product in products on sale.ProductId equals product.Id
                join category in categories on product.CategoryId equals category.Id
                select (
                    sale.Id,
                    CustomerName: customer.Name,
                    ProductName: product.Name,
                    CategoryName: category.Name,
                    sale.Quantity,
                    TotalSale: sale.Quantity * product.Price,
                    sale.SaleDate
                );

            return fullReport.ToList();
        }
        public static List<Customer> GetCustomersWithNoSales()
        {
            var (customers, _, _, sales) = SeedData.Create();

            return customers
                .Where(c => !sales.Any(s => s.CustomerId == c.Id))
                .ToList();
        }
    }
}   

