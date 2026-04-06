using System;

class Program
{
    static void Main()
    {
        while (true)
        {
            double num1 = GetNumber("Enter first number: ");
            double num2 = GetNumber("Enter second number: ");

            string operation = GetOperation();

            if (operation == "q")
            {
                Console.WriteLine("Goodbye!");
                break;
            }

            double result;

            bool success = Calculate(num1, num2, operation, out result);

            if (success)
            {
                Console.WriteLine($"Result: {result}");
            }

            Console.WriteLine();
        }
    }

    static double GetNumber(string message)
    {
        Console.Write(message);
        return Convert.ToDouble(Console.ReadLine());
    }

    static string GetOperation()
    {
        Console.Write("Choose operation (+, -, *, /) or 'q' to quit: ");
        return Console.ReadLine() ?? " ";
    }

    static bool Calculate(double num1, double num2, string operation, out double result)
    {
        result = 0;

        switch (operation)
        {
            case "+":
                result = num1 + num2;
                return true;

            case "-":
                result = num1 - num2;
                return true;

            case "*":
                result = num1 * num2;
                return true;

            case "/":
                if (num2 == 0)
                {
                    Console.WriteLine("Cannot divide by zero.");
                    return false;
                }
                result = num1 / num2;
                return true;

            default:
                Console.WriteLine("Invalid operation.");
                return false;
        }
    }
}
