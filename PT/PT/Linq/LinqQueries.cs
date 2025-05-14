using PT.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PT.Linq
{
    public class LinqQueries
    {
        private readonly CompanyModel _company;

        public LinqQueries(CompanyModel company)
        {
            _company = company;
        }

        public IEnumerable<dynamic> SelectEmployeesWithOddId()
        {
            var oddIdEmployees = _company.Employees
                .Where(e => e.Id % 2 != 0)
                .OrderBy(e => e.Holiday.HolidayMonth)
                .Select(e => new
                {
                    SUM_OF = e.Holiday.PrimaryHoliday + e.Holiday.AdditionalHoliday,
                    UPPERCASE = e.Holiday.HolidayMonth.ToString().ToUpper()
                });
            return oddIdEmployees;
        }

        public IEnumerable<dynamic> GroupSumByMonth(IEnumerable<dynamic> oddIdEmployees)
        {
            var grouped = oddIdEmployees.Cast<dynamic>()
                .GroupBy(item => item.UPPERCASE)
                .Select(group => new
                {
                    UPPERCASE = group.Key,
                    AverageSum = group.Average(item => item.SUM_OF)
                });
            return grouped;
        }
    }
}
