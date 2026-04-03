// Employee Encapsulation code

using System;

namespace ZestAssessment
{
     // This class demonstrates Encapsulation.
    public class Employee
    {
        // These are private backing fields. They are hidden from the outside world.

        private int _id;
        private string _name;
        private double _salary;

        // Public properties allow us to add logic when getting or setting values
        public int Id 
        { 
            get => _id; 
            set => _id = value; 
        }

        public string Name 
        { 
            get => _name; 
            set => _name = value; 
        }

        public double Salary
        {
            get => _salary;
            set
            {
                // Here is the encapsulation logic: 
                // We check if the value is valid (not negative) before saving it.
                if (value >= 0) 
                {
                    _salary = value;
                }
                else 
                {
                    Console.WriteLine("Warning: Salary cannot be negative. Value not updated.");
                }
            }
        }

        // A small method to print the details easily
        public void DisplayEmployeeInfo()
        {
            Console.WriteLine($"Employee Details -> ID: {Id}, Name: {Name}, Salary: {Salary}");
        }
    }

    // Adding a Program class to show the demonstration as requested
    class Program
    {
        static void Main()
        {
            // Creating a new instance of our a Employee class
            Employee emp = new Employee();
            
            // Setting values through properties
            emp.Id = 101;
            emp.Name = "John Doe";
            emp.Salary = 55000.50; // Valid salary

            // Trying to set a negative salary to test our encapsulation logic 
            emp.Salary = -1000; 

            // Showing the final results
            emp.DisplayEmployeeInfo();
        }
    }
}