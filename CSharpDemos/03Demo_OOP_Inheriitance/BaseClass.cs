using System;
using System.Collections.Generic;
using System.Text;

namespace _03Demo_OOP_Inheriitance
{
    public class BaseClass
        
    {
        //method of base class only
        public void Show()
        {
            Console.WriteLine("hi from base class");
        }

        //base class give permission to override to his dervied class
        public virtual void Greet(string name)
        {
            Console.WriteLine($"Hello, {name}!");
        }

        
    }
}
