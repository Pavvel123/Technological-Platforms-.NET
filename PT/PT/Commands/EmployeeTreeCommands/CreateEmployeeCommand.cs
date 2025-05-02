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
        public CreateEmployeeCommand()
        {

        }

        public override void Execute(object parameter)
        {
            if (parameter is EmployeeModel selectedEmployee)
            {
                var dialog = new AddEmployeeView(selectedEmployee);
                dialog.ShowDialog();
                //if (dialog.ShowDialog() == true && dialog.NewEmployee != null)
                //{
                //    selectedEmployee.Subordinates.Add(dialog.NewEmployee);
                //}
            }
        }
    }
}
