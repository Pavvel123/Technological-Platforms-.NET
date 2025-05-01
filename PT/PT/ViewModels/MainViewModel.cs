using PT.Commands;
using PT.Commands.EmployeeCommands;
using PT.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Xaml;

namespace PT.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private EmployeeModel _selectedEmployee;

        public ObservableCollection<EmployeeModel> Employees { get; set; } = new ObservableCollection<EmployeeModel>();

        public EmployeeModel? SelectedEmployee
        {
            get;// => _selectedEmployee;
            set;// => Set(ref _selectedEmployee, value);
        }

        public ICommand GenerateEmployeesCommand { get; }
        public ICommand ShowVersionCommand { get; }
        public ICommand ExitCommand { get; }
        public ICommand CreateEmployeeCommand { get; }
        public ICommand DeleteEmployeeCommand { get; }

        public MainViewModel()
        {
            GenerateEmployeesCommand = new GenerateEmployeesCommand(Employees);
            ShowVersionCommand = new ShowVersionCommand();
            ExitCommand = new ExitCommand();
            CreateEmployeeCommand = new CreateEmployeeCommand();
            DeleteEmployeeCommand = new DeleteEmployeeCommand(Employees);
        }
    }
}
    