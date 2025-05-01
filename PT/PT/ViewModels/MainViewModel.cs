using PT.Models;
using PT.ViewModels.Base;
using PT.ViewModels.Commands;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace PT.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private Employee _selectedEmployee;

        public ObservableCollection<Employee> Employees { get; set; } = new ObservableCollection<Employee>();

        // Aktualizowanie danych o pracownikach
        public Employee SelectedEmployee
        {
            get => _selectedEmployee;
            set => Set(ref _selectedEmployee, value);
        }

        // Komendy
        public ICommand GenerateDataCommand { get; }
        public ICommand ShowVersionCommand { get; }
        public ICommand ExitCommand { get; }
        public ICommand AddEmployeeCommand { get; }
        public ICommand DeleteEmployeeCommand { get; }

        public MainViewModel()
        {
            GenerateDataCommand = new RelayCommand(() => EmployeeCommands.GenerateExampleData(Employees));
            ShowVersionCommand = new RelayCommand(EmployeeCommands.ShowVersion);
            ExitCommand = new RelayCommand(() => Application.Current.Shutdown());
            AddEmployeeCommand = new RelayCommand(
                () => EmployeeCommands.AddEmployee(SelectedEmployee),
                () => SelectedEmployee != null
            );
            DeleteEmployeeCommand = new RelayCommand(
                () => EmployeeCommands.DeleteEmployee(SelectedEmployee, Employees),
                () => SelectedEmployee != null
            );
        }
    }
}
    