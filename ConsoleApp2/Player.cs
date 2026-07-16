using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    public class Player
    {
       
        public string name { get; set; }
        public int hp = 10, def = 10, atk = 2;

        public void askName() {
            do
            {
                name = Console.ReadLine();
            } while (string.IsNullOrWhiteSpace(name));//Necessary? Don't know but it's fine to keep, I think
        }


        public async Task playerOptions()
        {
            Console.WriteLine("What will you do?");
            await Task.Delay(100);

            Console.WriteLine("Attack\t|\tDefend");
            Console.WriteLine("Heal\t|\tInventory");
            string option = Console.ReadLine().ToLower();

            switch (option) {
                //NEED TO ADD ROLLS on how good the actions are.
                // ADD if else inside cases??????????
                case    "attack":
                case "hit":
                    Console.WriteLine("You attack!");
                    break;
                case    "defend":
                case    "block":
                    Console.WriteLine("You block!");
                    break;

                case    "heal":
                    Console.WriteLine("You heal yourself.");
                    break;

                case "inventory":
                case "items":
                    Console.WriteLine("You open your inventory.");
                    break;

                default:
                    Console.WriteLine("Invalid Option");
                    break;
            }
            
        }
    }
}
