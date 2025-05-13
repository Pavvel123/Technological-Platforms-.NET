using PT.Models;
using PT.Utils;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Xml.Serialization;

namespace PT.XML.DataService
{
    public static class XmlDataService
    {
        public static void SerializeCompany(CompanyModel company, string path)
        {
            try
            {
                var serializer = new XmlSerializer(typeof(CompanyModel));
                using (var writer = new StreamWriter(path)) { 
                    serializer.Serialize(writer, company);
                }
                MessageBox.Show("Succes in serialization.", "SUCCES", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex) {
                MessageBox.Show($"Error in serialization: {ex.Message}", "ERROR", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public static CompanyModel DeserializeCompany(string path) {

            try
            {
                var serializer = new XmlSerializer(typeof(CompanyModel));
                using (var reader = new StreamReader(path)) {
                    var result = (CompanyModel)serializer.Deserialize(reader);

                    foreach (var employee in result.Employees)
                    {
                        employee.Id = IdGenerator.Generate();
                        UpdateSubordinatesIds(employee);
                    }

                    return result;
                }
            }
            catch (Exception ex) {
                MessageBox.Show($"Error in deserialization: {ex.Message}", "ERROR", MessageBoxButton.OK, MessageBoxImage.Error);
                return null;
            }
            
        }

        private static void UpdateSubordinatesIds(EmployeeModel employee)
        {
            foreach (var subordinate in employee.Subordinates)
            {
                subordinate.Id = IdGenerator.Generate();
                UpdateSubordinatesIds(subordinate);
            }
        }
    }
}
