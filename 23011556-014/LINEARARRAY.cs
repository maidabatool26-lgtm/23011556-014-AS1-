using System;

    internal class LINEARARRAY
    {
    public void search()
    {
        // Create an array of integers
        int[] numbers = new int[10];

        // Ask the user to enter 10 numbers to fill the array
        Console.WriteLine("Enter 10 integers:");

        for (int i = 0; i < numbers.Length; i++)
        {
            Console.Write($"Enter number {i + 1}: ");
            numbers[i] = Convert.ToInt32(Console.ReadLine());
        }

        // Ask the user for the number to search
        Console.Write("\nEnter a number to search in the array: ");
        int searchValue = Convert.ToInt32(Console.ReadLine());

        // Perform linear search
        bool found = false;
        for (int i = 0; i < numbers.Length; i++)
        {
            if (numbers[i] == searchValue)
            {
                found = true;
                Console.WriteLine($"Number {searchValue} found at position {i + 1}.");
                break; // Exit loop once found
            }
        }

        // If not found, display message
        if (!found)
        {
            Console.WriteLine($"Number {searchValue} does not exist in the array.");
        }
    }
}
    

