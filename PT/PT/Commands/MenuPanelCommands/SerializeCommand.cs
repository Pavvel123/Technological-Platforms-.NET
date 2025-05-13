using Microsoft.Win32;
using PT.Models;
using PT.XML.DataService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PT.Commands
{
    public class SerializeCommand : BaseCommand
    {
        private readonly CompanyModel _company;

        public SerializeCommand(CompanyModel company)
        {
            _company = company;
        }


        public override void Execute(object parameter)
        {
            var saveFileDialog = new SaveFileDialog
            {
                Filter = "XML files (*.xml)|*.xml",
                DefaultExt = "xml",
                Title = "Save company data"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                XmlDataService.SerializeCompany(_company, saveFileDialog.FileName);
            }
        }
    }
}
