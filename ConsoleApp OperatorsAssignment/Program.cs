using ConsoleAppOperatorsAssignment;
using System;
using System.Collections.Generic;
using System.Text;

namespace OperatorsAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            // 3. Instantiate two objects of the Employee class and assign values to their properties.

            // Employee 1 creation
            Employee employee1 = new Employee()
            {
                Id = 101,
                FirstName = "Dapo",
                LastName = "Makinde"
            };

            // Employee 2 creation (We give it the exact same Id to test our overloaded equality operator)
            Employee employee2 = new Employee()
            {
                Id = 101,
                FirstName = "Kunle",
                LastName = "Micheal"
            };

            // Employee 3 creation (A different Id to test the inequality operator)
            Employee employee3 = new Employee()
            {
                Id = 102,
                FirstName = "John",
                LastName = "Peter"
            };

            // Displaying the employees being compared in the console window
            Console.WriteLine($"Comparing Employee 1 (ID: {employee1.Id}) and Employee 2 (ID: {employee2.Id})...\n");

            // Compare Employee 1 and Employee 2 using the newly overloaded '==' operator
            if (employee1 == employee2)
            {
                // This line should execute because both have an Id of 101.
                Console.WriteLine("Result: Employee 1 and Employee 2 are EQUAL because their IDs match.");
            }
            else
            {
                // Fallback condition if the IDs did not match
                Console.WriteLine("Result: Employee 1 and Employee 2 are NOT EQUAL.");
            }

            // Visual divider for console clean layout
            Console.WriteLine("\n------------------------------------------------------------\n");

            // Displaying the next set of employees being compared
            Console.WriteLine($"Comparing Employee 1 (ID: {employee1.Id}) and Employee 3 (ID: {employee3.Id})...\n");

            // Compare Employee 1 and Employee 3 using the newly overloaded '!=' operator
            if (employee1 != employee3)
            {
                // This line should execute because Employee 1 has Id 101 and Employee 3 has Id 102.
                Console.WriteLine("Result: Employee 1 and Employee 3 are NOT EQUAL because their IDs are different.");
            }
            else
            {
                // Fallback condition if the IDs were identical
                Console.WriteLine("Result: Employee 1 and Employee 3 are EQUAL.");
            }

            // Keeps the console window open until a key is pressed so the developer can see the results
            Console.ReadLine();
        }
    }
}
