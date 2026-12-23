using System;
using System.Collections.Generic;
using System.Linq;

namespace Adv_Csharp
{
    public class Student
    {
        public int StudentId { get; set; }
        public string Name { get; set; } = "";
        public int CourseId { get; set; }
    }

    public class Course
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; } = "";
    }

    public class LinqJoinsDemo
    {
        public void Run()
        {
            Console.WriteLine("=== Exercise 4: LINQ Joins — Students and Courses ===");

            List<Student> students = new List<Student>
            {
                new Student { StudentId = 101, Name = "Rahul", CourseId = 1 },
                new Student { StudentId = 102, Name = "Priya", CourseId = 2 },
                new Student { StudentId = 103, Name = "Amit", CourseId = 1 },
                new Student { StudentId = 104, Name = "Sneha", CourseId = 3 },
                new Student { StudentId = 105, Name = "Kiran", CourseId = 5 }
            };

            List<Course> courses = new List<Course>
            {
                new Course { CourseId = 1, CourseName = "C#" },
                new Course { CourseId = 2, CourseName = "Angular" },
                new Course { CourseId = 3, CourseName = "SQL" },
                new Course { CourseId = 4, CourseName = "Python" }
            };

            // 1. Inner Join
            Console.WriteLine("\n1. Inner Join (Matched Students & Courses):");
            var innerJoin = students.Join(
                courses,
                s => s.CourseId,
                c => c.CourseId,
                (s, c) => new { s.Name, c.CourseName });

            foreach (var item in innerJoin)
                Console.WriteLine($"   {item.Name} -> {item.CourseName}");

            // 2 & 3. Left Join (with "Not Assigned" for unmatched students)
            Console.WriteLine("\n2 & 3. Left Join (All Students):");
            var leftJoin = from s in students
                           join c in courses on s.CourseId equals c.CourseId into studentCourses
                           from sc in studentCourses.DefaultIfEmpty()
                           select new
                           {
                               s.Name,
                               CourseName = sc != null ? sc.CourseName : "Not Assigned"
                           };

            foreach (var item in leftJoin)
                Console.WriteLine($"   {item.Name} -> {item.CourseName}");

            // 4. Group students by CourseId and display student count
            Console.WriteLine("\n4. Student Count by CourseId:");
            var grouped = students.GroupBy(s => s.CourseId);
            foreach (var group in grouped)
                Console.WriteLine($"   CourseId {group.Key}: {group.Count()} student(s)");

            Console.WriteLine();
        }
    }
}