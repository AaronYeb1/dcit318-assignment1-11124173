using System;

namespace GradeCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Grade Calculator ===");
            Console.WriteLine("Enter your numerical grade between 0 and 100:");
            
            // Read user input
            string? input = Console.ReadLine();
            
            // Validate and parse the input
            if (double.TryParse(input, out double grade))
            {
                // Validate grade range
                if (grade < 0 || grade > 100)
                {
                    Console.WriteLine("Error: Grade must be between 0 and 100.");
                    return;
                }
                
                // Calculate letter grade
                string letterGrade = CalculateLetterGrade(grade);
                
                // Display result
                Console.WriteLine($"Grade: {grade}");
                Console.WriteLine($"Letter Grade: {letterGrade}");
            }
            else
            {
                Console.WriteLine("Error: Please enter a valid numerical grade.");
            }
            
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
        
        static string CalculateLetterGrade(double grade)
        {
            if (grade >= 90)
                return "A";
            else if (grade >= 80)
                return "B";
            else if (grade >= 70)
                return "C";
            else if (grade >= 60)
                return "D";
            else
                return "F";
        }
    }
}