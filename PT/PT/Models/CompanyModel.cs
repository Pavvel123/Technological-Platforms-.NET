using PT.Enums;
using PT.Utils.Lab_9;
using PT.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace PT.Models
{
    [Serializable]
    public class CompanyModel
    {
        [XmlArray("Employees")]
        [XmlArrayItem("Employee")]
        public SmartCollection<EmployeeModel> Employees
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

        private void CollectSubordinates(EmployeeModel manager, List<EmployeeModel> collection)
        {
            foreach (var sub in manager.Subordinates)
            {
                collection.Add(sub);
                CollectSubordinates(sub, collection);
            }
        }
        public void RemoveEmployee(EmployeeModel toRemove)
        {
            var allToRemove = new List<EmployeeModel>();
            CollectSubordinates(toRemove, allToRemove);
            allToRemove.Add(toRemove);
            foreach (var emp in allToRemove)
            {
                var manager = Employees.FirstOrDefault(e => e.Subordinates.Contains(emp));
                if (manager != null)
                {
                    manager.Subordinates.Remove(emp);
                }
                Employees.Remove(emp);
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
