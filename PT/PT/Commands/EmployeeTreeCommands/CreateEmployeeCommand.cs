using PT.Models;
using PT.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PT.Commands.EmployeeCommands
{
    public class CreateEmployeeCommand : BaseCommand
    {
        private readonly CompanyModel _company;
        public CreateEmployeeCommand(CompanyModel company)
        {
            _company = company;
        }

        public override void Execute(object parameter)
        {
            if (parameter is EmployeeModel selectedEmployee)
            {
                var dialog = new AddEmployeeView(_company, selectedEmployee);
                dialog.ShowDialog();
            }
        }
    }
}
