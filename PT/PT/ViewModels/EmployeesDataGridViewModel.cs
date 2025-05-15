using PT.Commands.EmployeeCommands;
using PT.Commands.EmployeeTreeCommands;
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

        public ICommand CreateEmployeeCommand { get; }
        public ICommand DeleteEmployeeCommand { get; }

		public EmployeesDataGridViewModel(CompanyModel company)
        {
            _company = company;
            _company.Employees.CollectionChanged += (s, e) =>
            {
                OnPropertyChanged(nameof(Company));
            };
            CreateEmployeeCommand = new CreateEmployeeCommand(_company);
            DeleteEmployeeCommand = new DeleteEmployeeCommand(_company);
            _searchText = "";
            _employeesView = CollectionViewSource.GetDefaultView(_company.Employees);
            _employeesView.Filter = FilterEmployees;
        }

        private bool FilterEmployees(object obj)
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
