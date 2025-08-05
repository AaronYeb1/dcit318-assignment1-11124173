using System;

namespace TriangleTypeIdentifier
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Triangle Type Identifier ===");
            Console.WriteLine();
            
            // Get the three sides of the triangle from user
            double side1 = GetSideLength("Enter the length of the first side: ");
            double side2 = GetSideLength("Enter the length of the second side: ");
            double side3 = GetSideLength("Enter the length of the third side: ");
            
            // Validate that the sides can form a valid triangle
            if (!IsValidTriangle(side1, side2, side3))
            {
                Console.WriteLine();
                Console.WriteLine("Error: The entered sides cannot form a valid triangle.");
                Console.WriteLine("The sum of any two sides must be greater than the third side.");
                Console.WriteLine();
                Console.WriteLine("Press any key to exit...");
                Console.ReadKey();
                return;
            }
            
            // Determine triangle type
            string triangleType = DetermineTriangleType(side1, side2, side3);
            
            // Display results
            Console.WriteLine();
            Console.WriteLine("Triangle Information:");
            Console.WriteLine($"Side 1: {side1}");
            Console.WriteLine($"Side 2: {side2}");
            Console.WriteLine($"Side 3: {side3}");
            Console.WriteLine();
            Console.WriteLine($"Triangle Type: {triangleType}");
            Console.WriteLine();
            
            // Display triangle type definitions
            Console.WriteLine("Triangle Type Definitions:");
            Console.WriteLine("- Equilateral: All three sides are equal");
            Console.WriteLine("- Isosceles: Two sides are equal");
            Console.WriteLine("- Scalene: No sides are equal");
            
            Console.WriteLine();
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
        
        static double GetSideLength(string prompt)
        {
            double sideLength;

            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Error: Please enter a valid number.");
                    continue;
                }

                if (!double.TryParse(input, out sideLength))
                {
                    Console.WriteLine("Error: Please enter a valid number.");
                    continue;
                }

                if (sideLength <= 0)
                {
                    Console.WriteLine("Error: Side length must be positive.");
                    continue;
                }

                break;
            }

            return sideLength;
        }

        static bool IsValidTriangle(double side1, double side2, double side3)
        {
            return (side1 + side2 > side3) && 
                   (side1 + side3 > side2) && 
                   (side2 + side3 > side1);
        }

        static string DetermineTriangleType(double side1, double side2, double side3)
        {
            // Use a small tolerance for floating point comparison
            const double tolerance = 1e-10;
            
            bool side1EqualsSide2 = Math.Abs(side1 - side2) < tolerance;
            bool side1EqualsSide3 = Math.Abs(side1 - side3) < tolerance;
            bool side2EqualsSide3 = Math.Abs(side2 - side3) < tolerance;
            
            if (side1EqualsSide2 && side1EqualsSide3)
            {
                return "Equilateral";
            }
            else if (side1EqualsSide2 || side1EqualsSide3 || side2EqualsSide3)
            {
                return "Isosceles";
            }
            else
            {
                return "Scalene";
            }
        }
    }
}