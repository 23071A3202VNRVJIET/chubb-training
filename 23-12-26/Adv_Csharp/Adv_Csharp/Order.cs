using System;

namespace Adv_Csharp
{
    // 3. Custom exception
    public class InsufficientStockException : Exception
    {
        public InsufficientStockException(string message) : base(message) { }
    }

    public class StockProduct
    {
        public int AvailableStock { get; private set; } = 20;

        public void Purchase(int quantity)
        {
            // 2. Reject zero or negative quantity
            if (quantity <= 0)
            {
                throw new ArgumentException("Quantity must be greater than zero.");
            }

            // 4. Throw custom exception if quantity exceeds available stock
            if (quantity > AvailableStock)
            {
                throw new InsufficientStockException($"Requested {quantity} units, but only {AvailableStock} available.");
            }

            // 5. Reduce stock on success
            AvailableStock -= quantity;
            Console.WriteLine($"   Order successful! Purchased {quantity} unit(s). Remaining stock: {AvailableStock}");
        }
    }

    public class OrderProcessingDemo
    {
        public void Run()
        {
            Console.WriteLine("=== Exercise 7: Order Processing using Exception Handling ===");

            StockProduct product = new StockProduct();

            // Automated tests with the requested values: 5, -2, 50, 0
            string[] testInputs = { "5", "-2", "50", "0" };

            Console.WriteLine("Running test cases (5, -2, 50, 0):");
            foreach (string input in testInputs)
            {
                ProcessInput(product, input);
            }

            // Optional interactive user input
            Console.Write("\nEnter a quantity to purchase: ");
            string? userInput = Console.ReadLine();
            ProcessInput(product, userInput ?? "");

            Console.WriteLine();
        }

        private void ProcessInput(StockProduct product, string input)
        {
            Console.WriteLine($"\nProcessing input: '{input}'");
            try
            {
                // 1. Triggers FormatException if input is not a valid integer
                int quantity = int.Parse(input);
                product.Purchase(quantity);
            }
            catch (FormatException)
            {
                Console.WriteLine("   [Error] Invalid input. Please enter a valid numeric quantity.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"   [Error] {ex.Message}");
            }
            catch (InsufficientStockException ex)
            {
                Console.WriteLine($"   [Error] {ex.Message}");
            }
            finally
            {
                // 6. Always executes
                Console.WriteLine("   Order processing completed");
            }
        }
    }
}