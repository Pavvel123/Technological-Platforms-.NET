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
            Employees.Remove(employee);
        }

        public void PopulateEmployees(List<EmployeeModel> newEmployees)
        {
            foreach (var employee in newEmployees)
            {
                Employees.Add(employee);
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
