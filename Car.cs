namespace Lab7;

public class Car
{
    public string Brand { get; private set; }
    
    private Engine _engine; 
    
    public GPSNavigator? Navigator { get; set; }
    public Driver? CurrentDriver { get; set; }

    public Car(string brand, int enginePower, string fuelType)
    {
        Brand = brand;
        _engine = new Engine(enginePower, fuelType); 
    }

    public void Drive()
    {
        if (CurrentDriver == null)
        {
            Console.WriteLine("Cannot drive without a driver!");
        }
        else
        {
            Console.WriteLine($"{CurrentDriver.Name} is driving this time!");
        }
    }

    public void GetFullCarInfo()
    {
        string carInfo = $"""
                         ========= CAR INFORMATION =========
                         Brand: {Brand}
                         Engine specifications: {_engine.GetEngineSpecs()}
                         """;
        Console.WriteLine(carInfo);
        if (CurrentDriver != null)
        {
            Console.WriteLine($"Driver: {CurrentDriver.Name}, {CurrentDriver.DrivingExperience} years of driving experience");
        }

        if (Navigator != null)
        {
            Console.WriteLine($"Navigator: {Navigator.GetStatus()}");
        }
    }
}