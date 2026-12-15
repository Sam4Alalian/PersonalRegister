using System;
using System.Collections.Generic;
using System.Text;

namespace PersonalRegister
{
    internal class EmployeeRegistry
    {
        private readonly List<Employee> _employees = new List<Employee>();

        public void AddEmployee(Employee employee)
        {
            if (employee != null)
            {
                _employees.Add(employee);
            }
            else
            {
                throw new ArgumentNullException(nameof(employee), "Employee cannot be null, please enter a valid employee!");
            }
        }

        public IReadOnlyList<Employee> GetEmployees()
        {
            return _employees.AsReadOnly();
        }
    }
}
