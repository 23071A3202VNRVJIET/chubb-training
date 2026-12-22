
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    internal class ReportService
    {
        public void Generate(string reportType)
        {

            if (reportType == "PDF")
            {

                Console.WriteLine("Generating PDF report");

            }

            else if (reportType == "Excel")
            {

                Console.WriteLine("Generating Excel report");
            }

            // for adding new functionality you change the code
            else if (reportType == "CSV")
            {

                Console.WriteLine("Generating CSV report");
            }
        }
    }
}
