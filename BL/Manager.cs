using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinessApplication.BL
{
    internal class Manager : Person
    {
        private string experience;
        public Manager(string name, string password, string role,string experience) : base(name, password, role)
        {
            this.experience = experience;
        }

        public string getExperience()
        {
            return this.experience;
        }

        public void setExperience(string experience)
        {
            this.experience = experience;
        }

        public override string toString()
        {
            return base.toString() + " [ Experience : " + experience + " ]";
        }

        public override void writeData(string path)
        {
            StreamWriter fileVariable = new StreamWriter(path, true);
            fileVariable.WriteLine(name + "," + password + "," + role + ","+experience);
            fileVariable.Flush();
            fileVariable.Close();
        }
    }
}
