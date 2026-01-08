using System;

namespace AddTwoNumbers
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Add Two Numbers Program");
            Console.WriteLine("========================");
            
            // Get first number from user
            Console.Write("Enter the first number: ");
            string firstInput = Console.ReadLine();
            
            // Get second number from user
            Console.Write("Enter the second number: ");
            string secondInput = Console.ReadLine();
            
            // Parse and validate inputs
            if (double.TryParse(firstInput, out double firstNumber) && 
                double.TryParse(secondInput, out double secondNumber))
            {
                // Add the two numbers
                double result = firstNumber + secondNumber;
                
                // Display the result
                Console.WriteLine($"\nResult: {firstNumber} + {secondNumber} = {result}");
            }
            else
            {
                Console.WriteLine("\nError: Invalid input. Please enter valid numbers.");
            }
            
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
