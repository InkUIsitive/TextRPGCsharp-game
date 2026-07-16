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
        public void playerOptions()
        {
            string attackMessage = "You attacked!";
            string defendMessage = "You blocked!";
            string healMessage = "You healed yourself";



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
