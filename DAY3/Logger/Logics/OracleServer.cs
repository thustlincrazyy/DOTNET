using System;
using System.Collections.Generic;
using System.Text;

namespace Logger.Logics
{
    public class OracleServer : Database
    {
        //public void Insert()
        //{
        //    Console.WriteLine("Insert Done in ORACLE DB");
        //    Console.WriteLine("Logged : Insert Done in ORACLE");
        //}
        public override string GetDatabaseName()
        {
            return "ORACLE";
        }

        protected override void DoDelete()
        {
            Console.WriteLine("Delete Done in ORACLE DB");
        }

        protected override void DoInsert()
        {
            Console.WriteLine("Insert Done in ORACLE DB");
        }

        protected override void DoUpdate()
        {
            Console.WriteLine("Update Done in ORACLE DB");
        }
    }
}
