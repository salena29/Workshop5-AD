using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task3
{
    internal class Teacher
    {
        // Property
        public string Name { get; set; }

        // Virtual method that can be overridden
        public virtual void Teaching()
        {
            Console.WriteLine("Teacher teaches in English");
        }

        // Sealed method - cannot be overridden by child classes
        public void SalaryInfo()
        {
            Console.WriteLine($"{Name}'s salary is 45,000");
        }
    }
}
