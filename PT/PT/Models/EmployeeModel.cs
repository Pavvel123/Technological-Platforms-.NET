using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace PT.Models
{
    public class EmployeeModel : INotifyPropertyChanged
    {
        private string _name;
        private string _surname;
        private int _internship;
        private double _salary;
        private string _position;

        public event PropertyChangedEventHandler PropertyChanged;
        public ObservableCollection<EmployeeModel> Subordinates { get; set; } = new ObservableCollection<EmployeeModel>();

        public string Name
        {
            get => _name;
            set
            {
                if (_name != value)
                {
                    _name = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Surname
        {
            get => _surname;
            set
            {
                if (_surname != value)
                {
                    _surname = value;
                    OnPropertyChanged();
                }
            }
        }

        public int Internship
        {
            get => _internship;
            set
            {
                if (_internship != value)
                {
                    _internship = value;
                    OnPropertyChanged();
                }
            }
        }

        public double Salary
        {
            get => _salary;
            set
            {
                if (_salary != value)
                {
                    _salary = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Position
        {
            get => _position;
            set
            {
                if (_position != value)
                {
                    _position = value;
                    OnPropertyChanged();
                }
            }
        }


        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public override string ToString() => $"{Name} {Surname} ({Position})";
    }
}