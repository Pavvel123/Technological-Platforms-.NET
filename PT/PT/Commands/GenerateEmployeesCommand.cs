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
        private readonly ObservableCollection<EmployeeModel> _employees;

        public GenerateEmployeesCommand(ObservableCollection<EmployeeModel> employees)
        {
            _employees = employees;
        }

        public override void Execute(object parameter)
        {
            var ceo = new EmployeeModel { Name = "Jan", Surname = "Kowalski", Position = "CEO", Salary = 25000, Internship = 10 };
            var manager = new EmployeeModel { Name = "Anna", Surname = "Nowak", Position = "Manager", Salary = 15000, Internship = 5 };
            var developer = new EmployeeModel { Name = "Piotr", Surname = "Wiśniewski", Position = "Developer", Salary = 10000, Internship = 3 };

            ceo.Subordinates.Add(manager);
            manager.Subordinates.Add(developer);
            _employees.Add(ceo);
        }
    }
}
