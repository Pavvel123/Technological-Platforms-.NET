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
    public class TaskViewModel : BaseViewModel
    {
        private readonly CompanyModel _company;
        private CancellationTokenSource _cts;
        private bool _isCalculating;

        public string AverageInternship { get; set; } = "Not calculated yet";
        public string AverageSalary { get; set; } = "Not calculated yet";
        public string AverageHoliday { get; set; } = "Not calculated yet";

        public ICommand StartCalculationCommand { get; }
        public ICommand StopCalculationCommand { get; }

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

        private int _calulatedEmployees;
        public int CalculatedEmployees
        {
            get => _calulatedEmployees;
            set
            {
                _calulatedEmployees = value;
                OnPropertyChanged(nameof(CalculatedEmployees));
            }
        }
        public TaskViewModel(CompanyModel company)
        {
            _company = company;
            StartCalculationCommand = new RelayCommand(StartCalculation);
            StopCalculationCommand = new RelayCommand(StopCalculation);
            _calulatedEmployees = 0;
            EmployeesNumber = GetAllEmployees(company.Employees).Count * 3;
        }

        private void StartCalculation(object parameter)
        {
            if (_isCalculating) return;

            _isCalculating = true;
            _cts = new CancellationTokenSource();

            var uiContext = SynchronizationContext.Current;

            Task.Run(() =>
            {
                while (_isCalculating && !_cts.Token.IsCancellationRequested)
                {
                    try
                    {
                        CalculatedEmployees = 0;
                        var employees = GetAllEmployees(_company.Employees);
                        EmployeesNumber = employees.Count * 3;

                        Task<double> internTask = CalculateAverageAsync(employees, e => e.Internship);
                        Task<double> salaryTask = CalculateAverageAsync(employees, e => (double)e.Salary);
                        Task<double> holidayTask = CalculateAverageAsync(employees,
                            e => e.Holiday.PrimaryHoliday + e.Holiday.AdditionalHoliday);

                        Task.WhenAll(internTask, salaryTask, holidayTask)
                            .ContinueWith(t =>
                            {
                                if (uiContext == null)
                                {
                                    // Fallback jeśli nie ma kontekstu
                                    Application.Current.Dispatcher.Invoke(() => UpdateUI(internTask, salaryTask, holidayTask));
                                }
                                else
                                {
                                    uiContext.Post(_ => UpdateUI(internTask, salaryTask, holidayTask), null);
                                }
                                CalculatedEmployees = EmployeesNumber;
                            }, _cts.Token);

                        Task.Delay(1000, _cts.Token).Wait(_cts.Token);
                    }
                    catch (OperationCanceledException) {}
                    catch (Exception)
                    {
                    }
                }
            }, _cts.Token);
        }

        private void UpdateUI(Task<double> internTask, Task<double> salaryTask, Task<double> holidayTask)
        {
            if (internTask.IsCompletedSuccessfully && salaryTask.IsCompletedSuccessfully && holidayTask.IsCompletedSuccessfully)
            {
                AverageInternship = $"Average Internship: {internTask.Result:F2} years";
                AverageSalary = $"Average Salary: {salaryTask.Result:C2}";
                AverageHoliday = $"Average Holiday: {holidayTask.Result:F2} days";
                OnPropertyChanged(nameof(AverageInternship));
                OnPropertyChanged(nameof(AverageSalary));
                OnPropertyChanged(nameof(AverageHoliday));
            }
        }

        private Task<double> CalculateAverageAsync(IEnumerable<EmployeeModel> employees, Func<EmployeeModel, double> selector)
        {
            return Task<double>.Factory.StartNew(() =>
            {
                double sum = 0;
                int count = 0;

                foreach (var employee in employees)
                {
                    _cts.Token.ThrowIfCancellationRequested();
                    sum += selector(employee);
                    CalculatedEmployees += 1;
                    count++;
                }

                return count > 0 ? sum / count : 0;
            }, _cts.Token, TaskCreationOptions.LongRunning, TaskScheduler.Default);
        }

        private void StopCalculation(object parameter)
        {
            _isCalculating = false;
            _cts?.Cancel();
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
