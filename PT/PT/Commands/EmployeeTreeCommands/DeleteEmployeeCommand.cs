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
                _company.RemoveEmployee(selectedEmployee);
            }
        }
    }
}
