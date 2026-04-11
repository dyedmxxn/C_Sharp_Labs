namespace Lab5;

public class Company
{
    private List<Employee> _employees = new List<Employee>();

    public void AddEmployee(Employee employee)
    {
        _employees.Add(employee);
    }

    public void ShowAllEmployees()
    {
        for (int i = 0; i < _employees.Count; i++)
        {
            Console.Write($"{_employees[i].GetInfo()}\n");
        }
    }

    public void CalculateTotalPayroll()
    {
        decimal sum = 0;
        for (int i = 0; i < _employees.Count; i++)
        {
            sum += _employees[i].CalculateSalary();
        }
        Console.WriteLine($"Total payroll: {Math.Round(sum, 2)}$");
    }
}