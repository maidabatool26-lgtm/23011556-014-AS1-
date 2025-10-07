using System;

internal class AREVENODD
{
    public void EvenOdd()
    {
        // Create an array to hold 10 integers
        int[] numbers = new int[10];

        // Variables to count even and odd numbers
        int evenCount = 0;
        int oddCount = 0;

        // Ask the user to enter 10 numbers
        Console.WriteLine("Enter 10 integers:");

        for (int i = 0; i < numbers.Length; i++)
        {
            Console.Write($"Enter number {i + 1}: ");
            numbers[i] = Convert.ToInt32(Console.ReadLine());

            // Check if the number is even or odd
            if (numbers[i] % 2 == 0)
                evenCount++;
            else
                oddCount++;
        }

        // Display the results
        Console.WriteLine($"\nTotal Even Numbers: {evenCount}");
        Console.WriteLine($"Total Odd Numbers: {oddCount}");

    }
}

