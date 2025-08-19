using System;
using System.Data;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_practice
{
    internal class datahandler
    {
        string connect = "Server = MONOX\\MSSQLSERVER01 ; Initial Catalog = belgiumCampusDB; Integrated Security = SSPI";
         public void Addstudent( string Name, string surname, string course, int age, string phone)
        {
            // we are creating a connection to database using sqlconnection class and our connection string 
            using (SqlConnection conn = new SqlConnection(connect))
            {
                // create a command to execute
                SqlCommand cmd = new SqlCommand("spAddStudent", conn);

                // state type of command
                cmd.CommandType = CommandType.StoredProcedure;

                // add our parameters
                //cmd.Parameters.AddWithValue("@studentNumber", studentNumber);
                cmd.Parameters.AddWithValue("@firstName", Name);
                cmd.Parameters.AddWithValue("@surname", surname);
                cmd.Parameters.AddWithValue("@course", course);
                cmd.Parameters.AddWithValue("@age", age);
                cmd.Parameters.AddWithValue("@phone", phone);

                // open our connnection 
                conn.Open();

                //execute our query
                cmd.ExecuteNonQuery();
            }
        }
        public void updatestudent(int studentNumber, string Name, string surname, string course, int age, string phone)
        {
            // we are creating a connection to database using sqlconnection class and our connection string 
            using (SqlConnection conn = new SqlConnection(connect))
            {
                // create a command to executw
                SqlCommand cmd = new SqlCommand("spUpdateStudent", conn);
                // state type of command
                cmd.CommandType = CommandType.StoredProcedure;

                // add our parameters
                cmd.Parameters.AddWithValue("@studentNumber", studentNumber);
                cmd.Parameters.AddWithValue("@firstName", Name);
                cmd.Parameters.AddWithValue("@surname", surname);
                cmd.Parameters.AddWithValue("@course", course);
                cmd.Parameters.AddWithValue("@age", age);
                cmd.Parameters.AddWithValue("@phone", phone);

                // open our connnection 
                conn.Open();

                //execute our query
                cmd.ExecuteNonQuery();
            }
        }
        // deletes all paremeter not studentnumber
        public void delete(int studentNumber)
        {
            // we are creating a connection to database using sqlconnection class and our connection string 
            using (SqlConnection conn = new SqlConnection(connect))
            {
                // create a command to executw
                SqlCommand cmd = new SqlCommand("spDeleteStudent", conn);
                // state type of command
                cmd.CommandType = CommandType.StoredProcedure;

                // add our parameters
                cmd.Parameters.AddWithValue("@studentNumber", studentNumber);
               
                // open our connnection 
                conn.Open();

                //execute our query
                cmd.ExecuteNonQuery();
            }
        }
        public DataTable getstudent()
        {
            SqlConnection conn = new SqlConnection(connect);
            SqlDataAdapter adapter = new SqlDataAdapter("spGetstudent", conn);
            adapter.SelectCommand.CommandType = CommandType.StoredProcedure;

            DataTable dt = new DataTable();
            adapter.Fill(dt); // we filled our datatable with data from the adapter
            return dt;// return filled table
        }
    }
}
