using PT.Commands.NewEmployeeFormCommands;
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

        public ICommand ConfirmAddingEmployeeCommand { get; }
        public ICommand CancelAddingEmployeeCommand { get; }

        public Action CloseAction { get; set; }

        public AddEmployeeViewModel(EmployeeModel supervisorEmployee)
        {
            SupervisorEmployee = supervisorEmployee;
            ConfirmAddingEmployeeCommand = new ConfirmAddingEmployeeCommand(this);
        }
    }
}
