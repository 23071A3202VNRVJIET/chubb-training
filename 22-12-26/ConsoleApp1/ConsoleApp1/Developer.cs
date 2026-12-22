using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    class Developer : Employee
    {
        public override void Work()
        {
            Console.WriteLine("Developer is writing code");
        }

    }
}