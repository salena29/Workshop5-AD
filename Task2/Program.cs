namespace Task2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Car object
            Car car = new Car
            {
                Brand = "Toyota",
                Speed = 200,
                Seats = 5
            };

            // Motorcycle object
            Motorcycle bike = new Motorcycle
            {
                Brand = "Yamaha",
                Speed = 160,
                Type = "Sport"
            };

            // Car
            car.Start();
            car.DisplayInfo();
            car.Stop();

            Console.WriteLine();

            // Motorcycle
            bike.Start();
            bike.DisplayInfo();
            bike.Stop();
        }
    }
}
