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
                        if (e.NewItems != null)
                        {
                            RecursiveEmployeeTree = _company.RecursiveEmployeesToString(SelectedEmployee);
                            //foreach (EmployeeModel employee in e.NewItems)
                            //{
                            //    employee.PropertyChanged += (s, e) =>
                            //    {
                            //        if (e.PropertyName == nameof(EmployeeModel.Subordinates))
                            //        {
                            //        }
                            //    };
                            //}
                        }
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

        public MainViewModel()
        {
            SelectedEmployee = null;
            Company = new CompanyModel();
            GenerateEmployeesCommand = new GenerateEmployeesCommand(_company);
            ShowVersionCommand = new ShowVersionCommand();
            ExitCommand = new ExitCommand();
            CreateEmployeeCommand = new CreateEmployeeCommand();
            DeleteEmployeeCommand = new DeleteEmployeeCommand(_company);

            
        }
    }
}
    