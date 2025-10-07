using System;

    internal class REVERSE
    {
    public void reverse()
    {
        // Ask the user to enter an integer
        Console.Write("Enter an integer: ");
        int number = Convert.ToInt32(Console.ReadLine());

        // Initialize a variable to store the reversed number
        int reversed = 0;

        // Use a while loop to reverse the digits
        while (number != 0)
        {
            int digit = number % 10;       // Get the last digit
            reversed = reversed * 10 + digit; // Append it to the reversed number
            number /= 10;                  // Remove the last digit from the original number
        }

        // Display the reversed number
        Console.WriteLine($"Reversed number: {reversed}");

    }
}

