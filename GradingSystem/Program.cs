/*
Name: Xavier Nazario
COP2360 - Assignment 3
Aug 22, 2024
Collaboration Statement: I used the assistance of the Youtube channel Caleb Curry
and Chapter 9 of the textbook.
In order to code this program, I sought the use of the video,
C# Programming Tutorial 22 - switch Statement, by creator, Caleb Curry, because
I needed more examples and clarification on switch Statements. I used Chapter 9
to figure out how to parse in the C# language and avoid errors.
*/

using System;
using System.ComponentModel;

namespace GradingSystem;

class Program
{
    static void Main(string[] args)
    {
        // Display instructions
        Console.WriteLine("When prompted, please choose your grade conversion choice.");
        Console.WriteLine("The program accepts the use of a number grade of 0 - 100.");
        Console.WriteLine("If numeric grade is unknown, please enter letter, 'A', 'B', 'C', 'D', 'F'");

        // Prompt for grade conversion choice
        // NUMERIC to LETTER option 1
        // LETTER to NUMERIC option 2
        Console.WriteLine("NUMBER to LETTER is option 1.");
        Console.WriteLine("LETTER to NUMBER is option 2.");
        Console.WriteLine("ONLY answer 1 OR 2: ");
        int option = int.Parse(Console.ReadLine());

        // Nest switch and if-else statements in if-else
        // switch for Letter to Number (2)
        // if-else for Number to Letter (1)
        if (option == 1)
        {
            Console.WriteLine("Please enter your grade: ");
            int number = int.Parse(Console.ReadLine());
            
            // if-else statement
            // Number to Letter Conversion option
            if (number >= 0 && number <= 59)
            {
                Console.WriteLine("Letter grade is 'F'.");
            }
            else if (number >= 60 && number <= 69)
            {
                Console.WriteLine("Letter grade is 'D'");
            }
            else if (number >= 70 && number <= 79)
            {
                Console.WriteLine("Letter grade is 'C'.");
            }
            else if (number >= 80 && number <= 89)
            {
                Console.WriteLine("Letter grade is 'B'.");
            }
            else if (number >= 90 && number <= 100)
            {
                Console.WriteLine("Letter grade is 'A'.");
            }
        }
        else if (option == 2)
        {
            Console.WriteLine("Please enter your grade: ");

            // Take the FIRST character [0] of the input string
            char letter = char.ToUpper(Console.ReadLine()[0]);

            // switch statement
            // Letter to Number Conversion Option
            switch (letter)
            {
                case 'F':
                Console.WriteLine("Number is between 0 - 59.");
                break;
                case 'D':
                Console.WriteLine("Number is between 60 - 69.");
                break;
                case 'C':
                Console.WriteLine("Number is between 70 - 79.");
                break;
                case 'B':
                Console.WriteLine("Number is between 80 - 89");
                break;
                case 'A':
                Console.WriteLine("Number is between 90 - 100.");
                break;
            }
        }
        else
        {
            // Invalid input
            Console.WriteLine("Input is invalid. Please only use option 1 OR 2.");
        }
        

    }
}
