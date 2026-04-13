using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Student2
{
    public class InputValidator
{
    // Handle unexpected data types and ranges for Marks
    public static double GetValidMarks()
    {
        double marks = -1;
        bool isValid = false;
        while (!isValid)
        {
            Console.Write("Enter Student Marks (0 - 10.0): ");
            string input = Console.ReadLine();
            try
            {
                marks = Convert.ToDouble(input);
                if (marks >= 0.0 && marks <= 10.0)
                {
                    isValid = true;
                }
                else
                {
                    Console.WriteLine("Error: Marks must be between 0 and 10.0. Please try again.");
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: Invalid input format. Please enter a numerical value.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An unexpected error occurred: {ex.Message}");
            }
        }
        return marks;
    }

    // Handle empty or null strings for IDs and Names
    public static string GetValidString(string fieldName)
    {
        string input = "";
        while (string.IsNullOrWhiteSpace(input))
        {
            Console.Write($"Enter {fieldName}: ");
            input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine($"Error: {fieldName} cannot be empty. Please try again.");
            }
        }
        return input;
    }
}
}
