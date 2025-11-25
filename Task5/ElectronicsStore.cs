using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task5
{
    internal class ElectronicsStore
    {
        // List to store ElectronicDevice objects
        private List<ElectronicDevice> devices = new List<ElectronicDevice>();

        // Method to add a device to the store
        public void AddDevice(ElectronicDevice device)
        {
            devices.Add(device);
        }

        // Method to remove a device from the store
        public void RemoveDevice(ElectronicDevice device)
        {
            devices.Remove(device);
        }

        // Method to show details of all devices
        public void ShowAllDeviceDetails()
        {
            foreach (var device in devices)
            {
                // Calls overridden ShowInfo() from child classes
                device.ShowInfo();

                // Downcasting to call child-specific methods
                if (device is Laptop laptop)
                {
                    laptop.TurnOnBattery();
                }
                else if (device is Smartphone phone)
                {
                    phone.EnableCamera();
                }

                Console.WriteLine(); // For spacing
            }
        }
    }
}
