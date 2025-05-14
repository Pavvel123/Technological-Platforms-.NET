using PT.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace PT.XML.LINQ
{
    public static class XHTML
    {
        public static void GenerateEmployeeTable(CompanyModel companyModel, string outputPath)
        {
            var htmlDoc = new XDocument(
                new XDocumentType("html", null, null, null),
                new XElement("head",
                    new XElement("table",
                    new XElement("thead",
                    new XElement("tr",
                    new XElement("th", "Name"),
                    new XElement("th", "Surname"),
                    new XElement("th", "Internship"),
                    new XElement("th", "Salary"),
                    new XElement("th", "Position"))),

                    new XElement("tbody",
                    companyModel.Employees.Select(employee =>
                    new XElement("tr",
                    new XElement("td", employee.Name),
                    new XElement("td", employee.Surname),
                    new XElement("td", employee.Position),
                    new XElement("td", employee.Internship),
                    new XElement("td", employee.Salary.ToString("C"))
                              )
                            )
                    )
                )))
                ;
            htmlDoc.Save(outputPath);
        }
    }
}
