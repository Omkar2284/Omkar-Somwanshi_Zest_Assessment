// LINQ Filter code

using System;
using System.Collections.Generic;
using System.Linq;

namespace ZestAssessment
{
    // A simple class to hold employee data for the LINQ test
    public class EmployeeRecord
    {
        public string Name { get; set; }
        public double Salary { get; set; }
    }

    class Program
    {
        static void Main()
        {
            // First,  create a list of employees to work with
            List<EmployeeRecord> staffList = new List<EmployeeRecord>
            {
                new EmployeeRecord { Name = "Omkar", Salary = 60000 },
                new EmployeeRecord { Name = "Suresh", Salary = 45000 },
                new EmployeeRecord { Name = "Ramesh", Salary = 55000 },
                new EmployeeRecord { Name = "Rahul", Salary = 30000 },
                new EmployeeRecord { Name = "Anushka", Salary = 72000 }
            };

            // Using LINQ to filter out anyone earning more than 50,000.
            // I'm using the 'Where' method which is very clean and readable.
            var highEarners = staffList.Where(emp => emp.Salary > 50000).ToList();

            // Printing the results to the console to verify the logic
            Console.WriteLine("Employees with a salary greater than 50,000:");
            Console.WriteLine("-------------------------------------------");

            if (highEarners.Count > 0)
            {
                foreach (var person in highEarners)
                {
                    Console.WriteLine("Name: " + person.Name + " | Salary: " + person.Salary);
                }
            }
            else
            {
                Console.WriteLine("No employees found in this salary bracket.");
            }
        }
    }
}