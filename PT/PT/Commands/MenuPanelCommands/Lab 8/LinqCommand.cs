using PT.Linq;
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
    public class LinqCommand : BaseCommand
    {
        private CompanyModel _company;
        private LinqQueries _linqQueries;

        public LinqCommand(CompanyModel company)
        {
            _company = company;
            _linqQueries = new LinqQueries(_company);
        }

        public override void Execute(object parameter)
        {
            IEnumerable<dynamic> query1 = _linqQueries.SelectEmployeesWithOddId();
            IEnumerable<dynamic> query2 = _linqQueries.GroupSumByMonth(query1);

            foreach (var item in query2)
            {
                Console.WriteLine($"Group: {item.UPPERCASE}, average SUM_OF: {item.AverageSum:F2}");
            }
        }
    }
}
