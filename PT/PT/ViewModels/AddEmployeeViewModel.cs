using PT.Commands.NewEmployeeFormCommands;
using PT.Enums;
using PT.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace PT.ViewModels
{
    public class AddEmployeeViewModel : BaseViewModel
    {
        private EmployeeModel _supervisorEmployee;
        public EmployeeModel SupervisorEmployee
        {
            get => _supervisorEmployee;
            set
            {
                _supervisorEmployee = value;
                OnPropertyChanged(nameof(SupervisorEmployee));
            }
        }

        private string _name;
        public string Name
        {
            get => _name;
            set
            {
                _name = value;
                OnPropertyChanged(nameof(Name));
            }
        }

        private string _surname;
        public string Surname
        {
            get => _surname;
            set
            {
                _surname = value;
                OnPropertyChanged(nameof(Surname));
            }
        }

        private string _position;
        public string Position
        {
            get => _position;
            set
            {
                _position = value;
                OnPropertyChanged(nameof(Position));
            }
        }

        private int _internship;
        public int Internship
        {
            get => _internship;
            set
            {
                _internship = value;
                OnPropertyChanged(nameof(Internship));
            }
        }

        private decimal _salary;
        public decimal Salary
        {
            get => _salary;
            set
            {
                _salary = value;
                OnPropertyChanged(nameof(Salary));
            }
        }

        private int _primaryHolidays;
        public int PrimaryHolidays
        {
            get => _primaryHolidays;
            set
            {
                _primaryHolidays = value;
                OnPropertyChanged(nameof(PrimaryHolidays));
            }
        }

        private int _additionalHolidays;
        public int AdditionalHolidays
        {
            get => _additionalHolidays;
            set
            {
                _additionalHolidays = value;
                OnPropertyChanged(nameof(AdditionalHolidays));
            }
        }

        private Month _holidayMonth;
        public Month HolidayMonth
        {
            get => _holidayMonth;
            set
            {
                _holidayMonth = value;
                OnPropertyChanged(nameof(HolidayMonth));
            }
        }

        public ICommand ConfirmAddingEmployeeCommand { get; }

        public Action CloseAction { get; set; }

        public AddEmployeeViewModel(CompanyModel company, EmployeeModel supervisorEmployee)
        {
            _supervisorEmployee = supervisorEmployee;
            _name = supervisorEmployee.Name;
            _surname = supervisorEmployee.Surname;
            _position = supervisorEmployee.Position;
            _internship = supervisorEmployee.Internship;
            _salary = supervisorEmployee.Salary;
            _primaryHolidays = supervisorEmployee.Holiday.PrimaryHoliday;
            _additionalHolidays = supervisorEmployee.Holiday.AdditionalHoliday;
            _holidayMonth = supervisorEmployee.Holiday.HolidayMonth;
            ConfirmAddingEmployeeCommand = new ConfirmAddingEmployeeCommand(company, this);
        }
    }
}
