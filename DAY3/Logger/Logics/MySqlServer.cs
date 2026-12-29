using System;
using System.Collections.Generic;
using System.Text;

namespace Logger.Logics
{
    public class MySqlServer : Database
    {
        //public void Insert()
        //{
        //    Console.WriteLine("Insert Done in MYSQL DB");
        //    Console.WriteLine("Logged : Insert Done in MYSQL");
        //}
        public override string GetDatabaseName()
        {
            return "MYSQL";
        }

        protected override void DoDelete()
        {
            Console.WriteLine("Update Done in MYSQL DB");
        }

        protected override void DoInsert()
        {
            Console.WriteLine("Insert Done in MYSQL DB");
        }

        protected override void DoUpdate()
        {
            Console.WriteLine("Update Done in MYSQL DB");
        }
    }
}
