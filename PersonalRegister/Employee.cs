using System;
using System.Collections.Generic;
using System.Text;

namespace PersonalRegister
{
    internal class Employee
    {
        public int Id { get; }
        private static int _nextId = 1;
        public string Name { get; private set; }
        public decimal Salary { get; private set; }

        public Employee(string name, decimal salary)
        {
            if (!string.IsNullOrWhiteSpace(name))
            {
                Name = name;
            }
            else
            {
                throw new ArgumentException("Invalid name!");
            }

            Id = _nextId;
            SetSalary(salary);
            _nextId++;
        }

        public void SetSalary(decimal salary)
        {
            if (salary > 0)
            {
                Salary = salary;
            }
            else
            {
                throw new ArgumentOutOfRangeException(nameof(salary), "Invalid salary!");
            }
        }
    }
}
