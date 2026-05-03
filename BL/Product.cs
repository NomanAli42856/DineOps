using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinessApplication.BL
{
    internal class Product
    {
        private string name;
        private string category;
        private int price;

        public Product(string name, string category, int price)
        {
            this.name = name;
            this.category = category;
            this.price = price;
        }

        public Product(string name, int price)
        {
            this.name = name;
            this.category = null;
            this.price = price;
        }

        public string getName()
        {
            return this.name;
        }

        public void setName(string name)
        {
            this.name = name;
        }

        public string getCategory()
        {
            return this.category;
        }

        public void setCategory(string category)
        {
            this.category=category;
        }

        public int getPrice()
        {
            return this.price;
        }

        public void setPrice(int price)
        {
            this.price = price;
        }

        public string toString()
        {
            return "[ Product Name : " + name +" Product Category : "+category+ " Product Price : " + price + " ]";
        }


    }
}
