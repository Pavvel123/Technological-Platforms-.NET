using PT.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PT.Commands.EmployeeCommands
{
    public class GenerateEmployeesCommand : BaseCommand
    {
        private readonly CompanyModel _company;

        public GenerateEmployeesCommand(CompanyModel company)
        {
            _company = company;
        }

        public override void Execute(object parameter)
        {
            List<EmployeeModel> employees = EmployeeModel.GenerateEmployees(10000);
            _company.PopulateEmployees(employees);
        }
    }
}
