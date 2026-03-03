using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeMNGT
{
    public class ConsoleUI
    {
        private readonly EmployeeService _service;

        public ConsoleUI(EmployeeService service)
        {
            _service = service;
        }

        public void Run()
        {
            Console.WriteLine("==============================================");
            Console.WriteLine("     EMPLOYEE MANAGEMENT SYSTEM");
            Console.WriteLine("==============================================");

            while (true)
            {
                ShowMenu();
                string? choice = Console.ReadLine()?.Trim();

                switch (choice)
                {
                    case "1": AddEmployee(); break;
                    case "2": DeleteEmployee(); break;
                    case "3": UpdateEmployee(); break;
                    case "4": ViewAllEmployees(); break;
                    case "5": ViewOneEmployee(); break;
                    case "6":
                        Console.WriteLine("\nGoodbye!");
                        return;
                    default:
                        ShowMessage("Invalid option. Please choose 1-6.", isError: true);
                        break;
                }

                Console.WriteLine("\nPress Enter to continue...");
                Console.ReadLine();
            }
        }

        

        void ShowMenu()
        {
            Console.WriteLine("\n---------- MENU ----------");
            Console.WriteLine("  1. Add Employee");
            Console.WriteLine("  2. Delete Employee");
            Console.WriteLine("  3. Update Employee");
            Console.WriteLine("  4. View All Employees");
            Console.WriteLine("  5. View Employee by ID");
            Console.WriteLine("  6. Exit");
            Console.Write("\nEnter your choice: ");
        }

        void AddEmployee()
        {
            Console.WriteLine("\n--- ADD EMPLOYEE ---");
            string name = ReadString("Enter Name        : ");
            string designation = ReadString("Enter Designation : ");
            double salary = ReadDouble("Enter Salary      : ");

            var (success, message) = _service.AddEmployee(name, designation, salary);
            ShowMessage(message, !success);
        }

        void DeleteEmployee()
        {
            Console.WriteLine("\n--- DELETE EMPLOYEE ---");
            int id = ReadInt("Enter Employee ID to delete: ");

            var (success, message) = _service.DeleteEmployee(id);
            ShowMessage(message, !success);
        }

        void UpdateEmployee()
        {
            Console.WriteLine("\n--- UPDATE EMPLOYEE ---");
            int id = ReadInt("Enter Employee ID to update: ");

            var existing = _service.GetEmployee(id);
            if (existing == null)
            {
                ShowMessage($"No employee found with ID {id}.", isError: true);
                return;
            }

            Console.WriteLine($"Current → Name: {existing.Name} | Designation: {existing.Designation} | Salary: {existing.Salary}");
            string name = ReadString("New Name          : ");
            string designation = ReadString("New Designation   : ");
            double salary = ReadDouble("New Salary        : ");

            var (success, message) = _service.UpdateEmployee(id, name, designation, salary);
            ShowMessage(message, !success);
        }

        void ViewAllEmployees()
        {
            Console.WriteLine("\n--- ALL EMPLOYEES ---");
            var employees = _service.GetAllEmployees();

            if (employees.Count == 0)
            {
                ShowMessage("No employees found.", isError: false);
                return;
            }

            PrintTableHeader();
            foreach (var emp in employees)
                Console.WriteLine(emp);
            PrintTableFooter();
            Console.WriteLine($"  Total: {employees.Count} employee(s)");
        }

        void ViewOneEmployee()
        {
            Console.WriteLine("\n--- VIEW EMPLOYEE ---");
            int id = ReadInt("Enter Employee ID: ");

            var emp = _service.GetEmployee(id);
            if (emp == null)
            {
                ShowMessage($"No employee found with ID {id}.", isError: true);
                return;
            }

            PrintTableHeader();
            Console.WriteLine(emp);
            PrintTableFooter();
        }

        void PrintTableHeader()
        {
            Console.WriteLine("+-------+----------------------+----------------------+------------+");
            Console.WriteLine("| ID    | Name                 | Designation          |     Salary |");
            Console.WriteLine("+-------+----------------------+----------------------+------------+");
        }

        void PrintTableFooter()
            => Console.WriteLine("+-------+----------------------+----------------------+------------+");

        void ShowMessage(string msg, bool isError)
        {
            Console.ForegroundColor = isError ? ConsoleColor.Red : ConsoleColor.Green;
            Console.WriteLine($"\n  {(isError ? "✗" : "✓")} {msg}");
            Console.ResetColor();
        }

        string ReadString(string prompt)
        {
            string? val=string.Empty;
            do
            {
                Console.Write(prompt);
                val = Console.ReadLine()?.Trim();
                if (string.IsNullOrWhiteSpace(val))
                    Console.WriteLine("  Value cannot be empty. Try again.");
            } while (string.IsNullOrWhiteSpace(val));
            return val;
        }

        double ReadDouble(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (double.TryParse(Console.ReadLine(), out double val) && val >= 0)
                    return val;
                Console.WriteLine("  Invalid amount. Enter a positive number.");
            }
        }

        int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int val) && val > 0)
                    return val;
                Console.WriteLine("  Invalid ID. Enter a positive number.");
            }
        }

    }
}
