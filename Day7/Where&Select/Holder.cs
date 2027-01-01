using System;
using System.Collections.Generic;
using System.Text;

namespace Where_Select
{
    // POCO class
    public class Holder
    {
        public string HName { get; set; }
        public string HAddress { get; set; }
        public void EmpDetails()
        {
            Console.WriteLine($"Name: {HName}, Address: {HAddress}");
        }
    }
}
