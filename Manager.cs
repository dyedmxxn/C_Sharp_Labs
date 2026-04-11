namespace Lab5;

public class Manager : Employee
{
    public int SubordinatesCount { get; private set; }

    public Manager(string name, decimal baseSalary, int subordinatesCount) : base(name, baseSalary)
    {
        SubordinatesCount = subordinatesCount;
    }

    public override decimal CalculateSalary()
    {
        return Math.Round((base.CalculateSalary() + SubordinatesCount * 1000), 2);
    }

    public override string GetInfo()
    {
        return base.GetInfo() + $"\nSubordinates count: {SubordinatesCount}\n";
    }
}