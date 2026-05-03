using BussinessApplication.BL;
using BussinessApplication.DL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinessApplication.UI
{
    internal class PersonUI
    {
        public static Person takeInputForPerson()
        {
            Console.Write("Enter ID : ");
            string name = Console.ReadLine();
            if(PersonDL.isValidUserName(name))
            {
                if (Validation.isValidName(name))
                {
                    Console.Write("Enter Password : ");
                    string password = Console.ReadLine();
                    if (Validation.isValidPassword(password))
                    {
                        Console.Write("Enter Role : ");
                        string role = Console.ReadLine();
                        role = role.ToLower();
                        if (Validation.isValidRole(role))
                        {
                            Person p = new Person(name, password, role);
                            if (role == "manager")
                            {
                                Manager m = ManagerUI.takeInputForManager(p);
                                p = m;
                            }
                            else if (role == "customer")
                            {
                                Customer c = CustomerUI.takeInputForCustomer(p);
                                p = c;
                            }
                            return p;
                        }
                        else
                        {
                            DriverUI.message("Role can only be Manager or Customer.");
                        }
                    }
                    else
                    {
                        DriverUI.message("The password must contain atleast 5 digits");
                        DriverUI.message("Password must contain 1 small & 1 capital letter");
                        DriverUI.message("Password must not contain comma");
                    }
                }
                else
                {
                    DriverUI.message("User ID must be like gmail or facebook");
                    DriverUI.message("Samples : name@gmail.com \t name@facebook.com");
                    DriverUI.message("Username must not contain comma.");
                }
            }
            else
            {
                DriverUI.message("UserName already exists");
            }
            DriverUI.pressAnyKey();

            return null;
        }


        public static Person takeInputForPersonWithoutRole()
        {
            Console.Write("Enter ID : ");
            string name = Console.ReadLine();
            Console.Write("Enter Password : ");
            string password = Console.ReadLine();
            Person p = new Person(name, password);
            return p;
        }

        public static void writeComment(string comment)
        {
            Console.WriteLine(comment);
        }
    }
}
