using System;
using System.Collections.Generic;
using System.Text;

namespace Sealed.Logics
{
    //public sealed class Person
    public  class Person
    {
        public string name;
        public Person(string nm)
        {
           name=nm; 
        }
        public virtual void Disp()
        {
            Console.WriteLine($"{name}");
        }
    }
}
