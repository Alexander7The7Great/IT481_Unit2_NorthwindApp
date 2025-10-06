using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace DAL
{
    public class CustomerDB
    {
        private string _connectionString;

        // Constructor takes a connection string
        public CustomerDB(string connectionString)
        {
            _connectionString = connectionString;
        }

        // Return number of customers
        public int GetCustomerCount()
        {
            int count = 0;
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Customers", conn);
                count = (int)cmd.ExecuteScalar();
            }
            return count;
        }

        // Return list of customer last names
        public List<string> GetCustomerLastNames()
        {
            List<string> names = new List<string>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT ContactName FROM Customers", conn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    names.Add(reader["ContactName"].ToString());
                }
            }
            return names;
        }
    }
}

