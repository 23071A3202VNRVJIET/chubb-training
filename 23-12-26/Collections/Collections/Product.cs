using System;
using System.Collections.Generic;

namespace Collections_ex
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }

        public Product(int id, string name, decimal price, int quantity)
        {
            Id = id;
            Name = name;
            Price = price;
            Quantity = quantity;
        }
    }

    public class InventoryManagement
    {
        private List<Product> products = new List<Product>
        {
            new Product(101, "Laptop", 55000, 10),
            new Product(102, "Mouse", 800, 25),
            new Product(103, "Keyboard", 1500, 15),
            new Product(104, "Monitor", 12000, 3),
            new Product(105, "Webcam", 3000, 2)
        };

        public void Run()
        {
            Console.WriteLine("=== Exercise 1: Inventory Management ===");

            // 1. Add a new product (ensuring unique ID)
            AddProduct(new Product(106, "Headphones", 2500, 8));
            AddProduct(new Product(101, "Duplicate Laptop", 50000, 1)); // Test duplicate

            // 2. Search for a product by ID
            Product found = FindById(103);
            Console.WriteLine(found != null
                ? $"Found Product: {found.Id} - {found.Name}, Price: {found.Price}, Qty: {found.Quantity}"
                : "Product ID 103 not found.");

            // 3. Update the quantity of a product
            UpdateQuantity(104, 7);
            UpdateQuantity(999, 5); // Test missing ID

            // 4. Remove a product by ID
            RemoveProduct(102);
            RemoveProduct(888); // Test missing ID

            // 5. Display products with quantity below 5
            Console.WriteLine("\nProducts with quantity below 5:");
            bool anyLow = false;
            foreach (Product p in products)
            {
                if (p.Quantity < 5)
                {
                    Console.WriteLine($"  ID: {p.Id}, Name: {p.Name}, Qty: {p.Quantity}");
                    anyLow = true;
                }
            }
            if (!anyLow) Console.WriteLine("  None");

            // 6. Calculate total inventory value (Price * Quantity)
            decimal totalValue = 0;
            foreach (Product p in products)
            {
                totalValue += p.Price * p.Quantity;
            }
            Console.WriteLine($"\nTotal Inventory Value: {totalValue}");

            // 7. Display the most expensive product
            if (products.Count > 0)
            {
                Product mostExpensive = products[0];
                foreach (Product p in products)
                {
                    if (p.Price > mostExpensive.Price)
                    {
                        mostExpensive = p;
                    }
                }
                Console.WriteLine($"Most Expensive Product: {mostExpensive.Name} (Price: {mostExpensive.Price})");
            }
            Console.WriteLine();
        }

        private Product FindById(int id)
        {
            foreach (Product p in products)
            {
                if (p.Id == id) return p;
            }
            return null;
        }

        private void AddProduct(Product newProduct)
        {
            if (FindById(newProduct.Id) != null)
            {
                Console.WriteLine($"Cannot add '{newProduct.Name}': Product ID {newProduct.Id} already exists.");
                return;
            }
            products.Add(newProduct);
            Console.WriteLine($"Added product: {newProduct.Id} - {newProduct.Name}");
        }

        private void UpdateQuantity(int id, int newQty)
        {
            Product p = FindById(id);
            if (p == null)
            {
                Console.WriteLine($"Cannot update: Product ID {id} not found.");
                return;
            }
            p.Quantity = newQty;
            Console.WriteLine($"Updated quantity for '{p.Name}' (ID {id}) to {newQty}.");
        }

        private void RemoveProduct(int id)
        {
            Product p = FindById(id);
            if (p == null)
            {
                Console.WriteLine($"Cannot remove: Product ID {id} not found.");
                return;
            }
            products.Remove(p);
            Console.WriteLine($"Removed product: {p.Name} (ID {id}).");
        }
    }
}