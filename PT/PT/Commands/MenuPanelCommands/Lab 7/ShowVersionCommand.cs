using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace PT.Commands
{
    public class ShowVersionCommand : BaseCommand
    {
        public ShowVersionCommand()
        {

        }

        public override void Execute(object parameter)
        {
            MessageBox.Show("Version 2.0.0", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
