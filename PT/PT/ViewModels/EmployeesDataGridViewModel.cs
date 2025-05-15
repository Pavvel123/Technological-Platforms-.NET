using PT.Commands.EmployeeCommands;
using PT.Commands.EmployeeTreeCommands;
using PT.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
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
        }

        public void DODO()
        {

        }

        public delegate void CellEditEndingEventHandler(object sender, DataGridCellEditEndingEventArgs e);
        public event CellEditEndingEventHandler CellEditEnding;
        protected virtual void OnCellEditEnding(DataGridCellEditEndingEventArgs e)
        {
            CellEditEnding?.Invoke(this, e);
        }
    }
}
