using System;
using System.Collections.Generic;
using System.Linq;
using System.Media;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Calculator()
        {
            //Simple Calculator Project
            //Events.ControlledText("Hey, You're using a calculator right now.");
            //

            Console.WriteLine("Enter two numbers");
            int firstInput = int.Parse(Console.ReadLine());
            int secondInput = int.Parse(Console.ReadLine());
            //
            Console.WriteLine("Type which operator you need.");
            string operation = Console.ReadLine().ToLower();
            //
            switch (operation)
            {
                case "+":
                case "addition":
                    int sum = firstInput + secondInput;
                    Console.WriteLine($"{firstInput} {operation} {secondInput} equals to {sum}");
                    break;

                case "-":
                case "subtraction":
                    int difference = firstInput - secondInput;
                    Console.WriteLine($"{firstInput} {operation} {secondInput} equals to {difference}");
                    break;

                case "*":
                case "multiplication":
                    int product = firstInput * secondInput;
                    Console.WriteLine($"{firstInput} {operation} {secondInput} equals to {product}");
                    break;

                case "/":
                case "division":
                    if (secondInput == 0)
                    {
                        Console.WriteLine("Cannot be divided by 0!");
                    }
                    else
                    {
                        double quotient = (double)firstInput / secondInput;
                        Console.WriteLine($"{firstInput} / {secondInput} equals to {quotient}");
                    }
                    break;

                default:
                    Console.WriteLine("You didn't input an operator.");
                    break;
            }
        }

        static async Task Main(string[] args)
        {

            //Calculator();
            Player player = new Player();
            //await Story.Introduction(player);
            await Story.GoblinEncounter(player);

            /*
            int[] randomNumbers = { 6, 63, 123, 5, 2, 78, 34, 23, 11, 57, 12, 99, 1, 45, 87 };
            Array.Sort(randomNumbers);
            foreach (int number in randomNumbers)
            {
                Console.WriteLine(number);
            }
            Console.WriteLine("Tell me your name!");
            string userName = Console.ReadLine();

            Console.WriteLine(userName+", Nice name.");

            Console.WriteLine("Ok! Let's compare two numbers and I'll tell you which is larger.");
            int number1 = int.Parse(Console.ReadLine());
            int number2 = int.Parse(Console.ReadLine());

            if (number1 < number2)
            {
                Console.WriteLine($"Alright! {number1} is less than {number2}");
            }
            else
            {
                Console.WriteLine($"{number2} is larger than {number1}");
            }
            //////

            //////
            //What the fuck did this bozo do?
            Console.WriteLine("Alright, How about we try to use the Math expressions.");
            Console.WriteLine("Enter 2 numbers.");
            int mathNumber1 = int.Parse(Console.ReadLine());
            int mathNumber2 = int.Parse(Console.ReadLine());

            Console.WriteLine("With the power of Math!");
            Console.WriteLine("The maximum of those numbers are "+Math.Max(mathNumber1, mathNumber2));
            Console.WriteLine("The minimun of those numbers are " + Math.Min(mathNumber1, mathNumber2));

            String longestNameInWhales = "Llanfairpwllgwyngyllgogerychwyrndrobwllllantysiliogogogoch";
            Console.WriteLine("The length of the text is "+longestNameInWhales.Length);
            String randomName = "Tristan";
            String newName = randomName.TrimStart('T');
            Console.WriteLine(newName);
            Console.WriteLine(randomName.Equals(newName));

            //string role = Console.ReadLine().ToLower();
            //int age = int.Parse(Console.ReadLine());
            //string membership = Console.ReadLine().ToLower();
            //

            
            //  A person gets access if any of these are true:

            //    Role is admin
            //    Age is 18 or older and membership is yes
            //    Print Access granted or Access denied.
            
            //if (role.Equals("admin"))
            //{
            //    Console.WriteLine("Access granted");
            //}
            //else if (age >= 18 && membership.Equals("yes"))
            //{
            //    Console.WriteLine("Access granted");
            //}

            //else
            //{
            //    Console.WriteLine("Access denied");
            //}

            int pie = 314;
            //Console.WriteLine(Math.Sqrt(pie));
            Console.WriteLine($"The {pie} is cherry flavored.\b");

            do
            {
                pie ++;
                Console.WriteLine(pie);
                if ( pie == 369)
                {
                    break;
                }
            }
            while (pie % 2 != 420);

            for (int i = 0; i < 420; i++)
            {
                if (i % 4 == 1)
                {
                    Console.WriteLine($"{i}: Blank");
                }
                else
                {
                    Console.WriteLine($"{i}: Excess");
                    continue;
                }
            }

            */

            //Holy shit! I figured this out! Problem: Length popped up in my head. Well, not exactly, but 
            /*string sentence = Console.ReadLine().Trim();
            Console.WriteLine(sentence.Split().Length);
            int n = int.Parse(Console.ReadLine());

            // Print multiplication table
            for (int i = 0; i < 11; i++)
            {
                int result = n * i;
                Console.WriteLine($"{n} x {i} = {result}");    
            }
            */

            /*
            Console.WriteLine("The following is ignored but for expansion!");

            Console.WriteLine("Input something.");
            string text = Console.ReadLine();

            Console.WriteLine(text);
            */
            //for loops/finite
            //while loops/not so finite
            /*
            for (double i = 0; i <= 100; i++)
            {
                Console.WriteLine(i);
                switch (i)
                {
                    case 67:
                        Console.WriteLine($"{i}, Hey! 67!");
                        break;
                }
            }
            */

            /*Make a 2d square/rectangle using nested loops
            Console.WriteLine("How many rows?");
            int rows = int.Parse(Console.ReadLine());
            Console.WriteLine("How many columns?");
            int cols = int.Parse(Console.ReadLine());
            Console.WriteLine("What symbol to use?");
            string symbol = Console.ReadLine();

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    Console.Write(symbol);
                }
                Console.WriteLine();
            }

            GuessingGame();
            */
        }
    }
}
