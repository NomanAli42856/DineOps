using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinessApplication.BL
{
    internal class Person
    {
        protected string name;
        protected string password;
        protected string role;

        public Person(string name, string password,string role)
        {
            this.name = name;
            this.password = password;
            this.role = role;
        }

        public Person(string name)
        {
            this.name=name;
        }

        public Person(string name, string password)
        {
            this.name = name;
            this.password = password;
            this.role = null;
        }

        public string getName()
        {
            return this.name;
        }

        public void setName(string name)
        {
            this.name = name;
        }

        public string getPassword()
        {
            return this.password;
        }

        public void setPassword(string password)
        {
            this.password = password;
        }

        public string getRole()
        {
            return this.role;
        }

        public void setRole(string role)
        {
            this.role = role;
        }

        public virtual string toString()
        {
            return "[ Name : " + name + " Password : " + password + " Role : " + role + "]";
        }

        public virtual void writeData(string path)
        {
            StreamWriter fileVariable = new StreamWriter(path, true);
            fileVariable.WriteLine(name + "," + password + "," + role);
            fileVariable.Flush();
            fileVariable.Close();
        }
    }
}
