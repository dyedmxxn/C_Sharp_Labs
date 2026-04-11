using System;

namespace Lab5
{
    class Program
    {
        static void Main(string[] args)
        {
            Company company = new Company();
            
            Developer dev = new Developer("John", 45000m, 12343);
            Manager mgr = new Manager("Linda", 35000m, 8);
            QAEngineer qa = new QAEngineer("Stephany", 40000m, 700);
            BusinessAnalyst ba = new BusinessAnalyst("Tyler", 50000m, 12);
            
            company.AddEmployee(dev);
            company.AddEmployee(mgr);
            company.AddEmployee(qa);
            company.AddEmployee(ba);
            
            Console.WriteLine("=== EMPLOYEE DIRECTORY ===");
            company.ShowAllEmployees();
            
            Console.WriteLine("\n=== MONTHLY PAYROLL ===");
            company.CalculateTotalPayroll();
        }
    }
}

