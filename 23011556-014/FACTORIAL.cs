using System;

    internal class FACTORIAL
    {
    public void factorial()
    {
        // Ask the user to enter a number
        Console.Write("Enter a number to calculate its factorial: ");
        int number = Convert.ToInt32(Console.ReadLine());

        // Initialize variables
        int i = 1;
        long factorial = 1;

        // Use a while loop to calculate factorial
        while (i <= number)
        {
            factorial *= i; // Multiply current value of i with factorial
            i++; // Increment i
        }

        // Display the result
        Console.WriteLine($"Factorial of {number} is: {factorial}");
    }

}
 
