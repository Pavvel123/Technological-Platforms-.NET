using PT.Models;
using PT.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace PT.Commands.NewEmployeeFormCommands
{
    public class ConfirmAddingEmployeeCommand : BaseCommand
    {
        private readonly AddEmployeeViewModel _addEmployeeViewModel;
        private readonly CompanyModel _company;

        public ConfirmAddingEmployeeCommand(CompanyModel company, AddEmployeeViewModel addEmployeeViewModel)
        {
            _company = company;
            _addEmployeeViewModel = addEmployeeViewModel;
        }

        public override void Execute(object parameter)
        {
            try
            {
                EmployeeModel newEmployee = EmployeeModel.GenerateEmployee(
                    _addEmployeeViewModel.Name,
                    _addEmployeeViewModel.Surname,
                    _addEmployeeViewModel.Internship,
                    _addEmployeeViewModel.Salary,
                    _addEmployeeViewModel.Position,
                    _addEmployeeViewModel.PrimaryHolidays,
                    _addEmployeeViewModel.AdditionalHolidays,
                    _addEmployeeViewModel.HolidayMonth
                );
                _addEmployeeViewModel.SupervisorEmployee.AddSubordinate(newEmployee);
                _company.AddEmployee(newEmployee);
                _addEmployeeViewModel.CloseAction();
            }
            catch (ArgumentException e)
            {
                MessageBox.Show(e.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
