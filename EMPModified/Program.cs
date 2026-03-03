namespace EMPModified
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Employee emp = new Employee(1, "John", "Permanent", 500000);

            ISalaryCalculator calculator =
                new PermanentSalaryCalculator();

            IEmployeeRepository repository =
                new SqlEmployeeRepository();

            INotificationService notification =
                new EmailNotificationService();

            EmployeeService service =
                new EmployeeService(calculator, repository, notification);

            service.Process(emp);
        }
    }
}
