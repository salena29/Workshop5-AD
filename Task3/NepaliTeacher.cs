using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task3
{
    internal class NepaliTeacher: Teacher
    {
        // Override Teaching method
        public override void Teaching()
        {
            Console.WriteLine("Teacher teaches in Nepali");
        }
    }
}
