using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{

        class Manager : Employee
        {
            public override void Work()
            {
                Console.WriteLine("Developer is writing code");
            }
        }

}