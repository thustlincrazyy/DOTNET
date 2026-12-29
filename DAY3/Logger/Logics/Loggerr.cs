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
        //public void Log(string message)
        //{
        //    Console.WriteLine($"Logged - {message} at {DateTime.Now.ToString()}");

        //}
        public void Log(string message)
        {
            Console.WriteLine($"Logged - {message} at {DateTime.Now.ToString()}");
            string Filepath = @"C:\Users\Tejaswini Kapure\CDAC\DOTNET\DAY3\Logger\Data\log.txt";

            FileStream fs = null;

            if (File.Exists(Filepath))
            {
                fs = new FileStream(Filepath, FileMode.Append, FileAccess.Write);
            }
            else
            {
                fs = new FileStream(Filepath, FileMode.Create, FileAccess.Write);
            }

            StreamWriter writer = new StreamWriter(fs);

            writer.WriteLine($"Logged - {message} at {DateTime.Now}");

            writer.Flush();
            writer.Close();
            fs.Close();

            Console.WriteLine("Log saved successfully!");
        }
    }
}
