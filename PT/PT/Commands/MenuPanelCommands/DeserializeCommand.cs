using Microsoft.Win32;
using PT.Models;
using PT.XML.DataService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace PT.Commands.MenuPanelCommands
{
    public class DeserializeCommand : BaseCommand
    {
        private readonly CompanyModel _company;

        public DeserializeCommand(CompanyModel company)
        {
            _company = company;
        }
        public override void Execute(object parameter)
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "XML files (*.xml)|*.xml",
                DefaultExt = "xml",
                Title = "Load company data"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                var deserializedCompany = XmlDataService.DeserializeCompany(openFileDialog.FileName);
                if (deserializedCompany != null)
                {
                    _company.Employees.Clear();
                    foreach (var employee in deserializedCompany.Employees)
                    {
                        _company.AddEmployee(employee);
                    }

                    MessageBox.Show("Succesfuly load company data!", "Succes", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }
    }
}
