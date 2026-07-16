using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{

    public static class Dice
    {

        private static Random random = new Random();

        public static int d20()
        {
            return random.Next(1, 21);
        }

        public static int d10()
        {
            return random.Next(1, 11);
        }

        public static int d4()
        {
            return random.Next(1, 5);
        }

        public static void GuessingGame()
        {
            bool playAgain = false;
            bool correctGuess = false;
            int brandom = random.Next(1, 100);

            //Console.Write(brandom);

            Console.WriteLine("NUMBER GUESSING GAME!");
            Console.WriteLine("Hey, guess the number between 1-100.");
            do
            {
                for (int i = 0; i < 5; i++)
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