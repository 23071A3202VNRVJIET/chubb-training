using System;
using System.Collections.Generic;

namespace ConsoleApp1
{
    internal class ProductPrices
    {
        public void Run()
        {
            Console.WriteLine("=== Exercise 2: Product Prices ===");

            Dictionary<string, int> products = new Dictionary<string, int>
            {
                { "Laptop", 55000 },
                { "Mouse", 800 },
                { "Keyboard", 1500 },
                { "Monitor", 12000 },
                { "Headphones", 2500 }
            };

            // 1. Add "Webcam" with a price of 3000
            products.Add("Webcam", 3000);

            // 2. Update the Laptop price to 52000
            products["Laptop"] = 52000;

            // 3. Remove Mouse
            products.Remove("Mouse");

            // 4. Display the price of Monitor
            Console.WriteLine($"Price of Monitor: {products["Monitor"]}");

            // 5. Check whether "Printer" exists
            bool hasPrinter = products.ContainsKey("Printer");
            Console.WriteLine($"Does 'Printer' exist? {hasPrinter}");

            // 6. Attempt to add another Keyboard using TryAdd()
            bool addedKeyboard = products.TryAdd("Keyboard", 2000);
            Console.WriteLine($"Was duplicate 'Keyboard' added? {addedKeyboard}");

            // 7. Retrieve the price of Printer using TryGetValue()
            if (products.TryGetValue("Printer", out int printerPrice))
            {
                Console.WriteLine($"Price of Printer: {printerPrice}");
            }
            else
            {
                Console.WriteLine("Printer not found in the dictionary.");
            }

            // 8. Display all products and prices
            Console.WriteLine("All Products:");
            foreach (KeyValuePair<string, int> item in products)
            {
                Console.WriteLine($"{item.Key}: {item.Value}");
            }

            // 9. Display the total number of products
            Console.WriteLine($"Total Products: {products.Count}");
            Console.WriteLine();
        }
    }
}