using System;
using System.Collections.Generic;
using System.Text;

namespace MulticastDelegate.Logics
{
    internal class AnnualFunction
    {
        public void Welcome()
        {
            Console.WriteLine("Welcoming..");
        }

        public void Speech()
        {
            Console.WriteLine("Boring Speech..");
        }

       
        public void GuestSpeech()
        {
            Console.WriteLine("Boring Guest Speech..");
        }

        public void Dance()
        {
            Console.WriteLine("Dance..");
        }

        public void WrapUp()
        {
            Console.WriteLine("Packup..");
        }
    }
}
