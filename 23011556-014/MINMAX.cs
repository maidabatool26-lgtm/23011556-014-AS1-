using System;

internal class MINMAX
{
    public void array()
    {
        // Create an array to hold 10 integers
        int[] numbers = new int[10];

        // Ask the user to enter 10 values
        Console.WriteLine("Enter 10 integers:");

        for (int i = 0; i < numbers.Length; i++)
        {
            Console.Write($"Enter number {i + 1}: ");
            numbers[i] = Convert.ToInt32(Console.ReadLine());
        }

        // Initialize max and min with the first element
        int max = numbers[0];
        int min = numbers[0];

        // Loop through the array to find max and min
        for (int i = 1; i < numbers.Length; i++)
        {
            if (numbers[i] > max)
                max = numbers[i];

            if (numbers[i] < min)
                min = numbers[i];
        }

        // Display the results
        Console.WriteLine($"\nMaximum value: {max}");
        Console.WriteLine($"Minimum value: {min}");
    }
}
    
