using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeMNGT
{
    public  class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Designation { get; set; }
        public double Salary { get; set; }

        public override string ToString()
        {
            return $"| {Id,-5} | {Name,-20} | {Designation,-20} | {Salary,10:F2} |";
        }
    }
}
