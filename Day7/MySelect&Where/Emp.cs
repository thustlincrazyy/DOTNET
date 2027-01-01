using System;
using System.Collections.Generic;
using System.Text;

namespace MySelect_Where
{
    public class Emp
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public void EmpDetails()
        {
            Console.WriteLine($"Id: {Id}, Name: {Name}, Address: {Address}");
        }

    }
}
