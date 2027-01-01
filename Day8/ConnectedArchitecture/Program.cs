using Microsoft.Data.SqlClient;
using System.Data.SqlTypes;

namespace ConnectedArchitecture
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string constr = "Data Source=(LocalDB)\\MSSQLLocalDB;Initial Catalog=IETDB;Integrated Security=True;";

            #region Select query
            //SqlConnection con = new SqlConnection(constr);
            //SqlCommand cmd = new SqlCommand();
            //cmd.Connection = con;
            //cmd.CommandText = "Select * From Emp;";
            //cmd.CommandType = System.Data.CommandType.Text;
            //con.Open();
            //SqlDataReader reader = cmd.ExecuteReader();
            //while (reader.Read())
            //{ 
            //    int id = Convert.ToInt32(reader["ID"]);
            //    string nm = reader["Name"].ToString();
            //    string add = reader["Address"].ToString();
            //    Console.WriteLine($"Id:{id}, Name:{nm}, Address:{add}");
            //}
            //con.Close(); 
            #endregion

            #region Insert query
            //SqlConnection con = new SqlConnection(constr);
            //SqlCommand cmd = new SqlCommand();
            //cmd.Connection = con;
            //cmd.CommandText = "Insert Into Emp Values(4,'Ramesh','Pune');";
            //cmd.CommandType = System.Data.CommandType.Text;
            //con.Open();
            //int noOfRowsAffected = cmd.ExecuteNonQuery();
            //con.Close();
            //if (noOfRowsAffected > 0)
            //{
            //    Console.WriteLine("Inserted");
            //}
            //else
            //{
            //    Console.WriteLine("Not Inserted");
            //}
            #endregion

            #region Update query
            //SqlConnection con = new SqlConnection(constr);
            //SqlCommand cmd = new SqlCommand();
            //cmd.Connection = con;
            //cmd.CommandText = "Update Emp Set Name='riya',Address='gujrat' where Id=4;";
            //cmd.CommandType = System.Data.CommandType.Text;
            //con.Open();
            //int noOfRowsAffected = cmd.ExecuteNonQuery();
            //con.Close();
            //if (noOfRowsAffected > 0)
            //{
            //    Console.WriteLine("Updated");
            //}
            //else
            //{
            //    Console.WriteLine("Not Updated");
            //}
            #endregion

            #region Delete query
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = "Delete from Emp where Id=4;";
            cmd.CommandType = System.Data.CommandType.Text;
            con.Open();
            int noOfRowsAffected = cmd.ExecuteNonQuery();
            con.Close();
            if (noOfRowsAffected > 0)
            {
                Console.WriteLine("Deleted");
            }
            else
            {
                Console.WriteLine("Not Deleted");
            }
#endregion
        }
    }
}
