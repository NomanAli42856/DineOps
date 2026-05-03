using BussinessApplication.BL;
using BussinessApplication.DL;
using BussinessApplication.UI;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace BussinessApplication
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.BackgroundColor = ConsoleColor.White;
            if (CustomerDL.readDataForCustomers("CustomerData.txt") && PersonDL.readDataForUsers("Users.txt") && ProductDL.readDataForProducts("Products.txt"))
                DriverUI.SuccessMessage("Data Loaded");
            else
                DriverUI.message("Data Loading Error");
            DriverUI.pressAnyKey();
            DriverUI.welcomeMenu();
            DriverUI.topHeader();
            string choice = "0";
            while(choice != "3")
            {
                choice = DriverUI.signInterface();
                if(choice == "1")
                {
                    DriverUI.optionMenu("Signup");
                    Person p = PersonUI.takeInputForPerson();
                    if(p != null )
                    {
                        PersonDL.addPersonInList(p);
                        PersonDL.storeUsersInFile("Users.txt",p);
                        DriverUI.SuccessMessage("Signed Up");
                        DriverUI.pressAnyKey();
                    }
                }
                else if(choice == "2")
                {
                    DriverUI.optionMenu("Signin");
                    Person p = PersonUI.takeInputForPersonWithoutRole();
                    Person pe = PersonDL.signin(p);
                    if(pe != null && pe.getRole() == "customer")
                    {
                        Customer per = (Customer)pe;
                        per.clearOrderList();
                        string cChoice = "0";
                        while(cChoice != "9")
                        {
                            cChoice = DriverUI.customerInterface();
                            if (cChoice == "1")
                            {
                                DriverUI.optionMenu("Dishes");
                                DriverUI.message("  Dishes        Prices  ");
                                ProductDL.dishesMenu();
                                DriverUI.pressAnyKey();
                            }
                            else if (cChoice == "2")
                            {
                                string option = "y";
                                DriverUI.optionMenu("Dishes Order");
                                while (option == "y")
                                {
                                    Order o = OrderUI.takeInputForOrder();
                                    if (o != null)
                                    {
                                        per.addOrder(o);
                                    }
                                    option = DriverUI.userInput("y to add more dish");
                                }                               
                                DriverUI.SuccessMessage("Order given");
                                DriverUI.pressAnyKey();
                            }
                            else if (cChoice == "3")
                            {
                                DriverUI.optionMenu("Deals");
                                ProductDL.viewDeals();
                                DriverUI.pressAnyKey();
                            }
                            else if (cChoice == "4")
                            {
                                DriverUI.optionMenu("Deals Order");
                                Order o = OrderUI.takeInputForDeal();
                                if (o != null)
                                {
                                    per.addOrder(o);
                                    DriverUI.SuccessMessage("Deal Ordered");
                                }
                                DriverUI.pressAnyKey();
                            }
                            else if (cChoice == "5")
                            {
                                DriverUI.optionMenu("Coldrink");
                                DriverUI.message("  Colddrinks      Prices  ");
                                ProductDL.coldDrinkMenu();
                                DriverUI.pressAnyKey();
                            }
                            else if (cChoice == "6")
                            {
                                DriverUI.optionMenu("Colddrink Order");
                                Order o = OrderUI.takeInputForOrder();
                                if (o != null)
                                {
                                    per.addOrder(o);
                                    DriverUI.SuccessMessage("Cold Drink Ordered");
                                }                               
                                DriverUI.pressAnyKey();
                            }
                            else if (cChoice == "7")
                            {
                                DriverUI.optionMenu("Bill");
                                DriverUI.message("  Items        Quantity       Price  \n");                      
                                DriverUI.message("\n  Total bill : " + per.calculateBill());
                                DriverUI.pressAnyKey();
                            }
                            else if (cChoice == "8")
                            {
                                DriverUI.optionMenu("Feedback");
                                string comment = DriverUI.userInput("comment");
                                per.setComment(comment);
                                DriverUI.message("Thanks for your feedback");
                                DriverUI.pressAnyKey();
                            }
                            else if (cChoice == "9")
                            {
                                CustomerDL.storeCustomersDataInFile(per,"CustomerData.txt");
                            }
                            else
                            {
                                DriverUI.message("Invalid Choice!");
                            }                            
                        }
                    }
                    else if(pe != null && pe.getRole() == "manager")
                    {
                        string mChoice = "0";
                        while(mChoice != "13")
                        { 
                            mChoice = DriverUI.managerInterface();
                            if(mChoice == "1")
                            {
                                DriverUI.optionMenu("Add dish");
                                Product P = ProductUI.takeInputForProduct();
                                if(P != null)
                                {
                                    ProductDL.addProductInList(P);
                                    DriverUI.SuccessMessage("Dish Added");
                                } 
                                DriverUI.pressAnyKey();
                            }
                            else if(mChoice == "2")
                            {
                                DriverUI.optionMenu("Delete dish");
                                string dish = DriverUI.userInput("dish name");
                                if (ProductDL.deleteProduct(dish))
                                {
                                    DriverUI.SuccessMessage("Dish Deleted");
                                }
                                else
                                {
                                    DriverUI.message("Invalid dish!");
                                }
                                DriverUI.pressAnyKey();
                            }
                            else if(mChoice == "3")
                            {
                                DriverUI.optionMenu("Update Price");
                                Product P = ProductUI.takeInputForProductWithoutCategory();
                                if(P != null)
                                {
                                    if (ProductDL.updatePrice(P))
                                    {
                                        DriverUI.SuccessMessage("Price Updated");
                                    }
                                    else
                                    {
                                        DriverUI.message("Invalid dish!");
                                    }
                                }                               
                                DriverUI.pressAnyKey();
                            }
                            else if(mChoice == "4")
                            {
                                DriverUI.optionMenu("Add deal");
                                Product P = ProductUI.takeInputForProduct();
                                if (P != null)
                                {
                                    ProductDL.addProductInList(P);
                                    DriverUI.SuccessMessage("Deal Added");
                                }
                                DriverUI.pressAnyKey();
                            }
                            else if(mChoice == "5")
                            {
                                DriverUI.optionMenu("Update deal Price");
                                Product P = ProductUI.takeInputForProductWithoutCategory();
                                if (Validation.isValidDeal(P.getName()))
                                {
                                    ProductDL.updatePrice(P);
                                    DriverUI.SuccessMessage("Price Updated");
                                }
                                else
                                {
                                    DriverUI.message("Invalid deal!");
                                }
                                DriverUI.pressAnyKey();
                                DriverUI.pressAnyKey();
                            }
                            else if(mChoice == "6")
                            {
                                DriverUI.optionMenu("Delete deal");
                                string deal = DriverUI.userInput("deal number ");
                                if (Validation.isValidDeal(deal))
                                {
                                    ProductDL.deleteProduct(deal);
                                    DriverUI.SuccessMessage("Deal Deleted");
                                }
                                else
                                {
                                    DriverUI.message("Invalid deal!");
                                }
                                DriverUI.pressAnyKey();
                            }
                            else if(mChoice == "7")
                            {
                                DriverUI.optionMenu("Add cold drink");
                                Product P = ProductUI.takeInputForProduct();
                                if (P != null)
                                {
                                    ProductDL.addProductInList(P);
                                    DriverUI.SuccessMessage("Cold Drink Added");
                                }
                                DriverUI.pressAnyKey();
                            }
                            else if(mChoice == "8")
                            {
                                DriverUI.optionMenu("Update cold drink price");
                                Product P = ProductUI.takeInputForProductWithoutCategory();
                                if (P != null)
                                {
                                    if (ProductDL.updatePrice(P))
                                    {
                                        DriverUI.SuccessMessage("Price Updated");
                                    }
                                    else
                                    {
                                        DriverUI.message("Invalid Cold Drink!");
                                    }
                                }
                                DriverUI.pressAnyKey();
                            }
                            else if(mChoice == "9")
                            {
                                DriverUI.optionMenu("Comments");
                                PersonDL.viewComments();
                                DriverUI.pressAnyKey();
                            }
                            else if(mChoice== "10")
                            {
                                DriverUI.optionMenu("Previous Customers Data");
                                DriverUI.message("  Customer Name     \t   Bills  ");
                                PersonDL.viewPreviousCustomersData();
                                string nam = DriverUI.userInput("name to get full information");
                                Customer pers = PersonDL.returnPerson(nam);
                                if(p != null)
                                {
                                    pers.calculateBill();
                                }
                                DriverUI.pressAnyKey();
                            }
                            else if (mChoice == "11")
                            {
                                DriverUI.optionMenu("View users");
                                DriverUI.message("  Users               Passwords  ");
                                PersonDL.allUsers();
                                DriverUI.pressAnyKey();
                            }
                            else if(mChoice == "12")
                            {
                                DriverUI.optionMenu("View all items");
                                DriverUI.message("  Products        Prices  ");
                                ProductDL.allItems();
                                DriverUI.pressAnyKey();
                            }
                            else if(mChoice == "13") { break; }
                            else
                            {
                                DriverUI.message("Invalid Choice!");
                                DriverUI.pressAnyKey();
                            }   
                            ProductDL.storeProductsInFile("Products.txt");
                        }
                    }
                    else
                    {
                        DriverUI.message("Wrong Credentials !");
                        DriverUI.pressAnyKey();
                    }
                }
                else if(choice == "3") { break; }
                else
                {
                    DriverUI.message("Invalid Choice!");
                    DriverUI.pressAnyKey();
                }                   
            }
        }
    }
}
