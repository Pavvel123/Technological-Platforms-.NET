using PT.Models;
using PT.Utils.Lab_10;
using PT.ViewModels;
using PT.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PT.Commands.MenuPanelCommands.Lab_10
{
    public class AsyncAwaitCommand : BaseCommand
    {
        private readonly CompanyModel _company;

        public AsyncAwaitCommand(CompanyModel company)
        {
            _company = company;
        }

        public override async void Execute(object parameter)
        {
            var viewModel = new AsyncViewModel(_company);
            var window = new AsyncView
            {
                DataContext = viewModel
            };
            window.Show();

            await viewModel.StartCalculationAsync();
        }
    }
}
