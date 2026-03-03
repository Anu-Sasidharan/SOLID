using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMPModified
{
    internal class PermanentSalaryCalculator:ISalaryCalculator
    {
        public decimal CalculateSalary(Employee employee)
        {
            return employee.BaseSalary +
                   employee.BaseSalary * 0.2m +
                   employee.BaseSalary * 0.1m;
        }
    }
}
