using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    class Employee
    {
        public string Name { get; set; } = "";
        public int BaseSalary { get; set; }
    }

    class SalaryCalculator
    {
        public void CalculateSalary(Employee employee)
        {
            Console.WriteLine($"Calculating salary for {employee.Name}");
        }
    }

    class EmployeeRepository
    {
        public void SaveToDatabase(Employee employee)
        {
            Console.WriteLine($"Saving {employee.Name} to database");
        }
    }

    class EmailService
    {
        public void SendEmail(Employee employee)
        {
            Console.WriteLine($"Sending email to {employee.Name}");
        }
    }
}