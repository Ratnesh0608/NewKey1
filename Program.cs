using System;

namespace AddTwoNumbers
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the first number:");
            string firstInput = Console.ReadLine();
            
            Console.WriteLine("Enter the second number:");
            string secondInput = Console.ReadLine();
            
            if (double.TryParse(firstInput, out double firstNumber) && 
                double.TryParse(secondInput, out double secondNumber))
            {
                double sum = firstNumber + secondNumber;
                Console.WriteLine($"The sum of {firstNumber} and {secondNumber} is: {sum}");
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter valid numbers.");
            }
        }
    }
}
