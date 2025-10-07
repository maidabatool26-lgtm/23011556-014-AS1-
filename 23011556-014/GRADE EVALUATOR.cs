using System;
using System.Collections.Generic;
using System.Linq;
using System;
    internal class GRADE_EVALUATOR
    {
       public void grade() { 
            // Ask the user to enter marks between 0 and 100
            Console.Write("Enter your marks (0–100): ");
            int marks = Convert.ToInt32(Console.ReadLine());

            // Check if the input is within the valid range
            if (marks < 0 || marks > 100)
            {
                Console.WriteLine("Invalid input. Please enter marks between 0 and 100.");
            }
            else
            {
                // Determine the grade based on the marks
                if (marks >= 85)
                {
                    Console.WriteLine("Grade: A");
                }
                else if (marks >= 70)
                {
                    Console.WriteLine("Grade: B");
                }
                else if (marks >= 55)
                {
                    Console.WriteLine("Grade: C");
                }
                else if (marks >= 40)
                {
                    Console.WriteLine("Grade: D");
                }
                else
                {
                    Console.WriteLine("Grade: F");
                }
            }
        }
   }
