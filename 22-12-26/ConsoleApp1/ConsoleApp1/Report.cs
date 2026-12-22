using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    abstract class Report
    {
        public string Title { get; set; } = "";

        public abstract void Generate();

        public void DisplayTitle()
        {
            Console.WriteLine($"Report: {Title}");
        }
    }

    class PdfReport : Report // Take the data and generate pdf
    {
        public override void Generate()
        {
            Console.WriteLine("Generating PDF report");
        }
    }

    class ExcelReport : Report // // Take the data and generate Excel
    {
        public override void Generate()
        {
            Console.WriteLine("Generating Excel report");
        }
    }


    class CsvReport : Report // Take the data and generate Csv
    {
        public override void Generate()
        {
            Console.WriteLine("Generating CSV report");
        }
    }

}
