using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    interface IReport
    {
        void Generate();
    }

    class PdfReport : IReport
    {
        public void Generate()
        {
            Console.WriteLine("Generating PDF report");
        }
    }

    class ExcelReport : IReport
    {
        public void Generate()
        {
            Console.WriteLine("Generating Excel report");
        }
    }

    class CsvReport : IReport
    {
        public void Generate()
        {
            Console.WriteLine("Generating CSV report");
        }
    }

}
