using PT.Models;
using PT.Utils.Lab_9;
using PT.ViewModels;
using PT.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace PT.Commands.MenuPanelCommands
{
    public class AdvancedSearchCommand<T> : BaseCommand
    {
        private EmployeesDataGridViewModel _employeesDataGridViewModel;
        private readonly SmartCollection<T> _smartCollection;
        private ObservableCollection<T> _items;

        public AdvancedSearchCommand(SmartCollection<T> collection, EmployeesDataGridViewModel employeesDataGridViewModel)
        {
            _smartCollection = collection;
            _employeesDataGridViewModel = employeesDataGridViewModel;
        }

        public override void Execute(object parameter)
        {
            if (_employeesDataGridViewModel.PropertySelected == null)
            {
                return;
            }
            if (_employeesDataGridViewModel.AdvancedSearchText == "")
            {
                _employeesDataGridViewModel.EmployeesView = CollectionViewSource.GetDefaultView(_smartCollection);
                _employeesDataGridViewModel.EmployeesView.Filter = _employeesDataGridViewModel.FilterEmployees;
                _employeesDataGridViewModel.EmployeesView.Refresh();
                return;
            }
            _items = new ObservableCollection<T>(_smartCollection.Find(_employeesDataGridViewModel.PropertySelected, _employeesDataGridViewModel.AdvancedSearchText));
            _employeesDataGridViewModel.EmployeesView = CollectionViewSource.GetDefaultView(_items);
            _employeesDataGridViewModel.EmployeesView.Filter = _employeesDataGridViewModel.FilterEmployees;
            _employeesDataGridViewModel.EmployeesView.Refresh();
        }
    }
}