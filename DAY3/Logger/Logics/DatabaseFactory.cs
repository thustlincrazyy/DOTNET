using System;
using System.Collections.Generic;
using System.Text;

namespace Logger.Logics
{
    public class DatabaseFactory
    {
        public Database GetSomeDatabase(int choice)
        {
            switch (choice)
            {
                case 1:
                    return new MySqlServer();
                case 2:
                    return new OracleServer();
                default:
                    return null;
            }
        }
    }
}
