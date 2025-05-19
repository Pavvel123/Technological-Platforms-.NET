using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace PT.Utils.Lab_9
{
    public class SmartCollection<T> : ObservableCollection<T>
    {
        public void SortBy<K>(Expression<Func<T, K>> expression)
        {
            var property = (expression.Body as MemberExpression)?.Member as PropertyInfo;
            if (property != null)
            {
                throw new ArgumentException("Invalid property expression");
            }

            if (property.PropertyType.GetInterface("IComparable") == null)
            {
                throw new ArgumentException("Property must implement IComparable");
            }

            var items = this.ToList();
            items.Sort((x,y) =>
            {
                var xValue = (IComparable)property.GetValue(x);
                var yValue = (IComparable)property.GetValue(y);
                return xValue.CompareTo(yValue);
            });

            Clear();

            foreach (var item in items)
            {
                Add(item);
            }

            OnPropertyChanged(new PropertyChangedEventArgs("Item[]"));
            OnCollectionChanged(new System.Collections.Specialized.NotifyCollectionChangedEventArgs(System.Collections.Specialized.NotifyCollectionChangedAction.Reset));
        }

        public IEnumerable<T> Find<K>(Expression<Func<T, K>> expression, K value)
        {
            var property = (expression.Body as MemberExpression)?.Member as PropertyInfo;
            if (property == null)
                throw new ArgumentException("Invalid property expression");

            if (property.PropertyType != typeof(string) && property.PropertyType != typeof(int))
                throw new ArgumentException("Search is only supported for string or int properties");

            return this.Where(item =>
            {
                var propertyValue = property.GetValue(item);
                return propertyValue != null && propertyValue.Equals(value);
            });
        }

    }
}
