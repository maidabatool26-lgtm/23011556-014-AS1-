using System;

internal class MULTIPLICATION_TABLE
{
    public void table()
    {
        // Ask the user to enter a number
        Console.Write("Enter a number to print its multiplication table: ");
        int number = Convert.ToInt32(Console.ReadLine());

        // Print the multiplication table from 1 to 10
        Console.WriteLine($"\nMultiplication Table of {number}:\n");

        for (int i = 1; i <= 10; i++)
        {
            // Display the result of number * i
            Console.WriteLine($"{number} x {i} = {number * i}");
        }
    }
}
