using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Hostiles
    {

        public string name;
        public int hp = 10, def = 10, atk = 2;

        public Hostiles(string hostileName)
        {
            name = hostileName;
        }
        string attackMessage = "You attacked!";
        string defendMessage = "You blocked!";
        string healMessage = "You healed yourself";

        public void _EnemyAttack()
        {
            Console.WriteLine("This unit has attacked you!");

        }

    }
}
        
