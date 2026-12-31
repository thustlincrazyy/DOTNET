using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace C__AutoProperties
{
    public class Emp 
    {
        //prop+tab
        public int Id { get; set; }
        public string Name { get; set; }
        public double? Sal { get; set; }

        public string disp()
        {
            return $"Id: {Id}, Name: {Name}, Salary: {Sal}";
        }
    }
}
