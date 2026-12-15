namespace PersonalRegister
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int option = 0;
            string? optionStr;
            EmployeeRegistry employeeRegistry = new EmployeeRegistry();

            while (option != 3)
            {
                ShowMenu();
                optionStr = Console.ReadLine();
                int.TryParse(optionStr, out option);
                switch (option)
                {
                    case 1:
                        AddEmployee(employeeRegistry);
                        break;
                    case 2:
                        ShowEmployees(employeeRegistry);
                        break;
                    case 3:
                        Console.WriteLine("Goodbye");
                        break;
                    default:
                        Console.WriteLine("Invalid option");
                        break;
                }
            }

            void ShowMenu()
            {
                Console.WriteLine("Register an employee, choose an option:");

                string[] menuOptions = { "Add an employee", "View employees", "Exit" };
                for (int i = 0; i < menuOptions.Length; i++)
                {
                    Console.WriteLine($"{i + 1}. {menuOptions[i]}");
                }
            }

            void AddEmployee(EmployeeRegistry employeeRegistry)
            {
                Console.Write("Enter employee name: ");
                string? newName = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(newName))
                {
                    Console.Write("Enter salary: ");
                    decimal newSalary;
                    bool success = decimal.TryParse(Console.ReadLine(), out newSalary);
                    if (success)
                    {
                        try
                        {
                            Employee employee = new Employee(newName, newSalary);
                            employeeRegistry.AddEmployee(employee);
                        }
                        catch (ArgumentException ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid salary!");
                    }
                }
                else
                {
                    Console.WriteLine("Invalid name!");
                }
            }

            void ShowEmployees(EmployeeRegistry employeeRegistry)
            {
                for (int i = 0; i < employeeRegistry.GetEmployees().Count; i++)
                {
                    Console.WriteLine($"ID: {employeeRegistry.GetEmployees()[i].Id}, Name: {employeeRegistry.GetEmployees()[i].Name}, Salary: {employeeRegistry.GetEmployees()[i].Salary}");
                }
            }
        }
    }
}
