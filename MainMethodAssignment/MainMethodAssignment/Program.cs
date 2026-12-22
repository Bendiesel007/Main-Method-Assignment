using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Instantiate the class
            MathOperations mathOps = new MathOperations();

            // Call the integer version
            int intInput = 5;
            int intResult = mathOps.ProcessNumber(intInput);
            Console.WriteLine($"Integer input: {intInput} → Result: {intResult}");

            // Call the decimal version
            decimal decimalInput = 7.5m;
            int decimalResult = mathOps.ProcessNumber(decimalInput);
            Console.WriteLine($"Decimal input: {decimalInput} → Result: {decimalResult}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred: {ex.Message}");
        }

        try
        {
            // Instantiate the MathOperations class
            MathOperations mathOps = new MathOperations();

            // Call the new method with a string that represents an integer
            string inputValue = "7";
            int processedResult = mathOps.ProcessNumber(inputValue);

            // Display the result
            Console.WriteLine($"The processed result of '{inputValue}' is: {processedResult}");
        }
        catch (Exception ex)
        {
            // Handle any errors gracefully
            Console.WriteLine($"Error: {ex.Message}");
        }

        // Pause before exit
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }
}
