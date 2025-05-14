using PT.Commands;
using PT.Commands.EmployeeCommands;
using PT.Commands.EmployeeTreeCommands;
using PT.Commands.MenuPanelCommands;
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
            get
            {
                return _company;
            }
            set
            {
                _company = value;
                OnPropertyChanged(nameof(Company));
            }
        }

        private EmployeeModel? _selectedEmployee;
        public EmployeeModel? SelectedEmployee
        {
            get
            {
                return _selectedEmployee;
            }
            set
            {
                _selectedEmployee = value;
                OnPropertyChanged(nameof(SelectedEmployee));
                if (SelectedEmployee != null)
                {
                    RecursiveEmployeeTree = _company.RecursiveEmployeesToString(SelectedEmployee);
                    
                    SelectedEmployee.Subordinates.CollectionChanged += (s, e) =>
                    {
                        RecursiveEmployeeTree = _company.RecursiveEmployeesToString(SelectedEmployee);
                    };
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
            get
            {
                return _recursiveEmployeeTree;
            }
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

        public MainViewModel()
        {
            SelectedEmployee = null;
            Company = new CompanyModel();
            GenerateEmployeesCommand = new GenerateEmployeesCommand(Company);
            ShowVersionCommand = new ShowVersionCommand();
            ExitCommand = new ExitCommand();
            CreateEmployeeCommand = new CreateEmployeeCommand(Company);
            DeleteEmployeeCommand = new DeleteEmployeeCommand(Company);
            LinqCommand = new LinqCommand(Company);
            SerializeCommand = new SerializeCommand(Company);
            DeserializeCommand = new DeserializeCommand(Company);
            XPathCommand = new XPathCommand();
            XhtmlCommand = new XhtmlCommand(Company);
        }
    }
}
    