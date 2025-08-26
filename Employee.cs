using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace niravsir
{
    internal class Employee1
    {
        int Id;
        string Name;
        int sal;

        public void Employee1() { }

        public void showdata()
        {
            Console.WriteLine("Employee id:" + Id);
            Console.WriteLine("Employye Name"+Name);
            console.WriteLine("Employye Sakary"+sal);
        }

        internal class Employee 
        { 
            public static void Main(string[]args)
            {
                int id = Convert.ToInt32(args[0]);
                string Name=args[1];
                int sal = Convert.ToInt32(args[2]);


                Console.WriteLine("Cmd args" + id);
                Console.WriteLine("")

            }
        }
        
    }
}
