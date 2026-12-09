namespace OrderManagement;

class Program
{
    static readonly List<Order> Orders = new();

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\nORDER MANAGEMENT");
            Console.WriteLine("1. Create order");
            Console.WriteLine("2. Display all orders");
            Console.WriteLine("3. Search order by ID");
            Console.WriteLine("4. Cancel order");
            Console.WriteLine("5. Exit");
            Console.WriteLine("6. Update order status");
            Console.Write("Choose an option: ");

            switch (Console.ReadLine()?.Trim())
            {
                case "1":
                    CreateOrder();
                    break;
                case "2":
                    DisplayOrders();
                    break;
                case "3":
                    SearchOrder();
                    break;
                case "4":
                    CancelOrder();
                    break;
                case "5":
                    Console.WriteLine("Goodbye!");
                    return;
                case "6":
                    UpdateOrderStatus();
                    break;
                default:
                    Console.WriteLine("Invalid option. Please choose 1 to 6.");
                    break;
            }
        }
    }

    static void CreateOrder()
    {
        int orderId = ReadUniqueOrderId("Order ID: ");

        string customerName = ReadRequiredText("Customer name: ");
        string productName = ReadRequiredText("Product name: ");

        int quantity = ReadQuantity("Quantity: ");
        decimal unitPrice = ReadNonNegativeDecimal("Unit price: ");
        decimal discountPercent = ReadDiscountPercent("Discount percent (0-100): ");

        Order order = new(orderId, customerName, productName, quantity, unitPrice, discountPercent);
        Orders.Add(order);
        Console.WriteLine($"Order created successfully. Order ID: {order.OrderID}");
    }

    static void DisplayOrders()
    {
        if (Orders.Count == 0)
        {
            Console.WriteLine("No orders available.");
            return;
        }

        Console.WriteLine("\nAll Orders");
        foreach (Order order in Orders)
        {
            PrintOrder(order);
        }
    }

    static void SearchOrder()
    {
        int orderId = ReadPositiveInt("Enter order ID: ");
        Order? order = Orders.FirstOrDefault(item => item.OrderID == orderId);

        if (order == null)
        {
            Console.WriteLine($"Order with ID {orderId} was not found.");
            return;
        }

        Console.WriteLine("\nOrder found:");
        PrintOrder(order);
    }

    static void CancelOrder()
    {
        int orderId = ReadPositiveInt("Enter order ID to cancel: ");
        Order? order = Orders.FirstOrDefault(item => item.OrderID == orderId);

        if (order == null)
        {
            Console.WriteLine($"Order with ID {orderId} was not found.");
            return;
        }

        if (order.Status == OrderStatus.Cancelled)
        {
            Console.WriteLine($"Order {orderId} is already cancelled.");
            return;
        }

        if (order.Status == OrderStatus.Completed)
        {
            Console.WriteLine($"Completed order {orderId} cannot be cancelled.");
            return;
        }

        order.Status = OrderStatus.Cancelled;
        Console.WriteLine($"Order {orderId} has been cancelled.");
    }

    static int ReadPositiveInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value) && value > 0)
            {
                return value;
            }

            Console.WriteLine("Please enter a positive whole number.");
        }
    }

    static int ReadUniqueOrderId(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (!int.TryParse(Console.ReadLine(), out int orderId) || orderId <= 0)
            {
                Console.WriteLine("Please enter a positive whole number for the order ID.");
                continue;
            }

            if (Orders.Any(order => order.OrderID == orderId))
            {
                Console.WriteLine($"Order ID {orderId} already exists. Please enter a unique order ID.");
                continue;
            }

            return orderId;
        }
    }

    static string ReadRequiredText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string value = Console.ReadLine()?.Trim() ?? "";

            if (!string.IsNullOrWhiteSpace(value))
            {
                return value;
            }

            Console.WriteLine("This field cannot be empty.");
        }
    }

    static int ReadQuantity(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int quantity) && quantity >= 1)
            {
                return quantity;
            }

            Console.WriteLine("Quantity must be at least 1.");
        }
    }

    static decimal ReadNonNegativeDecimal(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (decimal.TryParse(Console.ReadLine(), out decimal value) && value >= 0)
            {
                return value;
            }

            Console.WriteLine("Please enter a price that is zero or greater.");
        }
    }

    static decimal ReadDiscountPercent(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (decimal.TryParse(Console.ReadLine(), out decimal value) && value >= 0 && value <= 100)
            {
                return value;
            }

            Console.WriteLine("Discount percent must be between 0 and 100.");
        }
    }

    static void UpdateOrderStatus()
    {
        int orderId = ReadPositiveInt("Enter order ID: ");
        Order? order = Orders.FirstOrDefault(item => item.OrderID == orderId);

        if (order == null)
        {
            Console.WriteLine($"Order with ID {orderId} was not found.");
            return;
        }

        if (order.Status != OrderStatus.Active)
        {
            Console.WriteLine($"Order {orderId} is already {order.Status} and cannot change status.");
            return;
        }

        Console.Write("Enter new status (Completed or Cancelled): ");
        string? statusInput = Console.ReadLine()?.Trim();

        if (statusInput != null &&
            Enum.TryParse(statusInput, ignoreCase: true, out OrderStatus status) &&
            status is OrderStatus.Completed or OrderStatus.Cancelled)
        {
            order.Status = status;
            Console.WriteLine($"Order {orderId} status changed to {status}.");
            return;
        }

        Console.WriteLine("Invalid status. Enter Completed or Cancelled.");
    }

    static void PrintOrder(Order order)
    {
        Console.WriteLine(
            $"Order ID: {order.OrderID}, Customer: {order.CustomerName}, " +
            $"Product: {order.ProductName}, Quantity: {order.Quantity}, " +
            $"Unit Price: {order.UnitPrice:C}, Discount: {order.DiscountPercent:0.##}%, " +
            $"Original Total: {order.OriginalAmount:C}, Final Amount: {order.FinalAmount:C}, " +
            $"Status: {order.Status}");
    }
}

enum OrderStatus
{
    Active,
    Completed,
    Cancelled
}

class Order
{
    public int OrderID { get; }
    public string CustomerName { get; }
    public string ProductName { get; }
    public int Quantity { get; }
    public decimal UnitPrice { get; }
    public decimal DiscountPercent { get; }
    public OrderStatus Status { get; set; } = OrderStatus.Active;
    public decimal OriginalAmount => Quantity * UnitPrice;
    public decimal FinalAmount => decimal.Round(
        OriginalAmount * (1 - DiscountPercent / 100),
        2);

    public Order(
        int orderId,
        string customerName,
        string productName,
        int quantity,
        decimal unitPrice,
        decimal discountPercent)
    {
        OrderID = orderId;
        CustomerName = customerName;
        ProductName = productName;
        Quantity = quantity;
        UnitPrice = unitPrice;
        DiscountPercent = discountPercent;
    }
}
