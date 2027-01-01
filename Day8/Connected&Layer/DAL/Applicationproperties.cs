using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;

namespace Connected_Layer.DAL
{
    class Applicationproperties
    {
        static string str = @"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=IETDB;Integrated Security=True;";

        public static string getconstr()
        {
            return str;
        }
    }
}
