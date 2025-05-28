using PT.Models;
using PT.ViewModels;
using PT.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PT.Commands.MenuPanelCommands.Lab_10
{
    public class BackgroundWorkerCommand : BaseCommand
    {
        private readonly CompanyModel _company;

        public BackgroundWorkerCommand(CompanyModel company)
        {
            _company = company;
        }

        public override void Execute(object parameter)
        {
            var viewModel = new BackgroundWorkerViewModel(_company);
            var window = new BackgroundWorkerView
            {
                DataContext = viewModel
            };
            window.Show();
        }
    }
}
