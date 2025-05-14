using Microsoft.Win32;
using PT.Models;
using PT.XML.DataService;
using PT.XML.LINQ;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace PT.Commands.MenuPanelCommands
{
    public class XhtmlCommand : BaseCommand
    {
        private readonly CompanyModel _company;

        public XhtmlCommand (CompanyModel company)
        {
            _company = company;
        }

        public override void Execute(object parameter)
        {
            var saveFileDialog = new SaveFileDialog
            {
                Filter = "HTML files (*.html)|*.html",
                DefaultExt = "html",
                Title = "Create company table"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                XHTML.GenerateEmployeeTable(_company, saveFileDialog.FileName);
            }
        }
    }
}
