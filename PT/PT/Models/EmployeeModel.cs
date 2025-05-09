using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace PT.Models
{
    public class EmployeeModel
    {
        public Guid Id { get; set; }

        private string _name;
        public string Name
        {
            get => _name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentNullException(nameof(Name), "Name cannot be null or empty.");
                }
                _name = value;
            }
        }

        private string _surname;
        public string Surname
        {
            get => _surname;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentNullException(nameof(Surname), "Surname cannot be null or empty.");
                }
                _surname = value;
            }
        }

        private int _internship;
        public int Internship
        {
            get => _internship;
            set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(Internship), "Internship cannot be negative.");
                }
                _internship = value;
            }
        }

        private decimal _salary;
        public decimal Salary
        {
            get => _salary;
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(Salary), "Salary must be positive.");
                }
                _salary = value;
            }
        }

        private string _position;
        public string Position
        {
            get => _position;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentNullException(nameof(Position), "Position cannot be null or empty.");
                }
                _position = value;
            }
        }
        public ObservableCollection<EmployeeModel> Subordinates { get; set; }
        public HolidayModel Holiday { get; set; }
        public string ShortToString => $"{Name} {Surname} ({Position})";

        public EmployeeModel(string name, string surname, int internship, decimal salary, string position)
        {
            Id = Guid.NewGuid();
            Name = name;
            Surname = surname;
            Internship = internship;
            Salary = salary;
            Position = position;
            Subordinates = new ObservableCollection<EmployeeModel>();
        }

        public static EmployeeModel GenerateEmployee(string name, string surname, int internship, decimal salary, string position)
        {
            try
            {
                return new EmployeeModel(name, surname, internship, salary, position);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static List<EmployeeModel> GenerateEmployees()
        {
            EmployeeModel e1 = GenerateEmployee("Jan", "Kowalski", 10, 25000m, "CEO");
            EmployeeModel e2 = GenerateEmployee("Anna", "Nowak", 5, 15000m, "Manager");
            EmployeeModel e3 = GenerateEmployee("Piotr", "Wiśniewski", 3, 10000m, "Developer");
            e1.AddSubordinate(e2);
            e2.AddSubordinate(e3);
            return new List<EmployeeModel> {e1};
        }

        public void AddSubordinate(EmployeeModel subordinateEmployee)
        {
            Subordinates.Add(subordinateEmployee);
        }

        public override string ToString() => $"Name: {Name} {Surname}, Position: {Position}, Internship: {Internship}, Salary: {Salary}";
    }
}