using BussinessApplication.BL;
using BussinessApplication.DL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinessApplication.UI
{
    internal class OrderUI
    {
        public static Order takeInputForOrder()
        {
            Console.Write("Enter item : ");
            string item = Console.ReadLine();
            if(ProductDL.validation(item))
            {
                Console.Write("Enter quantity : ");
                string quantity = Console.ReadLine();
                if (Validation.isValidPrice(quantity))
                {
                    Order o = new Order(item, int.Parse(quantity));
                    return o;
                }
                else
                {
                    Console.Write("Invalid Quantity!");
                }
            }
            else
            {
                Console.WriteLine("You have ordered an invalid dish.");
            }
            return null;
        }

        public static Order takeInputForDeal()
        {
            Console.Write("Enter Deal Number : ");
            string item = Console.ReadLine();
            if (Validation.isValidDeal(item))
            {
                Console.Write("Enter quantity : ");
                string quantity = Console.ReadLine();
                if (Validation.isValidPrice(quantity))
                {
                    Order o = new Order(item, int.Parse(quantity));
                    return o;
                }
                else
                {
                    Console.Write("Invalid Quantity!");
                }
            }
            else
            {
                Console.WriteLine("Invalid Deal Number.");
            }
            return null;
        }
    }
}
