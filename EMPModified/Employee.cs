using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMPModified
{
    public class Employee
    {
        public int EmployeeId { get; }
        public string EmployeeName { get; }
        public string Designation { get; }
        public decimal BaseSalary { get; }

        public Employee(int id, string name, string designation, decimal salary)
        {
            EmployeeId = id;
            EmployeeName = name;
            Designation = designation;
            BaseSalary = salary;
        }
    }
}
