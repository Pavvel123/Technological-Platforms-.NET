using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PT.Commands
{
    public class ExitCommand : BaseCommand
    {
        public ExitCommand()
        {

        }

        public override void Execute(object parameter)
        {
            Environment.Exit(0);
        }
    }
}
