using System;
using System.Collections.Generic;

namespace Collections_ex
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Designation { get; set; }

        public Employee(int id, string name, string designation)
        {
            Id = id;
            Name = name;
            Designation = designation;
        }
    }

    public class DepartmentManagement
    {
        private Dictionary<string, List<Employee>> departments = new Dictionary<string, List<Employee>>
        {
            {
                "IT", new List<Employee>
                {
                    new Employee(1, "Rahul", "Developer"),
                    new Employee(2, "Priya", "QA Engineer"),
                    new Employee(3, "Arjun", "Tech Lead")
                }
            },
            {
                "HR", new List<Employee>
                {
                    new Employee(4, "Sneha", "HR Manager"),
                    new Employee(5, "Kiran", "Recruiter")
                }
            },
            {
                "Operations", new List<Employee>
                {
                    new Employee(6, "Amit", "Ops Lead"),
                    new Employee(7, "Neha", "Coordinator")
                }
            }
        };

        public void Run()
        {
            Console.WriteLine("=== Exercise 2: Department Management ===");

            // 1. Add a new department
            AddDepartment("Finance");
            AddDepartment("IT"); // Test duplicate

            // 2. Add an employee to an existing department
            AddEmployee("Finance", new Employee(8, "Vikram", "Accountant"));
            AddEmployee("Marketing", new Employee(9, "Pooja", "Executive")); // Test missing dept
            AddEmployee("IT", new Employee(1, "Duplicate", "Intern")); // Test duplicate ID

            // 3. Search for an employee across all departments by ID
            SearchEmployeeById(3);
            SearchEmployeeById(99); // Test missing ID

            // 4. Transfer an employee from IT to HR
            TransferEmployee(2, "IT", "HR");

            // 5. Display employee count of each department
            Console.WriteLine("\nDepartment Employee Counts:");
            foreach (KeyValuePair<string, List<Employee>> entry in departments)
            {
                Console.WriteLine($"  {entry.Key}: {entry.Value.Count}");
            }

            // 6. Identify the department with the highest employee count
            string topDept = "";
            int maxCount = -1;
            foreach (KeyValuePair<string, List<Employee>> entry in departments)
            {
                if (entry.Value.Count > maxCount)
                {
                    maxCount = entry.Value.Count;
                    topDept = entry.Key;
                }
            }
            Console.WriteLine($"\nHighest Employee Count: {topDept} ({maxCount} employees)");

            // 7. Display total number of employees across all departments
            int totalEmployees = 0;
            foreach (KeyValuePair<string, List<Employee>> entry in departments)
            {
                totalEmployees += entry.Value.Count;
            }
            Console.WriteLine($"Total Employees Across All Departments: {totalEmployees}\n");
        }

        private bool EmployeeIdExists(int id)
        {
            foreach (KeyValuePair<string, List<Employee>> entry in departments)
            {
                foreach (Employee emp in entry.Value)
                {
                    if (emp.Id == id) return true;
                }
            }
            return false;
        }

        private void AddDepartment(string deptName)
        {
            if (departments.ContainsKey(deptName))
            {
                Console.WriteLine($"Department '{deptName}' already exists.");
                return;
            }
            departments[deptName] = new List<Employee>();
            Console.WriteLine($"Added new department: {deptName}");
        }

        private void AddEmployee(string deptName, Employee emp)
        {
            if (!departments.ContainsKey(deptName))
            {
                Console.WriteLine($"Cannot add {emp.Name}: Department '{deptName}' does not exist.");
                return;
            }
            if (EmployeeIdExists(emp.Id))
            {
                Console.WriteLine($"Cannot add {emp.Name}: Employee ID {emp.Id} already exists.");
                return;
            }
            departments[deptName].Add(emp);
            Console.WriteLine($"Added {emp.Name} (ID {emp.Id}) to {deptName}.");
        }

        private void SearchEmployeeById(int id)
        {
            foreach (KeyValuePair<string, List<Employee>> entry in departments)
            {
                foreach (Employee emp in entry.Value)
                {
                    if (emp.Id == id)
                    {
                        Console.WriteLine($"Found Employee ID {id}: {emp.Name} ({emp.Designation}) in {entry.Key}");
                        return;
                    }
                }
            }
            Console.WriteLine($"Employee ID {id} not found in any department.");
        }

        private void TransferEmployee(int empId, string fromDept, string toDept)
        {
            if (!departments.ContainsKey(fromDept) || !departments.ContainsKey(toDept))
            {
                Console.WriteLine("Transfer failed: One or both departments do not exist.");
                return;
            }

            Employee empToMove = null;
            foreach (Employee emp in departments[fromDept])
            {
                if (emp.Id == empId)
                {
                    empToMove = emp;
                    break;
                }
            }

            if (empToMove == null)
            {
                Console.WriteLine($"Transfer failed: Employee ID {empId} not found in {fromDept}.");
                return;
            }

            departments[fromDept].Remove(empToMove);
            departments[toDept].Add(empToMove);
            Console.WriteLine($"Transferred {empToMove.Name} (ID {empId}) from {fromDept} to {toDept}.");
        }
    }
}