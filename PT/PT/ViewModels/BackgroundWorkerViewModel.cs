using PT.Commands;
using PT.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace PT.ViewModels
{
    public class BackgroundWorkerViewModel : BaseViewModel
    {
        private readonly CompanyModel _company;
        private BackgroundWorker _worker;
        private bool _isCalculating;

        public string AverageInternship { get; set; } = "Not calculated yet";
        public string AverageSalary { get; set; } = "Not calculated yet";
        public string AverageHoliday { get; set; } = "Not calculated yet";

        public ICommand StartCalculationCommand { get; }
        public ICommand StopCalculationCommand { get; }


        public BackgroundWorkerViewModel(CompanyModel company)
        {
            _company = company;
            StartCalculationCommand = new RelayCommand(StartCalculation);
            StopCalculationCommand = new RelayCommand(StopCalculation);
        }

        private void StartCalculation(object parameter)
        {
            if (_isCalculating) return;

            _isCalculating = true;
            _worker = new BackgroundWorker
            {
                WorkerReportsProgress = true,
                WorkerSupportsCancellation = true
            };

            _worker.DoWork += (sender, e) =>
            {
                while (_isCalculating)
                {
                    if (_worker.CancellationPending)
                    {
                        e.Cancel = true;
                        return;
                    }

                    var employees = GetAllEmployees(_company.Employees);

                    // Obliczenia
                    var results = new
                    {
                        Internship = CalculateAverage(employees, e => e.Internship),
                        Salary = CalculateAverage(employees, e => (double)e.Salary),
                        Holiday = CalculateAverage(employees,
                            e => e.Holiday.PrimaryHoliday + e.Holiday.AdditionalHoliday)
                    };

                    _worker.ReportProgress(0, results);

                    System.Threading.Thread.Sleep(1000);
                }
            };

            _worker.ProgressChanged += (sender, e) =>
            {
                var results = e.UserState as dynamic;
                AverageInternship = $"Average Internship: {results.Internship:F2} years";
                AverageSalary = $"Average Salary: {results.Salary:C2}";
                AverageHoliday = $"Average Holiday: {results.Holiday:F2} days";
                OnPropertyChanged(nameof(AverageInternship));
                OnPropertyChanged(nameof(AverageSalary));
                OnPropertyChanged(nameof(AverageHoliday));
            };

            _worker.RunWorkerCompleted += (sender, e) =>
            {
                if (e.Error != null)
                {
                    MessageBox.Show($"Error: {e.Error.Message}");
                }
                _isCalculating = false;
            };

            _worker.RunWorkerAsync();
        }

        private double CalculateAverage(IEnumerable<EmployeeModel> employees, Func<EmployeeModel, double> selector)
        {
            double sum = 0;
            int count = 0;

            foreach (var employee in employees)
            {
                if (_worker.CancellationPending)
                    return 0;

                sum += selector(employee);
                count++;
            }

            return count > 0 ? sum / count : 0;
        }

        private void StopCalculation(object parameter)
        {
            _isCalculating = false;
            _worker?.CancelAsync();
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
