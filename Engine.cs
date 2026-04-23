namespace Lab7;

public class Engine
{
    public int Power { get; private set; }
    public string FuelType { get; private set; }

    public Engine(int power, string fuelType)
    {
        Power = power;
        FuelType = fuelType;
    }

    public string GetEngineSpecs()
    {
        return $"This car has {Power} horse power and uses {FuelType} as its fuel.";
    }
}