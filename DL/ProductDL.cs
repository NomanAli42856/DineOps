using BussinessApplication.BL;
using BussinessApplication.UI;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace BussinessApplication.DL
{
    internal class ProductDL
    {
        public static List<Product> products = new List<Product>();

        public static void addProductInList(Product product)
        {
            products.Add(product);
        }

        public static bool validation(string dish)
        {
            foreach (var j in products)
            {
                if (dish == j.getName())
                {
                    return true;
                }
            }
            return false;
        }

        public static Product returnProduct(string dish)
        {
            int k = 1;
            foreach (var j in products)
            {
                if(dish.Length == 1)
                {
                    if(int.Parse(dish) == k)
                    {
                        return j;
                    }
                }
                if (dish == j.getName())
                {
                    return j;
                }
                if(j.getCategory() == "deal")
                {
                    k++;
                }
            }
            return null;
        }

        public static bool deleteProduct(string dish)
        {
            int k = 1;
            foreach(var j in products)
            {                
                if (dish.Length == 1)
                {
                    if (int.Parse(dish) == k)
                    {
                        products.Remove(j);
                        return true;
                    }
                }
                if (dish == j.getName())
                {
                    products.Remove(j);
                    return true;
                }
                if (j.getCategory() == "deal")
                {
                    k++;
                }
            }
            return false;
        }

        public static bool updatePrice(Product p)
        {
            int k = 1;
            foreach (var j in products)
            {
                if (p.getName().Length == 1)
                {
                    if (int.Parse(p.getName()) == k)
                    {
                        j.setPrice(p.getPrice());
                        return true;
                    }
                }
                if (p.getName() == j.getName())
                {
                    j.setPrice(p.getPrice());
                    return true;
                }
                if (j.getCategory() == "deal")
                {
                    k++;
                }
            }
            return false;
        }

        public static void dishesMenu()
        {
            foreach (var i in products)
            {
                if(i.getCategory() == "food")
                {
                    ProductUI.printProduct(i);
                }                
            }
        }

        public static void viewDeals()
        {
            int j = 0;
            foreach(var i in products)
            {
                if (i.getCategory() == "deal")
                {
                    ProductUI.printDeal(i,j);
                    j++;
                }
            }
        }

        public static void coldDrinkMenu()
        {
            foreach (var i in products)
            {
                if (i.getCategory() == "drink")
                {
                    ProductUI.printProduct(i);
                }
            }
        }


        public static void allItems()
        {
            dishesMenu();
            coldDrinkMenu();
            viewDeals();
        }


        public static bool readDataForProducts(string path)
        {
            string record;
            if (File.Exists(path))
            {
                StreamReader fileVariable = new StreamReader(path);
                while ((record = fileVariable.ReadLine()) != null)
                {
                    string[] splittedString = record.Split(',');
                    string dish = splittedString[0];
                    string category = splittedString[1];
                    int price = int.Parse(splittedString[2]);
                    Product p = new Product(dish,category,price);
                    products.Add(p);
                }
                fileVariable.Close();
                return true;
            }
            return false;

        }


        public static void storeProductsInFile(string path)
        {
            StreamWriter fileVariable = new StreamWriter(path);
            foreach (var i in products)
            {
                fileVariable.WriteLine(i.getName() + "," + i.getCategory() + "," + i.getPrice());
            }           
            fileVariable.Flush();
            fileVariable.Close();
        }

        public static int totalDeals()
        {
            int j = 0;
            foreach (var i in products)
            {
                if (i.getCategory() == "deal")
                {
                    j++;
                }
            }
            return j;
        }


    }
}
