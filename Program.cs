using System;

class Program
{
    static void Main(string[] args)
    {
        int num1, num2; //declare the variables for the two numbers and the user input
        string input;
        
        Console.WriteLine("Enter 1st Number :"); // to ask the user their first number
        input = Console.ReadLine();
        num1 = Convert.ToInt32(input);

        Console.WriteLine("Enter 2nd Number :"); // ask the user their second number
        input = Console.ReadLine();
        num2 = Convert.ToInt32(input);
        // call the sum function and display the result
        Console.WriteLine("Sum is : {0}", sum(num1, num2));
        Console.WriteLine("Power is : {0}", power(num1, num2)); // this is here to print the result of the new power function
        //wait for a key press before closing the console window                                                    
        Console.ReadKey();
    }

    static int sum(int x, int y)
    {
        return x + y;
    }

    static int power(int baseNum, int exponent) // the new function in order to calculate num1 ^ num2
    {
        int result = 1; //this will be the starting point for multiplication

        for (int i = 1; i <= exponent; i++) // loop to multiply baseNum exponent times
        {
            result *= baseNum; // multiply result by baseNum each time
        }

        return result; //give the final value back to the main
    }
}

