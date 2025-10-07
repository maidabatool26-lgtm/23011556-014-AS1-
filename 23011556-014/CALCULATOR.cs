using System;
internal class CALCULATOR
{
    public void calculator()
    {
        int num1, num2, result;
        char operation;
        Console.Write("Enter first number: ");
        num1 = Convert.ToInt32(Console.ReadLine());
        Console.Write("Enter second number: ");
        num2 = Convert.ToInt32(Console.ReadLine());
        Console.Write("Enter operation (+, -, *, /): ");
        operation = Console.ReadLine()[0];
        switch (operation)
        {
            case '+':
                result = num1 + num2;
                Console.WriteLine($"Result: {result}");
                break;
            case '-':
                result = num1 - num2;
                Console.WriteLine($"Result: {result}");
                break;
            case '*':
                result = num1 * num2;
                Console.WriteLine($"Result: {result}");
                break;
            case '/':
                if (num2 != 0)
                {
                    result = num1 / num2;
                    Console.WriteLine($"Result: {result}");
                }
                else
                {
                    Console.WriteLine("Error: Division by zero is not allowed.");
                }
                break;
            default:
                Console.WriteLine("Error: Invalid operation.");
                break;
        }
    }
}
