using PT.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PT.Utils.Lab_10
{
    public class Delegates
    {
        public delegate double CalculateAverageDelegate(IEnumerable<EmployeeModel> employees);


        public static double CalculateAverage(IEnumerable<EmployeeModel> employees, Func<EmployeeModel, double> selector)
        {
            double sum = 0;
            int count = 0;

            foreach (var employee in employees)
            {
                sum += selector(employee);
                count++;
            }

            return count > 0 ? sum / count : 0;
        }

        public static CalculateAverageDelegate AverageInternshipDelegate = employees => CalculateAverage(employees, e => e.Internship);

        public static CalculateAverageDelegate AverageSalaryDelegate = employees => CalculateAverage(employees, e => (double)e.Salary);

        public static CalculateAverageDelegate AverageHolidayDelegate = employees => CalculateAverage(employees, e => e.Holiday.PrimaryHoliday + e.Holiday.AdditionalHoliday);
    }
}
