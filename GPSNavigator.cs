namespace Lab7;

public class GPSNavigator
{
    public string Model { get; private set; }
    public string InstalledMaps { get; private set; }

    public GPSNavigator(string model, string installedMaps)
    {
        Model = model;
        InstalledMaps = installedMaps;
    }

    public string GetStatus()
    {
        return $"GPS Model - {Model}; Installed Maps - {InstalledMaps}";
    }
}