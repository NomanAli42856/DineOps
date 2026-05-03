using BussinessApplication.BL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinessApplication.UI
{
    internal class ManagerUI
    {
        public static Manager takeInputForManager(Person p)
        {
            Console.Write("Enter Experience : ");
            string experience = Console.ReadLine();
            Console.Write("Enter Address : ");
            string address = Console.ReadLine();
            if (experience != null)
            {
                Manager c = new Manager(p.getName(), p.getPassword(), p.getRole(),experience);
                return c;
            }
            return null;
        }
    }
}
