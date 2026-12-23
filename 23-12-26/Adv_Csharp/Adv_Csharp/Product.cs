using System;
using System.Collections.Generic;
using System.Linq;

namespace Adv_Csharp
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Category { get; set; } = "";
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }

    public class ProductInventoryLinq
    {
        public void Run()
        {
            Console.WriteLine("=== Exercise 1: Product Inventory using LINQ ===");

            List<Product> products = new List<Product>
            {
                new Product { Id = 101, Name = "Laptop", Category = "Electronics", Price = 55000, Quantity = 10 },
                new Product { Id = 102, Name = "Mouse", Category = "Accessories", Price = 800, Quantity = 20 },
                new Product { Id = 103, Name = "Keyboard", Category = "Accessories", Price = 1500, Quantity = 15 },
                new Product { Id = 104, Name = "Monitor", Category = "Electronics", Price = 12000, Quantity = 5 },
                new Product { Id = 105, Name = "Webcam", Category = "Accessories", Price = 3000, Quantity = 3 },
                new Product { Id = 106, Name = "Tablet", Category = "Electronics", Price = 25000, Quantity = 8 }
            };

            // 1. Display products priced above 5000
            Console.WriteLine("\n1. Products priced above 5000:");
            var above5000 = products.Where(p => p.Price > 5000);
            foreach (var p in above5000)
                Console.WriteLine($"   {p.Name} - ₹{p.Price}");

            // 2. Display only product names using Select()
            var names = products.Select(p => p.Name);
            Console.WriteLine("\n2. Product Names: " + string.Join(", ", names));

            // 3. Sort products by price in descending order
            Console.WriteLine("\n3. Sorted by Price (Descending):");
            var sortedDesc = products.OrderByDescending(p => p.Price);
            foreach (var p in sortedDesc)
                Console.WriteLine($"   {p.Name} - ₹{p.Price}");

            // 4. Display the three most expensive products
            Console.WriteLine("\n4. Top 3 Most Expensive Products:");
            var top3 = products.OrderByDescending(p => p.Price).Take(3);
            foreach (var p in top3)
                Console.WriteLine($"   {p.Name} - ₹{p.Price}");

            // 5. Group products by category
            Console.WriteLine("\n5. Grouped by Category:");
            var groups = products.GroupBy(p => p.Category);
            foreach (var group in groups)
            {
                Console.WriteLine($"   Category: {group.Key}");
                foreach (var p in group)
                    Console.WriteLine($"      - {p.Name} (₹{p.Price})");
            }

            // 6. Calculate the average product price
            Console.WriteLine($"\n6. Average Product Price: ₹{products.Average(p => p.Price):F2}");

            // 7. Calculate the total inventory value
            decimal totalValue = products.Sum(p => p.Price * p.Quantity);
            Console.WriteLine($"7. Total Inventory Value: ₹{totalValue}");

            // 8. Display products with quantity below 5
            Console.WriteLine("\n8. Products with quantity below 5:");
            var lowStock = products.Where(p => p.Quantity < 5);
            foreach (var p in lowStock)
                Console.WriteLine($"   {p.Name} - Qty: {p.Quantity}");

            Console.WriteLine();
        }
    }
}