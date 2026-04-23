namespace Lab7;

public class Driver
{
    public string Name { get; private set; }
    public int DrivingExperience { get; private set; }

    public Driver(string name, int drivingExperience)
    {
        Name = name;
        DrivingExperience = drivingExperience;
    }
}