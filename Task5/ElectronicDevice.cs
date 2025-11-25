using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task5
{
    internal abstract class ElectronicDevice
    {
        // Private fields
        private string brand;
        private double price;

        // Public properties (Encapsulation)
        public string Brand
        {
            get { return brand; }
            set { brand = value; }
        }

        public double Price
        {
            get { return price; }
            set
            {
                if (value > 0)
                    price = value;
                else
                    Console.WriteLine("Price must be greater than 0.");
            }
        }

        // Constructor to initialize fields
        public ElectronicDevice(string brand, double price)
        {
            this.brand = brand;
            this.price = price;
        }

        // Abstract method
        public abstract void ShowInfo();
    }
}
