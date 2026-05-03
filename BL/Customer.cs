using BussinessApplication.DL;
using BussinessApplication.UI;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinessApplication.BL
{
    internal class Customer : Person
    {
        private string contactNumber;
        private string address;
        private List<Order> orders;
        private int bill;
        private string comment;


        public Customer(string name,string password,string role,string contactNumber, string address) : base(name,password,role)
        {
            this.contactNumber = contactNumber;
            this.address = address;
            orders = new List<Order>();
            this.bill = 0;
            this.comment = "No Comment";
        }

        public Customer(string name,int bill,string comment) : base(name)
        {
            this.bill = bill;
            this.comment = comment;
            orders = new List<Order>();
        }

        public void addOrder(Order order)
        {
            orders.Add(order);
        }

        public void clearOrderList()
        {
            orders.Clear(); 
        }

        public string getContactNumber()
        {
            return this.contactNumber;
        }
        public void setContactNumber(string contactNumber)
        {
            this.contactNumber = contactNumber;
        }

        public string getAddress()
        {
            return this.address;
        }

        public void setAddress(string address)
        {
            this.address = address;
        }

        public List<Order> getOrdersList()
        {
            return this.orders;
        }

        public void setOrderList(List<Order> ordersList)
        {
            this.orders = ordersList;
        }

        public int getBill()
        {
            return this.bill;
        }

        public void setBill(int bill)
        {
            this.bill = bill;
        }

        public string getComment()
        {
            return this.comment;
        }

        public void setComment(string comment)
        {
            this.comment = comment;
        }

        public override string toString()
        {
            return base.toString() + " [ Contact Number : " + contactNumber + " Address : " + address + " Bill : "+bill+" Comment : "+ comment+ " ]";
        }

        public override void writeData(string path)
        {
            StreamWriter fileVariable = new StreamWriter(path, true);
            fileVariable.WriteLine(name + "," + password + "," + role + "," + contactNumber + "," + address);
            fileVariable.Flush();
            fileVariable.Close();
        }

        public int calculateBill()
        {
            int bill = 0;
            foreach (Order order in this.orders)
            {
                Product p = ProductDL.returnProduct(order.getItem());
                if(p != null)
                {
                    int itemPrice = p.getPrice() * order.getQuantity();
                    bill += itemPrice;
                    if(order.getItem().Length > 2)
                    {
                        CustomerUI.writeData(order.getItem(), order.getQuantity(),p.getPrice());
                    }
                    else if(order.getItem().Length == 1)
                    {
                        CustomerUI.writeData("Deal "+order.getItem(), order.getQuantity(), p.getPrice());
                    }
                }
            }
            if(bill >= 500)
            {
                CustomerUI.writeDiscount(bill*0.05);
            }
            else if(bill >= 1200)
            {
                CustomerUI.writeDiscount(bill * 0.10);
            }
            else
            {
                CustomerUI.writeDiscount(bill * 0.15);
            }
            this.bill = bill;
            return bill;
        }
    }
}
