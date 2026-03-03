using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestEmployee
{
    internal class Employee
    {
        public int EmployeeId;
        public string EmployeeName;
        public string Designation;
        public decimal Salary;

        public Employee(int id, string name, string designation, decimal salary)
        {
            EmployeeId = id;
            EmployeeName = name;
            Designation = designation;
            Salary = salary;
        }

        public int InsertData(Employee empoyee)
        {
            return 0;
        }
        
        // Salary calculation
        public decimal CalculateSalary()
        {
            if (Designation == "Permanent")
            {
                return Salary + Salary * 0.2m + Salary * 0.1m;
            }
            else if (Designation == "Contract")
            {
                return Salary;
            }

            return Salary;
        }

        // Database saving
        public void SaveToDatabase()
        {
            Console.WriteLine("Saving employee to SQL database...");
        }

        // Email sending
        public void SendEmail()
        {
            Console.WriteLine("Sending email to employee...");
        }
    }
}

