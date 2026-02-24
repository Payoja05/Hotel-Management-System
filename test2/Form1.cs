using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace test2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
         {
            
            string usid = textBox1.Text.Trim();
            string pwd = textBox2.Text.Trim();
            string connectionString = ConfigurationManager.ConnectionStrings["Connec"].ConnectionString;
            


            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT count(*) FROM CUSTOMER WHERE USERID = '"+usid+"' AND PASSWORD = '"+pwd+"'";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@usid", usid);
                    cmd.Parameters.AddWithValue("@pwd", pwd);

                    int count = (int)cmd.ExecuteScalar();

                    if (count > 0)
                    {

                        Form2 f2 = new Form2();
                        f2.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Invalid UserID or Password");
                    }
                }
            }


        }








    }
        }

