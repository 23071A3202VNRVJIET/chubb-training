using System;
using System.Collections.Generic;

namespace ConsoleApp1
{
    internal class DepartmentManagement
    {
        public void Run()
        {
            Console.WriteLine("=== Exercise 3: Department Management ===");

            Dictionary<string, List<string>> departments = new Dictionary<string, List<string>>
            {
                { "IT", new List<string> { "Rahul", "Priya", "Arjun" } },
                { "HR", new List<string> { "Sneha", "Kiran" } },
                { "Finance", new List<string> { "Amit", "Neha" } }
            };

            // 1. Add a new employee to IT
            departments["IT"].Add("Vikram");

            // 2. Remove Kiran from HR
            departments["HR"].Remove("Kiran");

            // 3. Create a new department named Marketing with two employees
            departments.Add("Marketing", new List<string> { "Ravi", "Pooja" });

            // 4. Display only IT employees
            Console.WriteLine("IT Employees Only:");
            foreach (string emp in departments["IT"])
            {
                Console.WriteLine(emp);
            }
            Console.WriteLine();

            // 5. Display each department and its employee count
            Console.WriteLine("Department Employee Counts:");
            foreach (KeyValuePair<string, List<string>> dept in departments)
            {
                Console.WriteLine($"{dept.Key}: {dept.Value.Count}");
            }
            Console.WriteLine();

            // 6. Display all departments along with their employees
            foreach (KeyValuePair<string, List<string>> dept in departments)
            {
                Console.WriteLine(dept.Key);
                foreach (string emp in dept.Value)
                {
                    Console.WriteLine(emp);
                }
                Console.WriteLine();
            }
        }
    }
}