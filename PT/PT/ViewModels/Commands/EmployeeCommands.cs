using PT.Models;
using System.Collections.ObjectModel;
using System.Windows;

namespace PT.ViewModels.Commands
{
    public static class EmployeeCommands
    {
        public static void GenerateExampleData(ObservableCollection<Employee> employees)
        {
            var ceo = new Employee { Name = "Jan", Surname = "Kowalski", Position = "CEO", Salary = 25000, Internship = 10 };
            var manager = new Employee { Name = "Anna", Surname = "Nowak", Position = "Manager", Salary = 15000, Internship = 5 };
            var developer = new Employee { Name = "Piotr", Surname = "Wiśniewski", Position = "Developer", Salary = 10000, Internship = 3 };

            ceo.Subordinates.Add(manager);
            manager.Subordinates.Add(developer);
            employees.Add(ceo);
        }


        public static void ShowVersion()
        {
            MessageBox.Show("Wersja aplikacji: 1.0.0", "Informacja o wersji");
        }

        public static void AddEmployee(Employee selectedEmployee,
                             string name = "Nowy",
                             string surname = "Pracownik",
                             string position = "Asystent",
                             double salary = 3000,
                             int internship = 0)
        {
            if (selectedEmployee == null) return;

            selectedEmployee.Subordinates.Add(new Employee
            {
                Name = name,
                Surname = surname,
                Position = position,
                Salary = salary,
                Internship = internship
            });
        }

        public static void DeleteEmployee(Employee selectedEmployee, ObservableCollection<Employee> employees)
        {
            if (selectedEmployee != null)
            {
                foreach (var employee in employees)
                {
                    if (employee.Subordinates.Contains(selectedEmployee))
                    {
                        employee.Subordinates.Remove(selectedEmployee);
                        return;
                    }
                }
                employees.Remove(selectedEmployee);
            }
        }
    }
}
