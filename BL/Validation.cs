using BussinessApplication.DL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinessApplication.BL
{
    internal class Validation
    {
        public static bool isValidRole(string role)
        {
            bool flag = false;
            if (role == "manager" || role == "customer")
            {
                flag = true;
            }
            return flag;
        }

        public static string namFromId(string id)
        {
            int i = 0;
            string nam = "";
            while (id[i] != '@')
            {
                nam = nam + id[i];
                i++;
            }
            return nam;
        }
        public static bool isValidName(string name)
        {
            bool flag = false;
            int comma = 0;
            int len = name.Length;
            string nam = "", app = "", ext = "";
            int i = 0;
            while (name[i] != '@' && i < len - 1)
            {
                nam = nam + name[i];
                if (name[i] == ',')
                {
                    comma++;
                }
                i++;
            }
            int nameLength = nam.Length;
            while (name[i] != '.' && i < len - 1)
            {
                app = app + name[i];
                i++;
            }
            while (i < len)
            {
                ext = ext + name[i];
                i++;
            }
            if ((app == "@gmail" || app == "@facebook" || app == "@hotmail" || app == "@yahoo") && ext == ".com" && nameLength >= 1 && comma == 0)
            {
                flag = true;
            }
            return flag;

        }

        public static bool isValidPassword(string password)
        {
            bool flag = false;
            int len = password.Length;
            int countS = 0;
            int countL = 0;
            int comma = 0;
            if (len >= 5)
            {
                for (int i = 0; i < len; i++)
                {
                    if (password[i] >= 97 && password[i] <= 122)
                    {
                        countS++;
                    }
                    else if (password[i] >= 65 && password[i] <= 90)
                    {
                        countL++;
                    }
                    if (password[i] == ',')
                    {
                        comma++;
                    }
                }
                if (countS >= 1 && countL >= 1 && comma == 0)
                {
                    flag = true;
                }
            }
            return flag;

        }

        public static bool isValidChoice(string choice)
        {
            bool flag = false;
            int len = choice.Length;
            int count = 0;
            if (len <= 2 && len > 0)
            {
                for (int i = 0; i < len; i++)
                {
                    if (choice[i] >= 48 && choice[i] <= 57)
                    {
                        count++;
                    }
                }
                if (count >= len)
                {
                    flag = true;
                }
            }
            return flag;
        }

        public static bool isValidPrice(string price)
        {
            bool flag = false;
            int len = price.Length;
            int count = 0;
            if (len <= 9 && len > 0)
            {
                for (int i = 0; i < len; i++)
                {
                    if (price[i] >= 48 && price[i] <= 57)
                    {
                        count++;
                    }
                }
                if (count == len)
                {
                    flag = true;
                }
            }
            return flag;
        }

        public static bool isValidDeal(string deal)
        {
            bool flag = false;
            int len = deal.Length;
            if (len == 1 && deal[0] >= 48 && deal[0] <= (ProductDL.totalDeals() + 48))
            {
                flag = true;
            }
            return flag;

        }
    }
}
