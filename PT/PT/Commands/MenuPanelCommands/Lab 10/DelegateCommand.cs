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
    public class DelegateCommand : BaseCommand
    {
        private readonly CompanyModel _company;

        public DelegateCommand(CompanyModel company)
        {
            _company = company;
        }

        public override void Execute(object parameter)
        {
            var viewModel = new DelagateViewModel(_company);
            var window = new DelagateView
            {
                DataContext = viewModel
            };
            window.Show();
        }
    }
}
