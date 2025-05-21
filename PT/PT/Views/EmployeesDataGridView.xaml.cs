using PT.Enums;
using PT.Models;
using PT.ViewModels;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;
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
    /// Logika interakcji dla klasy EmployeesDataGridView.xaml
    /// </summary>
    public partial class EmployeesDataGridView : Window
    {
        private EmployeeModel _editedEmployee;
        private EmployeesDataGridViewModel _vm;
        public EmployeesDataGridView(CompanyModel company)
        {
            InitializeComponent();
            _vm = new EmployeesDataGridViewModel(company);
            DataContext = _vm;
        }

        private void DataGrid_CellEditEnding(object sender, DataGridCellEditEndingEventArgs e)
        {
            if (EmployeesDataGrid.SelectedItem is EmployeeModel employee)
            {
                try
                {
                    if (e.Column.Header.ToString() == "Name")
                    {
                        employee.Name = ((TextBox)e.EditingElement).Text;
                    }
                    else if (e.Column.Header.ToString() == "Surname")
                    {
                        employee.Surname = ((TextBox)e.EditingElement).Text;
                    }
                    else if (e.Column.Header.ToString() == "Position")
                    {
                        employee.Position = ((TextBox)e.EditingElement).Text;
                    }
                    else if (e.Column.Header.ToString() == "Salary")
                    {
                        employee.Salary = decimal.Parse(((TextBox)e.EditingElement).Text);
                    }
                    else if (e.Column.Header.ToString() == "Internship")
                    {
                        employee.Internship = int.Parse(((TextBox)e.EditingElement).Text);
                    }
                    else if (e.Column.Header.ToString() == "Primary holiday")
                    {
                        employee.Holiday.PrimaryHoliday = int.Parse(((TextBox)e.EditingElement).Text);
                    }
                    else if (e.Column.Header.ToString() == "Additional holiday")
                    {
                        employee.Holiday.AdditionalHoliday = int.Parse(((TextBox)e.EditingElement).Text);
                    }
                    else if (e.Column.Header.ToString() == "Holiday month")
                    {
                        employee.Holiday.HolidayMonth = (Month)Enum.Parse(typeof(Month), ((TextBox)e.EditingElement).Text, true);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    // Revert changes
                    if (e.Column.Header.ToString() == "Name")
                    {
                        ((TextBox)e.EditingElement).Text = _editedEmployee.Name;
                    }
                    else if (e.Column.Header.ToString() == "Surname")
                    {
                        ((TextBox)e.EditingElement).Text = _editedEmployee.Surname;
                    }
                    else if (e.Column.Header.ToString() == "Position")
                    {
                        ((TextBox)e.EditingElement).Text = _editedEmployee.Position;
                    }
                    else if (e.Column.Header.ToString() == "Salary")
                    {
                        ((TextBox)e.EditingElement).Text = _editedEmployee.Salary.ToString();
                    }
                    else if (e.Column.Header.ToString() == "Internship")
                    {
                        ((TextBox)e.EditingElement).Text = _editedEmployee.Internship.ToString();
                    }
                    else if (e.Column.Header.ToString() == "Primary holiday")
                    {
                        ((TextBox)e.EditingElement).Text = _editedEmployee.Holiday.PrimaryHoliday.ToString();
                    }
                    else if (e.Column.Header.ToString() == "Additional holiday")
                    {
                        ((TextBox)e.EditingElement).Text = _editedEmployee.Holiday.AdditionalHoliday.ToString();
                    }
                    else if (e.Column.Header.ToString() == "Holiday month")
                    {
                        ((TextBox)e.EditingElement).Text = _editedEmployee.Holiday.HolidayMonth.ToString();
                    }
                }
            }
        }

        private void EmployeesDataGrid_BeginningEdit(object sender, DataGridBeginningEditEventArgs e)
        {
            if (EmployeesDataGrid.SelectedItem is EmployeeModel employee)
            {
                _editedEmployee = EmployeeModel.GenerateEmployee
                (
                    employee.Name,
                    employee.Surname,
                    employee.Internship,
                    employee.Salary,
                    employee.Position,
                    employee.Holiday.PrimaryHoliday,
                    employee.Holiday.AdditionalHoliday,
                    employee.Holiday.HolidayMonth
                );
            }
        }

        private void ComboBoxFocus(object sender, RoutedEventArgs e)
        {
            if (PropertySelector.Items.Count == 0)
            {
                var properties = _vm.DataType.GetProperties();

                var allowedProperties = properties.Where(p => p.PropertyType == typeof(String) || p.PropertyType == typeof(int)).Select(p => p.Name).ToList();
                
                PropertySelector.ItemsSource = allowedProperties;
            }
        }

    }
}
