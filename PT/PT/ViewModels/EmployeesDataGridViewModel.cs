using PT.Commands.EmployeeCommands;
using PT.Commands.EmployeeTreeCommands;
using PT.Commands.MenuPanelCommands;
using PT.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;

namespace PT.ViewModels
{
    public class EmployeesDataGridViewModel : BaseViewModel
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

        private ICollectionView _employeesView;
        public ICollectionView EmployeesView
        {
            get => _employeesView;
            set
            {
                _employeesView = value;
                OnPropertyChanged(nameof(EmployeesView));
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
            }
        }

        private string _searchText;

        public string SearchText
        {
            get => _searchText;
            set
            {
                if (_searchText == value)
                {
                    return;
                }
                _searchText = value;
                OnPropertyChanged(nameof(SearchText));
                _employeesView.Refresh();
            }
        }

        private String _advancedSearchText;

        public string AdvancedSearchText
        {
            get => _advancedSearchText;
            set
            {
                _advancedSearchText = value;
                OnPropertyChanged(nameof(AdvancedSearchText));
            }
        }

        private String _propertySelected;

        public String PropertySelected
        {
            get => _propertySelected;
            set
            {
                _propertySelected = value;
                OnPropertyChanged(nameof(PropertySelected));
            }
        }

        private Type _dataType;
        public Type DataType 
        {
            get => _dataType ;
            set
            {
                _dataType = value;
                OnPropertyChanged(nameof(DataType));
            }
        }

        public ICommand CreateEmployeeCommand { get; }
        public ICommand DeleteEmployeeCommand { get; }

        public ICommand AdvancedSearchCommand { get; }

		public EmployeesDataGridViewModel(CompanyModel company)
        {
            _company = company;
            _company.Employees.CollectionChanged += (s, e) =>
            {
                OnPropertyChanged(nameof(Company));
            };
            CreateEmployeeCommand = new CreateEmployeeCommand(_company);
            DeleteEmployeeCommand = new DeleteEmployeeCommand(_company);
            AdvancedSearchCommand = new AdvancedSearchCommand<EmployeeModel>(_company.Employees,this);
            _dataType = typeof(EmployeeModel);
            _searchText = "";
            _employeesView = CollectionViewSource.GetDefaultView(_company.Employees);
            _employeesView.Filter = FilterEmployees;
            _advancedSearchText = "";
        }

        public bool FilterEmployees(object obj)
        {
            if (obj is EmployeeModel employee)
            {
                return employee.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                       employee.Surname.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                       employee.Position.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                       employee.Salary.ToString().Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                       employee.Internship.ToString().Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                       employee.Holiday.PrimaryHoliday.ToString().Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                       employee.Holiday.AdditionalHoliday.ToString().Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                       employee.Holiday.HolidayMonth.ToString().Contains(SearchText, StringComparison.OrdinalIgnoreCase);
            }

            return false;
        }


    }
}
