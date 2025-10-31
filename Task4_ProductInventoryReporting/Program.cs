using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task4_ProductInventoryReporting
{
    class Program
    {
        static void Main()
        {
            List<Product> products = new List<Product>
            {
                new Product { Id = 1, Name = "Laptop", Category = "Electronics", Price = 75000, Quantity = 3 },
                new Product { Id = 2, Name = "T-Shirt", Category = "Clothing", Price = 800, Quantity = 10 },
                new Product { Id = 3, Name = "Rice Bag", Category = "Groceries", Price = 1200, Quantity = 2 },
                new Product { Id = 4, Name = "Smartphone", Category = "Electronics", Price = 55000, Quantity = 5 },
                new Product { Id = 5, Name = "Jeans", Category = "Clothing", Price = 1500, Quantity = 4 },
                new Product { Id = 6, Name = "Milk", Category = "Groceries", Price = 60, Quantity = 20 },
                new Product { Id = 7, Name = "Headphones", Category = "Electronics", Price = 3000, Quantity = 1 },
                new Product { Id = 8, Name = "Bread", Category = "Groceries", Price = 40, Quantity = 15 },
                new Product { Id = 9, Name = "Jacket", Category = "Clothing", Price = 2500, Quantity = 2 },
                new Product { Id = 10, Name = "Charger", Category = "Electronics", Price = 1200, Quantity = 6 }
            };

            List<Customer> customers = new List<Customer>
            {
                new Customer { Id = 1, Name = "Alice", Email = "alice@example.com" },
                new Customer { Id = 2, Name = "Bob", Email = "bob@example.com" },
                new Customer { Id = 3, Name = "Charlie", Email = "charlie@example.com" },
                new Customer { Id = 4, Name = "Diana", Email = "diana@example.com" },
                new Customer { Id = 5, Name = "Ethan", Email = "ethan@example.com" }
            };

            List<(string Category, decimal Discount)> discounts = new List<(string, decimal)>
            {
                ("Electronics", 0.10m),
                ("Clothing", 0.15m),
                ("Groceries", 0.05m)
            };

            Console.WriteLine("\n--- Products with Quantity < 5 ---");
            var lowStock = products.Where(p => p.Quantity < 5);
            foreach (var p in lowStock)
                Console.WriteLine($"{p.Name} ({p.Category}) - Qty: {p.Quantity}");

            Console.WriteLine("\n--- Products Sorted by Category then Price ---");
            var sorted = products.OrderBy(p => p.Category).ThenBy(p => p.Price);
            foreach (var p in sorted)
                Console.WriteLine($"{p.Category,-12} ₹{p.Price,-8} {p.Name}");

            Console.WriteLine("\n--- Total Stock Value by Category ---");
            var grouped = products
                .GroupBy(p => p.Category)
                .Select(g => new
                {
                    Category = g.Key,
                    TotalValue = g.Sum(p => p.Price * p.Quantity)
                });
            foreach (var g in grouped)
                Console.WriteLine($"{g.Category,-12} ₹{g.TotalValue}");

            Console.WriteLine("\n--- Most and Least Expensive Products by Category ---");
            var extremes = products
                .GroupBy(p => p.Category)
                .Select(g => new
                {
                    Category = g.Key,
                    MostExpensive = g.OrderByDescending(p => p.Price).First(),
                    Cheapest = g.OrderBy(p => p.Price).First()
                });
            foreach (var e in extremes)
            {
                Console.WriteLine($"{e.Category}");
                Console.WriteLine($"  Most Expensive: {e.MostExpensive.Name} - ₹{e.MostExpensive.Price}");
                Console.WriteLine($"  Cheapest:       {e.Cheapest.Name} - ₹{e.Cheapest.Price}");
            }

            Console.WriteLine("\n--- Products with Discounted Prices ---");
            var discounted = products
                .Join(discounts,
                      p => p.Category,
                      d => d.Category,
                      (p, d) => new
                      {
                          p.Name,
                          p.Category,
                          OriginalPrice = p.Price,
                          DiscountedPrice = p.Price * (1 - d.Discount)
                      });
            foreach (var item in discounted)
                Console.WriteLine($"{item.Name,-12} {item.Category,-12} ₹{item.OriginalPrice,-8} → ₹{item.DiscountedPrice:F2}");

            Console.WriteLine("\n--- Customers ---");
            foreach (var c in customers)
                Console.WriteLine($"{c.Id}. {c.Name} - {c.Email}");
        }
    }
}
