using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task5
{
    internal class Smartphone : ElectronicDevice
    {
        // Constructor that calls base class constructor
        public Smartphone(string brand, double price) : base(brand, price)
        {
        }

        // Extra method specific to Smartphone
        public void EnableCamera()
        {
            Console.WriteLine($"{Brand} smartphone camera enabled.");
        }

        // Overriding abstract method to display smartphone details
        public override void ShowInfo()
        {
            Console.WriteLine("---- Smartphone Details ----");
            Console.WriteLine($"Brand: {Brand}");
            Console.WriteLine($"Price: {Price}");
        }
    }
}
