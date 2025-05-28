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
        public delegate double CalculateAverageDelegate(IEnumerable<EmployeeModel> employees, IProgress<int> progress);


        public static double CalculateAverage(IEnumerable<EmployeeModel> employees, Func<EmployeeModel, double> selector, IProgress<int> progress)
        {
            double sum = 0;
            int count = 0;

            foreach (var employee in employees)
            {
                sum += selector(employee);
                count++;
                progress.Report(count);
            }

            return count > 0 ? sum / count : 0;
        }

        public static CalculateAverageDelegate AverageInternshipDelegate = (employees, progress) => CalculateAverage(employees, e => e.Internship, progress);

        public static CalculateAverageDelegate AverageSalaryDelegate = (employees, progress) => CalculateAverage(employees, e => (double)e.Salary, progress);

        public static CalculateAverageDelegate AverageHolidayDelegate = (employees, progress) => CalculateAverage(employees, e => e.Holiday.PrimaryHoliday + e.Holiday.AdditionalHoliday, progress);
    }
}
