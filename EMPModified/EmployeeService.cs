using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMPModified
{
    internal class EmployeeService
    {
        private readonly ISalaryCalculator salaryCalculator;
        private readonly IEmployeeRepository repository;
        private readonly INotificationService notification;

        public EmployeeService(
            ISalaryCalculator salaryCalculator,
            IEmployeeRepository repository,
            INotificationService notification)
        {
            this.salaryCalculator = salaryCalculator;
            this.repository = repository;
            this.notification = notification;
        }

        public void Process(Employee employee)
        {
            decimal salary = salaryCalculator.CalculateSalary(employee);

            repository.Save(employee);

            notification.Send($"Processed {employee.EmployeeName}, Salary: {salary}");
        }
    }
}
