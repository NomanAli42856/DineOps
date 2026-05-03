using BussinessApplication.BL;
using BussinessApplication.DL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinessApplication.UI
{
    internal class ProductUI
    {
        public static Product takeInputForProduct()
        {
            Console.Write("Enter Name : ");
            string name = Console.ReadLine();
            Console.Write("Enter Category : ");
            string category = Console.ReadLine();
            Console.Write("Enter Price : ");
            string tempPrice = Console.ReadLine();
            if(Validation.isValidPrice (tempPrice))
            {
                Product p = new Product(name, category,int.Parse(tempPrice));
                return p;
            }
            else
            {
                Console.WriteLine("Invalid Price");
            }
            return null;
        }

        public static Product takeInputForProductWithoutCategory()
        {
            Console.Write("Enter Name : ");
            string name = Console.ReadLine();
            if(ProductDL.validation(name))
            {
                Console.Write("Enter Price : ");
                string tempPrice = Console.ReadLine();
                if (Validation.isValidPrice(tempPrice))
                {
                    Product p = new Product(name, int.Parse(tempPrice));
                    return p;
                }
                else
                {
                    Console.WriteLine("Invalid Price");
                }
            }
            else
            {
                Console.WriteLine("Invalid Item");
            }
            return null;
        }

        public static void printProduct(Product p)
        {
            Console.WriteLine("  " + p.getName() + "    " + "\t" + p.getPrice());
        }

        public static void printDeal(Product p,int deal)
        {
            Console.WriteLine("Deal   " + (deal + 1));
            Console.WriteLine(p.getName());
            Console.WriteLine("Price : " + p.getPrice());
        }
    }
}
