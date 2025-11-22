using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace skillpass
{
    public partial class Form1 : Form
    {

        Connection connection = new Connection();
        private SqlCommand command;
        private SqlDataReader reader;
        private SqlConnection conn;
        private DataSet ds;
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Username dan Password tidak boleh kosong!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            {
            SqlConnection conn = connection.GetConnection();
                conn.Open();
                string query = "select * from users where username =@username and password = @password ";
                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@username", username);
                    command.Parameters.AddWithValue("@password", password);

                    SqlDataReader reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        String nama = reader["username"].ToString();
                        string iduser = reader["id_user"].ToString();
                        Form2 form2 = new Form2(username,iduser);
                        form2.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Username atau Password salah");
                    }

                }
            }
        }
    }
}
