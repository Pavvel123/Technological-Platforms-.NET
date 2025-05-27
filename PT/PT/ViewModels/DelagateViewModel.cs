using PT.Commands;
using PT.Models;
using PT.Utils.Lab_10;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace PT.ViewModels
{
    public class DelagateViewModel : BaseViewModel
    {

        private readonly CompanyModel _company;
        private CancellationTokenSource _cancellationTokenSource;
        private bool _isCalculating;

        public string AverageInternship { get; set; } = "Not calculated yet";
        public string AverageSalary { get; set; } = "Not calculated yet";
        public string AverageHoliday { get; set; } = "Not calculated yet";

        private int _employeesNumber;
        public int EmployeesNumber
        {
            get => _employeesNumber;
            set
            {
                _employeesNumber = value;
                OnPropertyChanged(nameof(EmployeesNumber));
            }
        }

        private int _calculatedEmployees;
        public int CalculatedEmployees
        {
            get => _calculatedEmployees;
            set
            {
                _calculatedEmployees = value;
                OnPropertyChanged(nameof(CalculatedEmployees));
            }
        }

        public ICommand StartCalculationCommand { get; }
        public ICommand StopCalculationCommand { get; }

        public DelagateViewModel(CompanyModel company)
        {
            _company = company;
            StartCalculationCommand = new RelayCommand(StartCalculation);
            StopCalculationCommand = new RelayCommand(StopCalculation);
            _calculatedEmployees = 0;
            EmployeesNumber = GetAllEmployees(company.Employees).Count * 3;
        }

        private void StartCalculation(object parameter)
        {
            if (_isCalculating) return;

            _isCalculating = true;
            _cancellationTokenSource = new CancellationTokenSource();

            Task.Run(() =>
            {
                while (_isCalculating && !_cancellationTokenSource.Token.IsCancellationRequested)
                {
                    try
                    {
                        CalculatedEmployees = 0;
                        var employees = GetAllEmployees(_company.Employees);
                        EmployeesNumber = employees.Count * 3;

                        var progress = new Progress<int>(value => CalculatedEmployees += value);

                        // Wywołanie obliczeń poprzez delegaty
                        double avgInternship = Delegates.AverageInternshipDelegate(employees, progress);
                        double avgSalary = Delegates.AverageSalaryDelegate(employees, progress);
                        double avgHoliday = Delegates.AverageHolidayDelegate(employees, progress);

                        Application.Current.Dispatcher.Invoke(() =>
                        {
                            AverageInternship = $"Average Internship: {avgInternship:F2} years";
                            AverageSalary = $"Average Salary: {avgSalary:C2}";
                            AverageHoliday = $"Average Holiday: {avgHoliday:F2} days";
                            OnPropertyChanged(nameof(AverageInternship));
                            OnPropertyChanged(nameof(AverageSalary));
                            OnPropertyChanged(nameof(AverageHoliday));
                        });

                        CalculatedEmployees = EmployeesNumber;

                        Thread.Sleep(1000);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error in calculation: {ex.Message}");
                        _isCalculating = false;
                    }
                }
            }, _cancellationTokenSource.Token);
        }



        private void StopCalculation(object parameter)
        {
            _isCalculating = false;
            _cancellationTokenSource?.Cancel();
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
