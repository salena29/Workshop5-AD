using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task2
{
    internal class Motorcycle : Vehicle
    {
        public string Type { get; set; }  // unique field

        public override void DisplayInfo()
        {
            base.DisplayInfo();  // reuse base class method
            Console.WriteLine($"Type: {Type}");
        }
    }
}
