using BussinessApplication.BL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinessApplication.UI
{
    internal class CustomerUI
    {
        public static Customer takeInputForCustomer(Person p)
        {
            Console.Write("Enter Contact No : ");
            string contactNo = Console.ReadLine();
            Console.Write("Enter Address : ");
            string address = Console.ReadLine();
            if (contactNo != null && address != null)
            {
                Customer c = new Customer(p.getName(), p.getPassword(), p.getRole(),contactNo,address);
                return c;
            }
            return null;
        }

        public static void writeData(string dish,int quantity,int price)
        {
            Console.WriteLine("  " + dish + "    " + "\t" + "   " + quantity + "   " + "      " + "\t" + price);
        }

        public static void writeDiscount(double dis)
        {
            Console.WriteLine();
            Console.WriteLine("  Discount : " +  dis);
        }
    }
}
