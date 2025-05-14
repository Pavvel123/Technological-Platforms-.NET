using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.XPath;

namespace PT.XML.XPath
{
    public static class XPathQuery
    {
        public static String query(String filePath, String expression)
        {
            XPathNavigator nav;
            XPathDocument doc;
            XPathNodeIterator iterator;
            String queryResult = "";
            doc = new XPathDocument(filePath);
            nav = doc.CreateNavigator();
            //TEMP
            expression = "//Employee[not(Internship = preceding-sibling::Employee/Internship)]";
            iterator = nav.Select(expression);

            while (iterator.MoveNext())
            {
                var name = iterator.Current.SelectSingleNode("Name");
                var surname = iterator.Current.SelectSingleNode("Surname");
                var internship = iterator.Current.SelectSingleNode("Internship");
                var salary = iterator.Current.SelectSingleNode("Salary");
                var position = iterator.Current.SelectSingleNode("Position");

                queryResult += string.Format("Employee:\n \tName: {0}\n \tSurname: {1}\n \tInternship: {2}\n \tSalary: {3}\n \tPosition: {4}\n", name, surname, internship, salary, position);
            }
            return queryResult;
        }
    }
}
