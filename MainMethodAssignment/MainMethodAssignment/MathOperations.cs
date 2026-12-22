using System;
using System.Collections.Generic;
using System.Text;

// Class containing overloaded methods
public class MathOperations
{
    // Method 1 takes an integer, adds 10, and returns the result.
    public int ProcessNumber(int number)
    {
        return number + 10; // Addition operation
    }

    // Method 2 takes a decimal, multiplies by 2, and returns the result as an integer.
    public int ProcessNumber(decimal number)
    {
        return (int)(number * 2); // Multiplication operation, cast to int
    }

    // Method 3 takes a string, converts to int, performs math, returns int
    public int ProcessNumber(string input)
    {
        // Try to parse the string into an integer
        if (int.TryParse(input, out int number))
        {
            // Perform a different math operation - here we squarethe number
            int result = number * number;
            return result;
        }
        else
        {
            // Throw an exception if conversion fails
            throw new ArgumentException("Input string is not a valid iteger.");
        }
    }


}


