namespace Lab5;

public class QAEngineer : Employee
{
    public int TestCasesWritten { get; private set; }

    public QAEngineer(string name, decimal baseSalary, int testCasesWritten) : base(name, baseSalary)
    {
        TestCasesWritten = testCasesWritten;
    } 
    
    public override decimal CalculateSalary()
    {
        return Math.Round((base.CalculateSalary() + TestCasesWritten * 50), 2);
    }

    public override string GetInfo()
    {
        return base.GetInfo() + $"\nTest cases written: {TestCasesWritten}\n";
    }
}