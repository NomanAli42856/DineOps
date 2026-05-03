using BussinessApplication.BL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinessApplication.UI
{
    internal class DriverUI
    {
        public static string signInterface()
        {
            Console.Clear();
            topHeader();
            string choice;
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine("1-       Signup");
            Console.WriteLine("2-       Signin");
            Console.WriteLine("3-       Exit");
            Console.Write("Enter your choice >>  ");
            choice = Console.ReadLine();
            Console.ForegroundColor = ConsoleColor.Black;
            return choice;
        }

        public static void topHeader()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("##########################################################");
            Console.WriteLine("####                                                  ####");
            Console.WriteLine("####                                                  ####");
            Console.WriteLine("####            RESTAURANT MANAGMENT SYSTEM           ####");
            Console.WriteLine("####                                                  ####");
            Console.WriteLine("####                                                  ####");
            Console.WriteLine("##########################################################");
        }

        public static void welcomeMenu()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("  $$\\      $$\\           $$\\                   ");
            Console.WriteLine("  $$ | $\\  $$ |          $$ |                     ");
            Console.WriteLine("  $$ |$$$\\ $$ | $$$$$$\\  $$ | $$$$$$$\\  $$$$$$\\  $$$$$$\\$$$$\\   $$$$$$\\  ");
            Console.WriteLine("  $$ $$ $$\\$$ |$$  __$$\\ $$ |$$  _____|$$  __$$\\ $$  _$$  _$$\\ $$  __$$\\ ");
            Console.WriteLine("  $$$$  _$$$$ |$$$$$$$$ |$$ |$$ /      $$ /  $$ |$$ / $$ / $$ |$$$$$$$$ | ");
            Console.WriteLine("  $$$  / \\$$$ |$$   ____|$$ |$$ |      $$ |  $$ |$$ | $$ | $$ |$$   ____| ");
            Console.WriteLine("  $$  /   \\$$ |\\$$$$$$$\\ $$ |\\$$$$$$$\\ \\$$$$$$  |$$ | $$ | $$ |\\$$$$$$$\\  ");
            Console.WriteLine("  \\__/     \\__| \\_______|\\__| \\_______| \\______/ \\__| \\__| \\__| \\_______| ");
            Console.WriteLine();
            pressAnyKey();
        }

        public static string managerInterface()
        {
            Console.Clear();
            topHeader();
            string choice;
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("   Manager Interface  ");
            Console.WriteLine("-----------------------");
            Console.WriteLine("1-       Add new dish");
            Console.WriteLine("2-       Delete dish");
            Console.WriteLine("3-       Update price");
            Console.WriteLine("4-       Add deal");
            Console.WriteLine("5-       Update deal price");
            Console.WriteLine("6-       Delete deal");
            Console.WriteLine("7-       Add cold drink");
            Console.WriteLine("8-       Update cold drink price");
            Console.WriteLine("9-       View comments");
            Console.WriteLine("10-      View previous Bills");
            Console.WriteLine("11-      View all Users");
            Console.WriteLine("12-      View all items");
            Console.WriteLine("13-      Back");
            Console.Write("Enter your choice : ");
            choice = Console.ReadLine();
            Console.ForegroundColor = ConsoleColor.Black;
            return choice;
        }

        public static string customerInterface()
        {
            Console.Clear();
            topHeader();
            string choice;
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("   Customer Interface  ");
            Console.WriteLine("-----------------------");
            Console.WriteLine("1-       View Menu");
            Console.WriteLine("2-       Give order");
            Console.WriteLine("3-       View deals");
            Console.WriteLine("4-       Order deals");
            Console.WriteLine("5-       View cold drinks");
            Console.WriteLine("6-       Order cold drink");
            Console.WriteLine("7-       View bill");
            Console.WriteLine("8-       Feedback");
            Console.WriteLine("9-       Back");
            Console.Write("Enter your choice : ");
            choice = Console.ReadLine();
            Console.ForegroundColor = ConsoleColor.Black;
            return choice;
        }

        public static void pressAnyKey()
        {
            Console.Write("Enter any key to go back >> ");
            Console.ReadKey();
        }

        public static void SuccessMessage(string message)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(message + " Sucessfully!");
            Console.ForegroundColor = ConsoleColor.Black;
        }

        public static void message(string message)
        {
            Console.WriteLine(message);
        }

        public static string userInput(string message)
        {
            Console.Write("Enter " + message + " : ");
            return Console.ReadLine();
        }

        public static void optionMenu(string message)
        {
            Console.Clear();
            topHeader();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\t  ---------------------------------------");
            Console.WriteLine("\t          " + message + " Menu");
            Console.WriteLine("\t  ---------------------------------------");
            Console.ForegroundColor = ConsoleColor.Black;
        }
    }
}
