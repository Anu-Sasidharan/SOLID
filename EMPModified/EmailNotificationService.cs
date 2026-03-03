using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMPModified
{
    internal class EmailNotificationService:INotificationService
    {
        public void Send(string message)
        {
            Console.WriteLine("Email sent: " + message);
        }
    }
}
