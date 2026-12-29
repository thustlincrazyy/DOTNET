using System;
using System.Collections.Generic;
using System.Text;

namespace Logger.Logics
{
    //singleton class
    public class Loggerr
    {
        private static Loggerr _logger = new Loggerr();
        private static Loggerr GetLogger()
        {
            return _logger;
        }
        public Loggerr()
        {
            Console.WriteLine("Logger obj is getting created..");        
        }
        public void Log(string message)
        {
            Console.WriteLine($"Logged - {message} at {DateTime.Now.ToString()}");
        }
    }
}
