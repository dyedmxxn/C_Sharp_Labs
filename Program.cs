using System;

namespace Lab7
{
    class Program
    {
        static void Main(string[] args)
        {
            Car myCar = new Car("Toyota Camry", 200, "Petrol");

            Console.WriteLine("=== Initial Car State (Empty) ===");
            myCar.GetFullCarInfo();
            myCar.Drive();
            Console.WriteLine();
            
            Console.WriteLine("=== Car State (With Driver and GPS) ===");
            Driver firstDriver = new Driver("John", 3);
            GPSNavigator firstGps = new GPSNavigator("Garmin Drive", "Europe, North America");
            
            myCar.CurrentDriver = firstDriver;
            myCar.Navigator = firstGps;
            
            myCar.GetFullCarInfo();
            myCar.Drive();
            Console.WriteLine();

            Console.WriteLine("=== Swapping Driver and GPS ===");
            Driver secondDriver = new Driver("Alice", 10);
            GPSNavigator secondGps = new GPSNavigator("TomTom GO", "World Map");

            myCar.CurrentDriver = secondDriver;
            myCar.Navigator = secondGps;

            myCar.GetFullCarInfo();
            myCar.Drive();
        }
    }
}