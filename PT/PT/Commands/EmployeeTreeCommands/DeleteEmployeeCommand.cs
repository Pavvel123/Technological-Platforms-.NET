using PT.Models;
using PT.ViewModels;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PT.Commands.EmployeeCommands
{
    public class DeleteEmployeeCommand : BaseCommand
    {
        private readonly CompanyModel _company;
        public DeleteEmployeeCommand(CompanyModel company)
        {
            _company = company;
        }

        public override void Execute(object parameter)
        {
            if(parameter is EmployeeModel selectedEmployee)
            {
                // Rekurencyjna funkcja pomocnicza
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

                // Próba usunięcia z głównej kolekcji
                if (_company.Employees.Contains(selectedEmployee))
                {
                    _company.Employees.Remove(selectedEmployee);
                    return;
                }

                // Przeszukanie całej hierarchii
                foreach (var employee in _company.Employees)
                {
                    if (RemoveEmployeeFromHierarchy(employee, selectedEmployee))
                    {
                        return;
                    }
                }
            }
        }
    }
}
