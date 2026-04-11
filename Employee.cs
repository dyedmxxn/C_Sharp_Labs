namespace Lab5;

public class Employee
{
    public string Name { get; private set; }
    public decimal BaseSalary { get;  private set; }

    public Employee(string name, decimal baseSalary)
    {
        Name = name;
        BaseSalary = baseSalary;
    }

    public virtual decimal CalculateSalary()
    {
        return Math.Round(BaseSalary, 2);
    }

    public virtual string GetInfo()
    {
        string info = $"""
                      === {Name} ===
                      Salary: {CalculateSalary()}$
                      """;
        return info;
    }
}