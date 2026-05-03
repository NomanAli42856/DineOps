using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinessApplication.BL
{
    internal class Order
    {
        private string item;
        private int quantity;

        public Order(string item, int quantity)
        {
            this.item = item;
            this.quantity = quantity;
        }

        public string getItem()
        {
            return this.item;
        }

        public void setItem(string item)
        {
            this.item = item;
        }

        public int getQuantity()
        {
            return this.quantity;
        }

        public void setQuantity(int quantity)
        {
            this.quantity = quantity;
        }

        public string toString()
        {
            return " [ Item : " + item + " Quantity : " + quantity + " ]";
        }
    }
}
