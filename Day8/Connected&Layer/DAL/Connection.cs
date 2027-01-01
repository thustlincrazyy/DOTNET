using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace Connected_Layer.DAL
{
    public class Connection : IDisposable
    {
        static SqlConnection con;
        public Connection()
        {
            Console.WriteLine("Establishing Connection!!");
        }


        public SqlConnection getConnection()
        {
            if (con == null)
            {
                string str = Applicationproperties.getconstr();
                con = new SqlConnection(str);
            }
            return con;
        }
        public void Dispose()
        {
            if (con != null)
            {
                con.Dispose();
                con = null;
            }
        }

    }
}
