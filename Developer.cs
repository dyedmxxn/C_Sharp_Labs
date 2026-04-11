namespace Lab5;

public class Developer : Employee
{
    public int LinesOfCode { get; private set; }

    public Developer(string name, decimal baseSalary, int linesOfCode) : base(name, baseSalary)
    {
        LinesOfCode = linesOfCode;
    }
    
    public override decimal CalculateSalary()
    {
        return Math.Round((base.CalculateSalary() + (LinesOfCode * 0.5m)), 2);
    }

    public override string GetInfo()
    {
        return base.GetInfo() + $"\nLines of code: {LinesOfCode}\n"; 
    }
}