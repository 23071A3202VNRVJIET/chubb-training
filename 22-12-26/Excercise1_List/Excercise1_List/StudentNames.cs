using System;
using System.Collections.Generic;

namespace ConsoleApp1
{
    internal class StudentNames
    {
        public void Run()
        {
            Console.WriteLine("=== Exercise 1: Student Names ===");

            List<string> students = new List<string>
            {
                "Rahul", "Priya", "Arjun", "Sneha", "Kiran"
            };

            // 1. Add two new students
            students.Add("Vikram");
            students.Add("Pooja");

            // 2. Insert a student at index 2
            students.Insert(2, "Meera");

            // 3. Remove "Arjun" from the list
            students.Remove("Arjun");

            // 4. Replace "Priya" with "Anjali"
            int priyaIndex = students.IndexOf("Priya");
            if (priyaIndex != -1)
            {
                students[priyaIndex] = "Anjali";
            }

            // 5. Check whether "Sneha" exists
            bool hasSneha = students.Contains("Sneha");
            Console.WriteLine($"Does 'Sneha' exist? {hasSneha}");

            // 6. Sort the names alphabetically
            students.Sort();

            // 7. Display all students and the total count
            Console.WriteLine("Sorted Students:");
            foreach (string student in students)
            {
                Console.WriteLine(student);
            }
            Console.WriteLine($"Total Count: {students.Count}");
            Console.WriteLine();
        }
    }
}