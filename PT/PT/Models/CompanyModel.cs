using PT.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PT.Models
{
    public class CompanyModel
    {
        public ObservableCollection<EmployeeModel> Employees
        {
            get; 
            set;
        }

        public CompanyModel()
        {
            Employees = new();
        }

        public void AddEmployee(EmployeeModel employee)
        {
            Employees.Add(employee);
        }

        public void RemoveEmployee(EmployeeModel employee)
        {
            // Recursive function to remove an employee from the hierarchy
            bool RemoveEmployeeFromHierarchy(EmployeeModel current, EmployeeModel toRemove)
            {
                if (current.Subordinates.Contains(toRemove))
                {
                    current.Subordinates.Remove(toRemove);
                    return true;
                }

                foreach (var subordinate in current.Subordinates)
                {
                    if (RemoveEmployeeFromHierarchy(subordinate, toRemove))
                    {
                        return true;
                    }
                }

                return false;
            }

            if (Employees.Contains(employee))
            {
                Employees.Remove(employee);
                return;
            }

            foreach (var e in Employees)
            {
                if (RemoveEmployeeFromHierarchy(e, employee))
                {
                    return;
                }
            }
        }

        public void PopulateEmployees(List<EmployeeModel> newEmployees)
        {
            foreach (var employee in newEmployees)
            {
                AddEmployee(employee);
            }
        }

        public string RecursiveEmployeesToString(EmployeeModel employee, int recursionDepth = 0)
        {
            string result = "";
            for (int i = 0; i < recursionDepth; i++)
            {
                result += "––";
            }
            result += employee.ToString() + "\n";
            foreach (var subordinate in employee.Subordinates)
            {
                result += RecursiveEmployeesToString(subordinate, recursionDepth + 1);
            }
            return result;
        }
    }
}
