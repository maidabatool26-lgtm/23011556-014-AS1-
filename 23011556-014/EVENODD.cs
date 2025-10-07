using System;

internal class EVENODD
{
    public void evenodd()
    {
        // Ask the user to enter a number
        Console.Write("Enter a number: ");

        // Read the input from the user and convert it to an integer
        int number = Convert.ToInt32(Console.ReadLine());

        // Check if the number is even or odd using if-else
        if (number % 2 == 0)
        {
            // If the remainder when divided by 2 is 0, it's even
            Console.WriteLine("The number is even.");
        }
        else
        {
            // Otherwise, it's odd
            Console.WriteLine("The number is odd.");
        }
    }
}
