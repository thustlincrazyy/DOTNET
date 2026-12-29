using System;
using System.Collections.Generic;
using System.Text;

namespace ObserverPattern.Logics
{
    internal class Subscriber
    {
		private string sname;
        public Subscriber(string name)
        {
            sname = name;
        }
        public void ReceiveNotification(string title)
        {
            Console.WriteLine($"{sname} you have received notification : New video uploaded {title}");
        }


    }
}
