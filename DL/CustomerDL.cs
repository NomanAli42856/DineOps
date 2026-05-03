using BussinessApplication.BL;
using BussinessApplication.UI;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace BussinessApplication.DL
{
    internal class CustomerDL
    {
        public static List<Customer> customers = new List<Customer>();

        public static void addCustomerInList(Customer customer)
        {
            customers.Add(customer);
        }

        public static Customer isCustomerPresent(string  customerName)
        {
            foreach(var i in customers)
            {
                if (customerName == i.getName())
                {
                    return i;
                }
            }
            return null;

        }

        public static bool isCustomerPresent(Person customer)
        {
            foreach (var i in customers)
            {
                if (customer.getName() == i.getName())
                {
                    return true;
                }
            }
            return false;

        }

        public static void storeCustomersDataInFile(Customer per,string path)
        {
            if (File.Exists(path))
            {
                StreamWriter fileVariable = new StreamWriter(path, true);
                fileVariable.Write(per.getName()+","+per.getBill() + "," + per.getComment()+",");
                int len = per.getOrdersList().Count-1;
                int j = 0;
                foreach(var i in per.getOrdersList())
                {
                    if (j < len)
                        fileVariable.Write(i.getItem() + ";" + i.getQuantity()+":");
                    else if(j == len)
                        fileVariable.Write(i.getItem() + ";" + i.getQuantity());
                    j++;
                }
                fileVariable.WriteLine();
                fileVariable.Flush();
                fileVariable.Close();
            }
        }

        public static bool readDataForCustomers(string path)
        {
            string record;
            if (File.Exists(path))
            {
                StreamReader fileVariable = new StreamReader(path);
                while ((record = fileVariable.ReadLine()) != null)
                {
                    string[] splittedString = record.Split(',');
                    string name = splittedString[0];
                    int bill = int.Parse(splittedString[1]);
                    string comment = splittedString[2];
                    string[] orders= splittedString[3].Split(':'); 
                    Customer c = new Customer(name,bill, comment);
                    foreach(string i in orders)
                    {
                        string[] order = i.Split(';');
                        Order o = new Order(order[0], int.Parse(order[1]));
                        c.addOrder(o);
                    }
                    addCustomerInList(c);
                }
                fileVariable.Close();
                return true;
            }
            return false;
        }
    }
}
