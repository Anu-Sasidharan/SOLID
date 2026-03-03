using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMPModified
{
    internal interface IEmployeeRepository
    {
        void Save(Employee employee);
    }
}
