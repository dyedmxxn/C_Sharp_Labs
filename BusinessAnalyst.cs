namespace Lab5;

public class BusinessAnalyst : Employee
{
    public int ClientMeetings { get; private set; }

    public BusinessAnalyst(string name, decimal baseSalary, int clientMeetings) : base(name, baseSalary)
    {
        ClientMeetings = clientMeetings;
    }
    
    public override decimal CalculateSalary()
    {
        return Math.Round((base.CalculateSalary() + ClientMeetings * 800), 2);
    }
    
    public override string GetInfo()
    {
        return base.GetInfo() + $"\nClient meetings: {ClientMeetings}\n";
    }
}