using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    internal class Inventory
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; } = "";

        private int availableQuantity;

        // Read-only from outside the class
        public int AvailableQuantity
        {
            get { return availableQuantity; }
        }

        public Inventory(int itemId, string itemName, int initialQuantity = 0)
        {
            ItemId = itemId;
            ItemName = itemName;
            if (initialQuantity >= 0)
            {
                availableQuantity = initialQuantity;
            }
        }

        public void AddStock(int quantity)
        {
            if (quantity > 0)
            {
                availableQuantity += quantity;
                Console.WriteLine($"Added {quantity} units of {ItemName}.");
            }
            else
            {
                Console.WriteLine($"Invalid quantity ({quantity}). Cannot add zero or negative stock.");
            }
        }

        public void RemoveStock(int quantity)
        {
            if (quantity <= 0)
            {
                Console.WriteLine($"Invalid quantity ({quantity}). Cannot remove zero or negative stock.");
            }
            else if (quantity > availableQuantity)
            {
                Console.WriteLine($"Insufficient stock. Cannot remove {quantity}; only {availableQuantity} available.");
            }
            else
            {
                availableQuantity -= quantity;
                Console.WriteLine($"Removed {quantity} units of {ItemName}.");
            }
        }

        public void DisplayStock()
        {
            Console.WriteLine($"Item ID: {ItemId} | Name: {ItemName} | Available Quantity: {AvailableQuantity}");
        }
    }
}
