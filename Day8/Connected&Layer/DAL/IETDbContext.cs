using Connected_Layer.models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace Connected_Layer.DAL
{
    internal class IETDbContext
    {
        Connection con;
        SqlConnection conn;
        public IETDbContext()
        {
            con = new Connection();
            this.conn = con.getConnection();

           
        }
        public List<IET> Getall()
        {

            List <IET> allEmps = new List<IET>();
            string selectQuery = "SELECT * FROM IET";
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = conn;
                cmd.CommandText = selectQuery;
                cmd.CommandType = System.Data.CommandType.Text;

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    allEmps.Add(new IET()
                    {
                            Id = Convert.ToInt32(reader["Id"]),
                            Name = reader["Name"].ToString(),
                            Role = reader["Role"].ToString()
                    });
                }
                conn.Close();
            }
            return allEmps;
        }

        public IET getbyid(int id)
        {
            List<IET> allEmps = Getall();

            var result = (from emp in allEmps
                          where emp.Id == id
                          select emp).FirstOrDefault();
            //if(result != null)
            return result;

        }

        public int insert(IET e)
        {
            string insertQuery = $"Insert into IET values({e.Id},'{e.Name}','{e.Role}')";

            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = conn;
                cmd.CommandText = insertQuery;
                cmd.CommandType = System.Data.CommandType.Text;
                conn.Open();
                int n = cmd.ExecuteNonQuery();
                conn.Close();
                return n;
            }
        }

        public int update(IET e)
        {
            string updateQuery = $"Update IET set Name='{e.Name}',Role='{e.Role}' where Id={e.Id};";


            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = conn;
                cmd.CommandText = updateQuery;
                cmd.CommandType = System.Data.CommandType.Text;
                conn.Open();
                int n = cmd.ExecuteNonQuery();
                conn.Close();
                return n;
            }
        }

        public int delete(int idddd)
        {

            string updateQuery = $"Delete from IET where Id={idddd};";

            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = conn;
                cmd.CommandText = updateQuery;
                cmd.CommandType = System.Data.CommandType.Text;
                conn.Open();
                int n = cmd.ExecuteNonQuery();
                conn.Close();
                return n;
            }
        }
    }
}
