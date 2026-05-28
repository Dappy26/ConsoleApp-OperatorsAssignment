using ConsoleAppOperatorsAssignment;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleAppOperatorsAssignment
{
    /// <summary>
    /// Represents an employee with an ID, first name, and last name.
    /// </summary>
    public class Employee
    {
        // Auto-implemented properties for the Employee's details
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        // 2. Overload the "==" operator to check if two Employee objects are equal by comparing their Id property.
        public static bool operator ==(Employee emp1, Employee emp2)
        {
            // First, handle null checks to prevent NullReferenceException.
            // If both are null, they are considered equal.
            if (ReferenceEquals(emp1, null) && ReferenceEquals(emp2, null))
            {
                return true;
            }

            // If only one of them is null, they are not equal.
            if (ReferenceEquals(emp1, null) || ReferenceEquals(emp2, null))
            {
                return false;
            }

            // If neither is null, compare their Id properties.
            return emp1.Id == emp2.Id;
        }

        // Comparison operators must be overloaded in pairs. Overloading "==" requires overloading "!=".
        public static bool operator !=(Employee emp1, Employee emp2)
        {
            // The "!=" operator simply returns the opposite of the "==" operator.
            return !(emp1 == emp2);
        }

        // Best Practice: When overriding equality operators, it's highly recommended to override Equals() and GetHashCode().
        public override bool Equals(object obj)
        {
            // Cast the object to an Employee and check if it's not null, then compare Ids.
            if (obj is Employee otherEmployee)
            {
                return this.Id == otherEmployee.Id;
            }
            return false;
        }

        public override int GetHashCode()
        {
            // Return the HashCode of the Id since it dictates equality.
            return this.Id.GetHashCode();
        }
    }
}