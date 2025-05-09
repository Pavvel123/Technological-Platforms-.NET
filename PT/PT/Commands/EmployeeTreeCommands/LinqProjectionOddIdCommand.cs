using PT.Models;
using PT.ViewModels;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PT.Commands.EmployeeTreeCommands
{
    public class LinqProjectionOddIdCommand : BaseCommand
    {
        private MainViewModel _mainViewModel;

        public LinqProjectionOddIdCommand(MainViewModel mainViewModel)
        {
            _mainViewModel = mainViewModel;
        }

        public override void Execute(object parameter)
        {
            var oddIdEmployees = _mainViewModel.Company.Employees
                .Where(e => e.Id % 2 != 0)
                .Select(e => new {e.Id, e.Name, e.Surname, e.Position })
                .ToList();

            // Display or process the oddIdEmployees as needed
            string x = "";
            foreach (var emp in oddIdEmployees)
            {
                x += $"{emp.Id}. {emp.Name} {emp.Surname} - {emp.Position}\n";
            }
            _mainViewModel.LinqResult = x;
        }
    }
}
