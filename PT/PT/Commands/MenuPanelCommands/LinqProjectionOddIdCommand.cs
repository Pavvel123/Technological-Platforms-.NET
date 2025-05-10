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
    public class LinqProjectionOddIdCommand : BaseCommand
    {
        private CompanyModel _company;

        public LinqProjectionOddIdCommand(CompanyModel company)
        {
            _company = company;
        }

        public override void Execute(object parameter)
        {
            var oddIdEmployees = _company.Employees
                .Where(e => e.Id % 2 != 0)
                .Select(e => new
                {
                    SUM_OF = e.Holiday.PrimaryHoliday + e.Holiday.AdditionalHoliday,
                    UPPERCASE = e.Holiday.HolidayMonth.ToString().ToUpper()
                })
                .ToList();
        }
    }
}
