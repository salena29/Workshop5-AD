namespace Task5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Create store
            ElectronicsStore store = new ElectronicsStore();

            // Create devices
            Laptop laptop = new Laptop("Acer", 67000);
            Smartphone phone = new Smartphone("Redmi", 55000);

            // Add to store
            store.AddDevice(laptop);
            store.AddDevice(phone);

            // Display all details
            store.ShowAllDeviceDetails();
        }
    }
}
