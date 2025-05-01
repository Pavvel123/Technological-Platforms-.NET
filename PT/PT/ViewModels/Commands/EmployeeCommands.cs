using PT.Models;
using PT.Views;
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

        public static void AddEmployee(Employee? selectedEmployee)
        {
            if (selectedEmployee == null) return;

            var dialog = new AddEmployeeDialog();
            if (dialog.ShowDialog() == true && dialog.NewEmployee != null)
            {
                selectedEmployee.Subordinates.Add(dialog.NewEmployee);
            }
        }

        public static void DeleteEmployee(Employee selectedEmployee, ObservableCollection<Employee> employees)
        {
            if (selectedEmployee == null) return;

            // Rekurencyjna funkcja pomocnicza
            bool RemoveEmployeeFromHierarchy(Employee current, Employee toRemove)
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

            // Próba usunięcia z głównej kolekcji
            if (employees.Contains(selectedEmployee))
            {
                employees.Remove(selectedEmployee);
                return;
            }

            // Przeszukanie całej hierarchii
            foreach (var employee in employees)
            {
                if (RemoveEmployeeFromHierarchy(employee, selectedEmployee))
                {
                    return;
                }
            }
        }
    }
}
