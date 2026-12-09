namespace Calculator;

internal static class Calculator
{
    public static bool TryCalculate(
        decimal firstNumber,
        char operation,
        decimal secondNumber,
        out decimal result,
        out string error)
    {
        result = 0;

        switch (operation)
        {
            case '+':
                result = firstNumber + secondNumber;
                error = string.Empty;
                return true;
            case '-':
                result = firstNumber - secondNumber;
                error = string.Empty;
                return true;
            case '*':
                result = firstNumber * secondNumber;
                error = string.Empty;
                return true;
            case '/':
                if (secondNumber == 0)
                {
                    error = "Cannot divide by zero.";
                    return false;
                }

                result = firstNumber / secondNumber;
                error = string.Empty;
                return true;
            default:
                error = "Unknown operation.";
                return false;
        }
    }
}
