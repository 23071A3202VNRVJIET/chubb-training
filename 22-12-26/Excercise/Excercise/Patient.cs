using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    internal class Patient
    {
        public int PatientId { get; set; }
        public string Name { get; set; } = "";
        public int NumberOfDays { get; set; }
        public decimal ChargePerDay { get; set; }

        private int age;
        public int Age
        {
            get { return age; }
            set
            {
                if (value >= 0 && value <= 120)
                {
                    age = value;
                }
                else
                {
                    Console.WriteLine($"Invalid age ({value}) for {Name}. Age must be between 0 and 120.");
                }
            }
        }

        // Parameterless constructor
        public Patient()
        {
        }

        // Parameterized constructor
        public Patient(int patientId, string name, int age, int numberOfDays, decimal chargePerDay)
        {
            PatientId = patientId;
            Name = name;
            Age = age; // Uses the property setter for validation
            NumberOfDays = numberOfDays;
            ChargePerDay = chargePerDay;
        }

        public decimal CalculateBill()
        {
            return NumberOfDays * ChargePerDay;
        }

        public void DisplayDetails()
        {
            Console.WriteLine($"ID: {PatientId} | Name: {Name} | Age: {Age} | Days: {NumberOfDays} | Rate/Day: {ChargePerDay:C} | Total Bill: {CalculateBill():C}");
        }
    }
}

