namespace EmployeeMNGT
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            // Dependency Injection — pass the repo into the service
            IEmployeeRepository repo = new EmployeeRepository();
            EmployeeService service = new EmployeeService(repo);
            ConsoleUI ui = new ConsoleUI(service);

            ui.Run();
        }
    }
}
