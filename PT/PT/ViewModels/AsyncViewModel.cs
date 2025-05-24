using PT.Commands;
using PT.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace PT.ViewModels
{
    public class AsyncViewModel : BaseViewModel
    {
        public ICommand StopCalculationCommand => new RelayCommand(_ => StopCalculation());

        private readonly CompanyModel _company;
        private CancellationTokenSource _cts;

        public string AverageInternship { get; set; } = "Not calculated yet";
        public string AverageSalary { get; set; } = "Not calculated yet";
        public string AverageHoliday { get; set; } = "Not calculated yet";

        public AsyncViewModel(CompanyModel company)
        {
            _company = company;
        }

        public async Task StartCalculationAsync()
        {
            _cts = new CancellationTokenSource();

            try
            {
                await Task.Run(async () =>
                {
                    while (!_cts.Token.IsCancellationRequested)
                    {
                        var employees = GetAllEmployees(_company.Employees);

                        // Obliczenia asynchroniczne
                        var avgInternshipTask = CalculateAverageAsync(employees, e => e.Internship);
                        var avgSalaryTask = CalculateAverageAsync(employees, e => (double)e.Salary);
                        var avgHolidayTask = CalculateAverageAsync(employees, e => e.Holiday.PrimaryHoliday + e.Holiday.AdditionalHoliday);

                        await Task.WhenAll(avgInternshipTask, avgSalaryTask, avgHolidayTask);

                        Application.Current.Dispatcher.Invoke(() =>
                        {
                            AverageInternship = $"Average Internship: {avgInternshipTask.Result:F2} years";
                            AverageSalary = $"Average Salary: {avgSalaryTask.Result:C2}";
                            AverageHoliday = $"Average Holiday: {avgHolidayTask.Result:F2} days";
                            OnPropertyChanged(nameof(AverageInternship));
                            OnPropertyChanged(nameof(AverageSalary));
                            OnPropertyChanged(nameof(AverageHoliday));
                        });

                        await Task.Delay(1000, _cts.Token);
                    }
                }, _cts.Token);
            }
            catch (OperationCanceledException)
            {
                // Anulowanie jest oczekiwane - nic nie robimy
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error in calculation: {ex.Message}");
            }
        }


        public void StopCalculation()
        {
            _cts?.Cancel();
        }

        private async Task<double> CalculateAverageAsync(IEnumerable<EmployeeModel> employees, Func<EmployeeModel, double> selector)
        {
            return await Task.Run(() =>
            {
                double sum = 0;
                int count = 0;

                foreach (var employee in employees)
                {
                    sum += selector(employee);
                    count++;
                }

                return count > 0 ? sum / count : 0;
            });
        }

        private List<EmployeeModel> GetAllEmployees(IEnumerable<EmployeeModel> employees)
        {
            var allEmployees = new List<EmployeeModel>();
            foreach (var employee in employees)
            {
                allEmployees.Add(employee);
                allEmployees.AddRange(GetAllEmployees(employee.Subordinates));
            }
            return allEmployees;
        }
    }
}
