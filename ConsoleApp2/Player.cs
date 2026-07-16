using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    public class Player
    {
       
        public string name;
        int hp = 10, def = 10, atk = 2;

        public void playerOptions(string option)
        {
            Console.WriteLine("Attack\tDefend");
            Console.WriteLine("Heal\tInventory");

            switch (option) {

                case    "attack":
                    Console.WriteLine("You attacked!");
                    break;

                case    "defend":
                case    "block":
                    Console.WriteLine("You blocked!");
                    break;

                case    "heal":
                    Console.WriteLine("You healed yourself.");

                case "inventory":
                    Console.WriteLine("You open your inventory.");
                    break;
                default:
                    Console.WriteLine("Invalid Option");
                    break;
            }

        
        public static async Task ControlledText(string text, int speed = 50)
        {

            foreach (char c in text)
            {
                Console.Write(c);
                await Task.Delay(speed);
            }
            Console.WriteLine();
            await Task.Delay(1500);
        }
    }
}
