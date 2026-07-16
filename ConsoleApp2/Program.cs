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
            Console.WriteLine("Enter two numbers");
            int firstInput = int.Parse(Console.ReadLine());
            int secondInput = int.Parse(Console.ReadLine());

            Console.WriteLine("Type which operator you need.");
            String operation = Console.ReadLine();
            switch (operation)
            {
                case "+":
                    int sum = firstInput + secondInput;
                    Console.WriteLine($"{firstInput} {operation} {secondInput} equals to {sum}");

                    break;

                case "-":
                    int difference = firstInput - secondInput;
                    Console.WriteLine($"{firstInput} {operation} {secondInput} equals to {difference}");

                    break;

                case "*":
                    int product = firstInput * secondInput;
                    Console.WriteLine($"{firstInput} {operation} {secondInput} equals to {product}");

                    break;

                case "/":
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

            Player player1 = new Player();
            Hostiles enemy = new Hostiles("Goblin");

            await Player.ControlledText("Your story begins here.", 52);

            await Player.ControlledText("Hello, adventurer!\nWhat is your name, adventurer?");
            do
            {
                player1.name = Console.ReadLine();
            } while (string.IsNullOrWhiteSpace(player1.name));//Necessary? Don't know but it's fine to keep, I think

            await Player.ControlledText($"Ah, {player1.name}, rolls of the tongue!");

            await Player.ControlledText("Well, I'm your guide for now in this forest.");

            await Player.ControlledText($"Watch out, {player1.name}!");
            await Player.ControlledText($"A(n) {enemy.name} has appeared!");
            enemy._EnemyAttack();
            await Task.Delay(1000);

            await Player.ControlledText("What will you do now?");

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
            /*Calculator();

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
            */

            //array sort

            //GuessingGame();
        }
        //classes and others

        //Guessing Game
        public static void GuessingGame()
            {
                Random random = new Random();
                bool playAgain = false;
                bool correctGuess = false;
                int i;
                //Console.Write(brandom);

                Console.WriteLine("NUMBER GUESSING GAME!");
                Console.WriteLine("Hey, guess the number between 1-100.");
                do
                {
                    int brandom = random.Next(1, 100);
                    for (i = 0; i < 5; i++)
                    {
                        int guess = int.Parse(Console.ReadLine());

                        if (guess < brandom)
                        {
                            Console.WriteLine("Wrong, Too low");
                        }
                        else if (guess > brandom)
                        {
                            Console.WriteLine("Wrong, Too high.");
                        }
                        else
                        {
                            Console.WriteLine($"HOORAY");
                            Console.WriteLine($"Good job, you guessed it. {brandom} \n");
                            correctGuess = true;
                            break;
                        }
                    }
                    if (!correctGuess)
                    {
                        Console.WriteLine("Welp! You lost\n Wanna play again?");
                        string retry = Console.ReadLine().ToLower();
                        if (retry == "yes" || retry == "y")
                        {
                            Console.WriteLine("Another Round!");
                            playAgain = true;
                        }
                        else
                        {
                            Console.WriteLine("GG, bro!");
                            break;
                        }
                    }
                } while (playAgain);
            }




        //private static void RandomInt(Random randomObj)
        //{
        //    Console.WriteLine();
        //    byte[] values = new byte[1];
        //    randomObj.NextBytes(values);

        //    //foreach (int value in values)
        //    //{
        //    //    Console.Write(value);
        //    //    Console.WriteLine();
        //    //}for having multiples

        //}

            
        
        
    }
}
