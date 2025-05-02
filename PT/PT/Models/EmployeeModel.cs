using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace PT.Models
{
    public class EmployeeModel
    {
        public string Name {  get; set; }
        public string Surname { get; set; }
        public int Internship { get; set; }
        public decimal Salary { get; set; }
        public string Position { get; set; }
        public ObservableCollection<EmployeeModel> Subordinates { get; set; }

        public EmployeeModel(string name, string surname, int internship, decimal salary, string position)
        {
            Name = name;
            Surname = surname;
            Internship = internship;
            Salary = salary;
            Position = position;
            Subordinates = new ObservableCollection<EmployeeModel>();
        }

        public static EmployeeModel GenerateEmployee(string name, string surname, int internship, decimal salary, string position)
        {
            return new EmployeeModel(name, surname, internship, salary, position);
        }

        public static List<EmployeeModel> GenerateEmployees()
        {
            EmployeeModel e1 = GenerateEmployee("Jan", "Kowalski", 10, 25000m, "CEO");
            EmployeeModel e2 = GenerateEmployee("Anna", "Nowak", 5, 15000m, "Manager");
            EmployeeModel e3 = GenerateEmployee("Piotr", "Wiśniewski", 3, 10000m, "Developer");
            e1.Subordinates.Add(e2);
            e2.Subordinates.Add(e3);
            return new List<EmployeeModel> {e1};
        }

        public override string ToString() => $"Name: {Name} {Surname}, Position: {Position}, Internship: {Internship}, Salary: {Salary}";
    }
}