using PT.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace PT.Views
{
    /// <summary>
    /// Logika interakcji dla klasy AddEmployeeDialog.xaml
    /// </summary>
    public partial class AddEmployeeView : Window
    {
        public EmployeeModel NewEmployee { get; private set; }

        public AddEmployeeView()
        {
            InitializeComponent();
        }



        private void AddButton_Click(object sender, RoutedEventArgs e)
        {/*
            if (!double.TryParse(SalaryTextBox.Text, out double salary))
            {
                MessageBox.Show("Wprowadź poprawną wartość wynagrodzenia");
                return;
            }

            NewEmployee = new EmployeeModel
            {
                Name = NameTextBox.Text,
                Surname = SurnameTextBox.Text,
                Position = PositionTextBox.Text,
                Salary = salary, 
                Internship = 0
            };

            DialogResult = true;
            Close();*/
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
