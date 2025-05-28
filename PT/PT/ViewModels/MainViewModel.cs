using PT.Commands;
using PT.Commands.EmployeeCommands;
using PT.Commands.EmployeeTreeCommands;
using PT.Commands.MenuPanelCommands;
using PT.Commands.MenuPanelCommands.Lab_10;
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
        private CompanyModel _company;

        public CompanyModel Company
        {
            get => _company;
            set
            {
                _company = value;
                OnPropertyChanged(nameof(Company));
            }
        }

        private EmployeeModel? _selectedEmployee;
        public EmployeeModel? SelectedEmployee
        {
            get => _selectedEmployee;
            set
            {
                _selectedEmployee = value;
                OnPropertyChanged(nameof(SelectedEmployee));
                if (SelectedEmployee != null)
                {
                    RecursiveEmployeeTree = _company.RecursiveEmployeesToString(SelectedEmployee);
                }
                else
                {
                    RecursiveEmployeeTree = null;
                }
            }
        }

        private string? _recursiveEmployeeTree;
        public string? RecursiveEmployeeTree
        {
            get => _recursiveEmployeeTree;
            set
            {
                _recursiveEmployeeTree = value;
                OnPropertyChanged(nameof(RecursiveEmployeeTree));
            }
        }

        public ICommand GenerateEmployeesCommand { get; }
        public ICommand ShowVersionCommand { get; }
        public ICommand ExitCommand { get; }
        public ICommand CreateEmployeeCommand { get; }
        public ICommand DeleteEmployeeCommand { get; }
        public ICommand LinqCommand { get; }
        public ICommand SerializeCommand { get; }
        public ICommand DeserializeCommand { get; }
        public ICommand XPathCommand { get; }
        public ICommand XhtmlCommand { get; }
        public ICommand ShowDataGridCommand { get; }
        public ICommand DelegateCommand { get; }
        public ICommand AsyncAwaitCommand { get; }
        public ICommand TaskCommand { get; }
        public ICommand BackgroundWorkerCommand { get; }


        public MainViewModel()
        {
            SelectedEmployee = null;
            _company = new CompanyModel();
            _company.Employees.CollectionChanged += (s, e) =>
            {
                OnPropertyChanged(nameof(Company));
            };
            GenerateEmployeesCommand = new GenerateEmployeesCommand(_company);
            GenerateEmployeesCommand.Execute(null);
            ShowVersionCommand = new ShowVersionCommand();
            ExitCommand = new ExitCommand();
            CreateEmployeeCommand = new CreateEmployeeCommand(_company);
            DeleteEmployeeCommand = new DeleteEmployeeCommand(_company);
            LinqCommand = new LinqCommand(_company);
            SerializeCommand = new SerializeCommand(_company);
            DeserializeCommand = new DeserializeCommand(_company);
            XPathCommand = new XPathCommand();
            XhtmlCommand = new XhtmlCommand(_company);
            ShowDataGridCommand = new ShowDataGridCommand(_company);
            DelegateCommand = new DelegateCommand(_company);
            AsyncAwaitCommand = new AsyncAwaitCommand(_company);
            TaskCommand = new TaskCommand(_company);
            BackgroundWorkerCommand = new BackgroundWorkerCommand(_company);
        }
    }
}
    