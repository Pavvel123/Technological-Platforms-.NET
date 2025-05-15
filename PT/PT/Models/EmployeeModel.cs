using PT.Enums;
using PT.Utils;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

namespace PT.Models
{
    [Serializable]
    public class EmployeeModel
    {

        private int _id;
        [XmlIgnore]
        public int Id 
        {
            get => _id;
            set
            {
                _id = value;
            }
        }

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

        public EmployeeModel(string name, string surname, int internship, decimal salary, string position, int primaryHoliday, int additionalHoliday, Month holidayMonth)
        {
            _id = IdGenerator.Generate();
            _name = name;
            _surname = surname;
            _internship = internship;
            _salary = salary;
            _position = position;
            Subordinates = new ObservableCollection<EmployeeModel>();
            Holiday = new HolidayModel(primaryHoliday, additionalHoliday, holidayMonth);
        }

        public static EmployeeModel GenerateEmployee(string name, string surname, int internship, decimal salary, string position, int primaryHoliday, int additionalHoliday, Month holidayMonth)
        {
            try
            {
                return new EmployeeModel(name, surname, internship, salary, position, primaryHoliday, additionalHoliday, holidayMonth);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static List<EmployeeModel> GenerateEmployees(int count)
        {
            List<EmployeeModel> employees = new List<EmployeeModel>();
            NameGenerator nameGenerator = new NameGenerator();
            SurnameGenerator surnameGenerator = new SurnameGenerator();
            PositionGenerator positionGenerator = new PositionGenerator();
            Random random = new Random();
            for (int i = 0; i < count; i++)
            {
                string name = nameGenerator.Generate();
                string surname = surnameGenerator.Generate();
                int internship = random.Next(0, 15);
                decimal salary = random.Next(5000, 20000);
                string position = positionGenerator.Generate();
                int primaryHoliday = random.Next(1, 21);
                int additionalHoliday = random.Next(1, 11);
                Month holidayMonth = (Month)random.Next(1, 13);
                EmployeeModel employee = GenerateEmployee(name, surname, internship, salary, position, primaryHoliday, additionalHoliday, holidayMonth);
                employees.Add(employee);
            }

            foreach (var e in employees)
            {
                int eIndex = employees.IndexOf(e);
                int subIndex = random.Next(eIndex + 1, employees.Count);
                if (subIndex == employees.Count)
                {
                    break;
                }
                e.AddSubordinate(employees[subIndex]);
            }
            return employees;
        }

        public void AddSubordinate(EmployeeModel subordinateEmployee)
        {
            Subordinates.Add(subordinateEmployee);
        }

        public void RemoveAllSubordinates()
        {
            foreach (var sub in Subordinates)
            {
                sub.RemoveAllSubordinates();
            }
            Subordinates.Clear();
        }

        public override string ToString() => $"Id: {_id}, Name: {_name} {_surname}, Position: {_position}, Internship: {_internship}, Salary: {_salary}, {Holiday}";
    }
}