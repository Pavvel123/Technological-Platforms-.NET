using PT.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PT.ViewModels
{
    public class EmployeesDataGridViewModel : BaseViewModel
    {
		private ObservableCollection<EmployeeModel> _employees;
		public ObservableCollection<EmployeeModel> Employees
        {
			get => _employees;
			set 
			{
				_employees = value;
				OnPropertyChanged(nameof(Employees));
			}
		}

		public EmployeesDataGridViewModel(ObservableCollection<EmployeeModel> employees)
        {
            _employees = employees;
        }
	}
}
