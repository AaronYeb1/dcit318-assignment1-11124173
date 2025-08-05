using System;

namespace TicketPriceCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Movie Ticket Price Calculator");
            Console.WriteLine();
            
            // Prompt user for age
            Console.Write("Please enter your age: ");
            string? ageInput = Console.ReadLine();
            
            // Validate input
            if (string.IsNullOrWhiteSpace(ageInput))
            {
                Console.WriteLine("Error: Please enter a valid age.");
                return;
            }
            
            if (!int.TryParse(ageInput, out int age))
            {
                Console.WriteLine("Error: Please enter a valid number for age.");
                return;
            }
            
            if (age < 0)
            {
                Console.WriteLine("Error: Age cannot be negative.");
                return;
            }
            
            // Calculate ticket price based on age
            decimal ticketPrice;
            string discountCategory = "";
            
            if (age <= 12)
            {
                ticketPrice = 7.0m;
                discountCategory = " (Child discount)";
            }
            else if (age >= 65)
            {
                ticketPrice = 7.0m;
                discountCategory = " (Senior citizen discount)";
            }
            else
            {
                ticketPrice = 10.0m;
                discountCategory = " (Regular price)";
            }
            
            // Display the result
            Console.WriteLine();
            Console.WriteLine($"Age: {age}");
            Console.WriteLine($"Ticket Price: GHC{ticketPrice:F2}{discountCategory}");
            Console.WriteLine();
            
            // Display pricing information
            Console.WriteLine("Pricing Information:");
            Console.WriteLine("- Regular price: GHC10.00");
            Console.WriteLine("- Child (12 and below): GHC7.00");
            Console.WriteLine("- Senior citizen (65 and above): GHC7.00");
            
            Console.WriteLine();
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}