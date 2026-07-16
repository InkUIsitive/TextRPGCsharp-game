using System;
using System.Collections.Generic;
using System.Linq;
using System.Media;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
/// <summary>
/// Summary description for Class1
/// </summary>
namespace ConsoleApp2
{
    public static class Story
    {

        //Same methods, different results. Is is good coding behaviour. 🤷🏼Don't know
        //yes, repetetive. Unsure what to do to optimize
        public static async Task ControlledText(string text, int speed = 50)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            foreach (char c in text)
            {
                Console.Write(c);
                await Task.Delay(speed);
            }
            Console.WriteLine("\n\t-----");
            await Task.Delay(1500);
            Console.ResetColor();
        }
        public static async Task Narrator(string text, int speed = 50)
        {
            foreach (char c in text)
            {
                Console.Write(c);
                await Task.Delay(speed);
            }
            Console.WriteLine("\n\t-----");
            await Task.Delay(1500);
        }

        public static async Task Enemy(string text, int speed = 50)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            foreach (char c in text)
            {
                Console.Write(c);
                await Task.Delay(speed);
            }
            Console.WriteLine("\n\t-----");
            await Task.Delay(1500);
            Console.ResetColor();
        }

        // Don't forget. ASCII is only for the player, emojis are for others.
        //ABORT!!!! EMOJIS DOESN'T WORK!
        public static async Task Introduction(Player player)
        {
            await Narrator("Your story begins here.", 52);
            // Subject to change for Character creation ALSO needs to have a memory saving thing
            // Just so I don't have to re-input stuff. I mean I can just make it a constant and hard code it.
            await ControlledText("Hello, adventurer!\nWell, I'm your guide for now in this forest. ");
            await ControlledText("What is your name, adventurer?");
            player.askName();
            await ControlledText($"Ah, {player.name}, rolls of the tongue!");

        }
        public static async Task GoblinEncounter(Player player)
        {
            await Narrator($"and so, {player.name} and their companion ventures through the forest.");
            await Narrator($"As they trek at the luscious fauna. \nA goblin notices them!");
            await Narrator($"The goblin turns and glares at them before attacking {player.name}!");
            await Enemy($"!!!, SCREEEAK!");
            await player.playerOptions();
            //Insert dice roll for goblin damage to player.
            //Figure out how to make dice roll damage player and hostiles 

        }
    }
}