using System;

class SumCalculator
{
    public void sum()
    {
        // Ask the user to enter a number
        Console.Write("Enter a number (n): ");
        int n = Convert.ToInt32(Console.ReadLine());

        // Initialize a variable to store the sum
        int sum = 0;

        // Use a for loop to add numbers from 1 to n
        for (int i = 1; i <= n; i++)
        {
            sum += i; // Add the current number to the sum
        }

        // Display the result
        Console.WriteLine($"The sum of numbers from 1 to {n} is: {sum}");
    }
}
