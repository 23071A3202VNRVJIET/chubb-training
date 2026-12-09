namespace Calculator;

internal static class Program
{
    private static void Main()
    {
        Console.WriteLine("Simple Calculator");
        Console.WriteLine("-----------------");

        while (true)
        {
            decimal firstNumber = ReadNumber("Enter the first number:");
            char operation = ReadOperation();
            decimal secondNumber = ReadNumber("Enter the second number:");

            if (Calculator.TryCalculate(firstNumber, operation, secondNumber, out decimal result, out string error))
            {
                Console.WriteLine($"Result: {result}");
            }
            else
            {
                Console.WriteLine($"Error: {error}");
            }

            Console.WriteLine();
            Console.Write("Calculate again? (y/n): ");
            string? answer = Console.ReadLine()?.Trim();

            if (!string.Equals(answer, "y", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Goodbye!");
                return;
            }

            Console.WriteLine();
        }
    }

    private static decimal ReadNumber(string prompt)
    {
        while (true)
        {
            Console.Write($"{prompt} ");
            string? input = Console.ReadLine();

            if (decimal.TryParse(input, out decimal number))
            {
                return number;
            }

            Console.WriteLine("Please enter a valid number.");
        }
    }

    private static char ReadOperation()
    {
        while (true)
        {
            Console.Write("Choose an operation (+, -, *, /): ");
            string? input = Console.ReadLine()?.Trim();

            if (input is "+" or "-" or "*" or "/")
            {
                return input[0];
            }

            Console.WriteLine("Please enter +, -, *, or /.");
        }
    }
}
