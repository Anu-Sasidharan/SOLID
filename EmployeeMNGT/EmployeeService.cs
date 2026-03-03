using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeMNGT
{
    public class EmployeeService
    {
        public readonly IEmployeeRepository _repo;  // depends on interface, not class

        public EmployeeService(IEmployeeRepository repo)
        {
            _repo = repo;
        }

        public (bool success, string message) AddEmployee(string name, string designation, double salary)
        {
            if (string.IsNullOrWhiteSpace(name)) return (false, "Name cannot be empty.");
            if (string.IsNullOrWhiteSpace(designation)) return (false, "Designation cannot be empty.");
            if (salary < 0) return (false, "Salary cannot be negative.");

            _repo.Add(new Employee { Name = name, Designation = designation, Salary = salary });
            return (true, "Employee added successfully.");
        }

        public (bool success, string message) DeleteEmployee(int id)
        {
            bool deleted = _repo.Delete(id);
            return deleted
                ? (true, "Employee deleted successfully.")
                : (false, $"No employee found with ID {id}.");
        }

        public (bool success, string message) UpdateEmployee(int id, string name, string designation, double salary)
        {
            if (string.IsNullOrWhiteSpace(name)) return (false, "Name cannot be empty.");
            if (string.IsNullOrWhiteSpace(designation)) return (false, "Designation cannot be empty.");
            if (salary < 0) return (false, "Salary cannot be negative.");

            bool updated = _repo.Update(new Employee
            {
                Id = id,
                Name = name,
                Designation = designation,
                Salary = salary
            });

            return updated
                ? (true, "Employee updated successfully.")
                : (false, $"No employee found with ID {id}.");
        }

        public List<Employee> GetAllEmployees() => _repo.GetAll();

        public Employee GetEmployee(int id) => _repo.GetById(id);
    }

}
