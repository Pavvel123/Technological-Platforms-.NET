using PT.Models;
using PT.ViewModels;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
    /// Logika interakcji dla klasy EmployeesDataGridView.xaml
    /// </summary>
    public partial class EmployeesDataGridView : Window
    {
        public EmployeesDataGridView(ObservableCollection<EmployeeModel> employees)
        {
            InitializeComponent();
            EmployeesDataGridViewModel vm = new EmployeesDataGridViewModel(employees);
            DataContext = vm;
        }
    }
}
