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
        private readonly CompanyModel _company;
        private CancellationTokenSource _cts;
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

        public ICommand StartCalculationCommand { get; }
        public ICommand StopCalculationCommand { get; }

        public AsyncViewModel(CompanyModel company)
        {
            _company = company;
            StartCalculationCommand = new RelayCommand(StartCalculation);
            StopCalculationCommand = new RelayCommand(StopCalculation);
            _calulatedEmployees = 0;
            EmployeesNumber = GetAllEmployees(company.Employees).Count * 3;
        }

        private async void StartCalculation(object parameter)
        {
            
            if (_isCalculating) return;
            _isCalculating = true;
            _cts = new CancellationTokenSource();

            try
            {
                while (_isCalculating && !_cts.Token.IsCancellationRequested)
                {
                    CalculatedEmployees = 0;
                    var employees = GetAllEmployees(_company.Employees);
                    EmployeesNumber = employees.Count * 3;

                    // Rozpocznij wszystkie obliczenia równolegle
                    var avgInternshipTask = CalculateAverageAsync(employees, e => e.Internship);
                    var avgSalaryTask = CalculateAverageAsync(employees, e => (double)e.Salary);
                    var avgHolidayTask = CalculateAverageAsync(employees, e => e.Holiday.PrimaryHoliday + e.Holiday.AdditionalHoliday);

                    // Czekaj na zakończenie wszystkich obliczeń
                    await Task.WhenAll(avgInternshipTask, avgSalaryTask, avgHolidayTask);

                    // Aktualizuj UI
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        AverageInternship = $"Average Internship: {avgInternshipTask.Result:F2} years";
                        AverageSalary = $"Average Salary: {avgSalaryTask.Result:C2}";
                        AverageHoliday = $"Average Holiday: {avgHolidayTask.Result:F2} days";
                        CalculatedEmployees = EmployeesNumber;
                        OnPropertyChanged(nameof(AverageInternship));
                        OnPropertyChanged(nameof(AverageSalary));
                        OnPropertyChanged(nameof(AverageHoliday));
                    });

                    // Odczekaj sekundę przed następnym obliczeniem
                    await Task.Delay(1000, _cts.Token);
                }
            }
            catch (OperationCanceledException)
            {
                // Anulowanie jest oczekiwane - nic nie robimy
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error in calculation: {ex.Message}");
            }
            finally
            {
                _isCalculating = false;
            }
        }

        private void StopCalculation(object parameter)
        {
            _isCalculating = false;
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
                    _cts.Token.ThrowIfCancellationRequested();
                    sum += selector(employee);
                    CalculatedEmployees += 1;
                    OnPropertyChanged(nameof(CalculatedEmployees));
                    count++;
                }

                return count > 0 ? sum / count : 0;
            }, _cts.Token);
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
