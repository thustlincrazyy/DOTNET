using Microsoft.Data.SqlClient;
using System.Data;

namespace DisconnectedArchitecture
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string str = @"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=IETDB;Integrated Security=True;";
            SqlConnection con = new SqlConnection(str);
            SqlDataAdapter da = new SqlDataAdapter("Select * from IET", con);
            da.MissingSchemaAction = MissingSchemaAction.AddWithKey;
            DataTable dt = new DataTable();
            da.Fill(dt);
            foreach (DataRow row in dt.Rows)
            {
                Console.WriteLine($"Id: {row["Id"]}, Name: {row["Name"]}, Role: {row["Role"]}");
            }

        }
    }
}
