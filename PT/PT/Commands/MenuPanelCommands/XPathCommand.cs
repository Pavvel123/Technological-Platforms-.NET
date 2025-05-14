using Microsoft.Win32;
using PT.XML.DataService;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PT.Commands.MenuPanelCommands
{
    public class XPathCommand : BaseCommand
    {
        public override void Execute(object parameter)
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "XML files (*.xml)|*.xml",
                DefaultExt = "xml",
                Title = "Open company data"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                Console.Write(XML.XPath.XPathQuery.query(openFileDialog.FileName, "bajo"));
            }
        }
    }
}
