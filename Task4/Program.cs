namespace Task4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Create objects
            Vehicle myCar = new Car();
            Vehicle myBike = new Bike();

            // --- Car ---
            myCar.Display();
            myCar.StartEngine();
            myCar.StopEngine();

            Console.WriteLine();

            // --- Bike ---
            myBike.Display();
            myBike.StartEngine();
            myBike.StopEngine();
        }
    }
}
