using System;

namespace BranchingAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            // Display the required welcome message as the first line of the program
            Console.WriteLine("Welcome to Package Express. Please follow the instructions below.");

            // Prompt the user to enter the package weight
            Console.WriteLine("Please enter the package weight:");
            // Read the user's input from the console and convert it to a decimal number
            decimal weight = Convert.ToDecimal(Console.ReadLine());

            // Check if the package weight exceeds the 50-unit limit
            if (weight > 50)
            {
                // Display the error message for overweight packages
                Console.WriteLine("Package too heavy to be shipped via Package Express. Have a good day.");
                // Pause the console so the user can read the message before it closes
                Console.ReadLine();
                // End the program immediately
                return;
            }

            // Prompt the user to enter the package width
            Console.WriteLine("Please enter the package width:");
            // Read the input and convert it to a decimal
            decimal width = Convert.ToDecimal(Console.ReadLine());

            // Prompt the user to enter the package height
            Console.WriteLine("Please enter the package height:");
            // Read the input and convert it to a decimal
            decimal height = Convert.ToDecimal(Console.ReadLine());

            // Prompt the user to enter the package length
            Console.WriteLine("Please enter the package length:");
            // Read the input and convert it to a decimal
            decimal length = Convert.ToDecimal(Console.ReadLine());

            // Calculate the sum of all three dimensions
            decimal dimensionTotal = width + height + length;

            // Check if the total dimensions exceed the 50-unit limit
            if (dimensionTotal > 50)
            {
                // Display the error message for oversized packages
                Console.WriteLine("Package too big to be shipped via Package Express.");
                // Pause the console so the user can read the message before it closes
                Console.ReadLine();
                // End the program immediately
                return;
            }

            // Multiply the three dimensions together, multiply by the weight, and divide by 100 to get the quote
            decimal quote = (width * height * length * weight) / 100;

            // Display the final quote formatted to two decimal places as a dollar amount
            Console.WriteLine($"Your estimated total for shipping this package is: ${quote:F2}");

            // Display the closing thank-you message
            Console.WriteLine("Thank you!");

            // Keep the console window open until the user presses Enter
            Console.ReadLine();
        }
    }
}
