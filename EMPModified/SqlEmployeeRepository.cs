using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMPModified
{
    internal class SqlEmployeeRepository: IEmployeeRepository
    {
        public void Save(Employee employee)
        {
            Console.WriteLine("Saved to SQL database");
        }
    }
}
