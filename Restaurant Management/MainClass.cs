using System;
using System.Data;
using System.Data.SqlClient;

namespace Restaurant_Management
{
    internal class MainClass
    {
        public static readonly string con_string =
            @"Data Source=DESKTOP-UEBUGNM\SQLEXPRESS;Initial Catalog=Restaurant-Management;Integrated Security=True";

        public static SqlConnection con = new SqlConnection(con_string);

        //Method to check user validation
        public static bool IsValidUser(string username, string password)
        {
            bool isValid = false;

            try
            {
                con.Open();

                string query = "SELECT * FROM users WHERE username = @u AND upass = @p";
                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", password);

                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);

                if (dt.Rows.Count > 0)
                    isValid = true;
                USER = dt.Rows[0]["uName"].ToString();
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("SQL ERROR: " + ex.Message);
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                    con.Close();
            }

            return isValid;
        }
        public static string user;
        public static string USER
        {
            get { return user; }
            private set { user = value; }
        }

    }
}
