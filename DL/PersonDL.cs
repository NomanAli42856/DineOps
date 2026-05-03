using BussinessApplication.BL;
using BussinessApplication.UI;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinessApplication.DL
{
    internal class PersonDL
    {
        public static List<Person> persons = new List<Person>();

        public static void addPersonInList(Person person)
        {
            persons.Add(person);
        }

        public static bool isValidUserName(string userName)
        {
            foreach (var i in persons)
            {
                if (userName == i.getName())
                {
                    return false;
                }
            }
            return true;
        }

        public static Person signin(Person p)
        {
            foreach (var i in persons)
            {
                if (i.getName() == p.getName() && i.getPassword() == p.getPassword())
                {
                    return i;
                }
            }
            return null;
        }

        public static bool readDataForUsers(string path)
        {
            string record;
            if (File.Exists(path))
            {
                StreamReader fileVariable = new StreamReader(path);
                while ((record = fileVariable.ReadLine()) != null)
                {
                    string[] splittedString = record.Split(',');
                    string name = splittedString[0];
                    string password = splittedString[1];
                    string role = splittedString[2];
                    if(role == "customer")
                    {
                        string contactNo = splittedString[3];
                        string address = splittedString[4];
                        Customer C = new Customer(name, password,role, contactNo, address);
                        Customer c = CustomerDL.isCustomerPresent(name);
                        if(c != null)
                        {
                            C.setBill(c.getBill());
                            C.setComment(c.getComment());
                            C.setOrderList(c.getOrdersList());
                        }
                        persons.Add(C);
                    }
                    else if(role == "manager")
                    {
                        string experience = splittedString[3];
                        Manager m = new Manager(name, password,role, experience);
                        persons.Add(m);
                    }
                }
                fileVariable.Close();
                return true;
            }
            return false;
        }

        public static void storeUsersInFile(string path,Person p)
        {
            if (File.Exists(path))
            {
                p.writeData(path);
            }

        }

        public static Customer returnPerson(string name)
        {
            foreach (Person p in persons)
            {
                if (name == Validation.namFromId(p.getName()))
                {
                    return (Customer)p;
                }
            }
            return null;
        }

        public static void viewComments()
        {
            foreach(var i in persons)
            {
                if(i.getRole()=="customer")
                {
                    Customer j = (Customer)i;
                    PersonUI.writeComment(Validation.namFromId(j.getName()) + "\t" +j.getComment());
                }
            }
        }

        public static void allUsers()
        {
            foreach (var i in persons)
            {
                PersonUI.writeComment(i.toString());
            }
        }

        public static void viewPreviousCustomersData()
        {
            foreach (var i in persons)
            {
                if (i.getRole() == "customer")
                {
                    Customer j = (Customer)i;
                    string name = Validation.namFromId(j.getName());
                    if(name.Length < 5)
                    {
                        name += "  ";
                    }
                    PersonUI.writeComment("      "+ name + "     \t   " + j.getBill());
                }
            }
        }
    }
}
