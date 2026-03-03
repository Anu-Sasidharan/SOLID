using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeMNGT
{
    public interface IEmployeeRepository
    {
        void Add(Employee emp);
        bool Delete(int id);
        bool Update(Employee emp);
        Employee GetById(int id);
        List<Employee> GetAll();
    }
}
