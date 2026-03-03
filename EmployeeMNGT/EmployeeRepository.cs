using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeMNGT
{
    internal class EmployeeRepository:IEmployeeRepository
    {
        private readonly List<Employee> _employees = new List<Employee>();
        private int _nextId = 1;

        public void Add(Employee emp)
        {
            emp.Id = _nextId++;         
            _employees.Add(emp);
        }

        public bool Delete(int id)
        {
            var emp = GetById(id);
            if (emp == null) return false;
            _employees.Remove(emp);
            return true;
        }

        public bool Update(Employee emp)
        {
            var existing = GetById(emp.Id);
            if (existing == null) return false;
            existing.Name = emp.Name;
            existing.Designation = emp.Designation;
            existing.Salary = emp.Salary;
            return true;
        }

        public Employee GetById(int id)
            => _employees.FirstOrDefault(e => e.Id == id);

        public List<Employee> GetAll()
            => new List<Employee>(_employees);  // return a copy
    }
}
