using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task5
{
    internal class Laptop : ElectronicDevice
    {
        // Constructor that calls base class constructor
        public Laptop(string brand, double price) : base(brand, price)
        {
        }

        // Extra method specific to Laptop
        public void TurnOnBattery()
        {
            Console.WriteLine($"{Brand} laptop battery is now ON.");
        }

        // Overriding abstract method to display laptop details
        public override void ShowInfo()
        {
            Console.WriteLine("---- Laptop Details ----");
            Console.WriteLine($"Brand: {Brand}");
            Console.WriteLine($"Price: {Price}");
        }
    }
}
