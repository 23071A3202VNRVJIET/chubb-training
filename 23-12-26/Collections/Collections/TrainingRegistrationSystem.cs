using System;
using System.Collections.Generic;

namespace Collections_ex
{
    public class TrainingRegistrationSystem
    {
        private Dictionary<string, HashSet<string>> courses = new Dictionary<string, HashSet<string>>
        {
            { "C#", new HashSet<string> { "Rahul", "Priya", "Amit" } },
            { "Angular", new HashSet<string> { "Priya", "Sneha", "Rahul" } },
            { "SQL", new HashSet<string> { "Amit", "Kiran", "Sneha" } }
        };

        public void Run()
        {
            Console.WriteLine("=== Exercise 4: Training Registration System ===");

            // 1 & 2. Register a new participant and prevent duplicates
            RegisterParticipant("C#", "Kiran");
            RegisterParticipant("C#", "Rahul"); // Duplicate prevented
            RegisterParticipant("Python", "Meera"); // Missing course

            // 3. Remove a participant from a course
            RemoveParticipant("SQL", "Kiran");
            RemoveParticipant("SQL", "Unknown"); // Missing participant

            // 4. Display all unique participants across all courses
            HashSet<string> allUnique = new HashSet<string>();
            foreach (KeyValuePair<string, HashSet<string>> entry in courses)
            {
                allUnique.UnionWith(entry.Value);
            }
            Console.WriteLine("\nAll Unique Participants:");
            foreach (string name in allUnique)
            {
                Console.WriteLine($"  {name}");
            }

            // 5. Identify participants attending both C# and Angular
            HashSet<string> bothCSharpAndAngular = new HashSet<string>(courses["C#"]);
            bothCSharpAndAngular.IntersectWith(courses["Angular"]);
            Console.WriteLine("\nAttending both C# and Angular:");
            foreach (string name in bothCSharpAndAngular)
            {
                Console.WriteLine($"  {name}");
            }

            // 6. Identify participants attending all three courses
            HashSet<string> allThree = new HashSet<string>(courses["C#"]);
            allThree.IntersectWith(courses["Angular"]);
            allThree.IntersectWith(courses["SQL"]);
            Console.WriteLine("\nAttending all three courses:");
            if (allThree.Count == 0)
            {
                Console.WriteLine("  None");
            }
            else
            {
                foreach (string name in allThree)
                {
                    Console.WriteLine($"  {name}");
                }
            }

            // 7. Display course-wise participant count
            Console.WriteLine("\nCourse-wise Participant Count:");
            foreach (KeyValuePair<string, HashSet<string>> entry in courses)
            {
                Console.WriteLine($"  {entry.Key}: {entry.Value.Count}");
            }

            // 8. Calculate total number of unique participants
            Console.WriteLine($"\nTotal Unique Participants: {allUnique.Count}\n");
        }

        private void RegisterParticipant(string courseName, string participant)
        {
            if (!courses.ContainsKey(courseName))
            {
                Console.WriteLine($"Registration failed: Course '{courseName}' does not exist.");
                return;
            }

            bool added = courses[courseName].Add(participant);
            if (added)
            {
                Console.WriteLine($"Registered '{participant}' for {courseName}.");
            }
            else
            {
                Console.WriteLine($"Duplicate prevented: '{participant}' is already registered for {courseName}.");
            }
        }

        private void RemoveParticipant(string courseName, string participant)
        {
            if (!courses.ContainsKey(courseName))
            {
                Console.WriteLine($"Removal failed: Course '{courseName}' does not exist.");
                return;
            }

            bool removed = courses[courseName].Remove(participant);
            if (removed)
            {
                Console.WriteLine($"Removed '{participant}' from {courseName}.");
            }
            else
            {
                Console.WriteLine($"Removal failed: '{participant}' is not registered for {courseName}.");
            }
        }
    }
}