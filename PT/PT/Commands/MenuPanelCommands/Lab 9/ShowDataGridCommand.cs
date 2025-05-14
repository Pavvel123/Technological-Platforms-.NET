using PT.Models;
using PT.ViewModels;
using PT.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PT.Commands.MenuPanelCommands
{
    public class ShowDataGridCommand : BaseCommand
    {
        private readonly ObservableCollection<EmployeeModel> _employees;

        public ShowDataGridCommand(ObservableCollection<EmployeeModel> employees)
        {
            _employees = employees;
        }

        public override void Execute(object parameter)
        {
            var dialog = new EmployeesDataGridView(_employees);
            dialog.ShowDialog();
        }
    }
}
