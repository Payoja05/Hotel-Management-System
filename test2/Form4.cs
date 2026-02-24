using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;

namespace test2
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
            button1.Enabled = false;
            button3.Enabled = false;
        }

        private void button2_Click(object sender, EventArgs e)
        {

            int roomno = Convert.ToInt32(textBox1.Text.Trim());
            int roompr = Convert.ToInt32(textBox2.Text.Trim());
            int availaibility = Convert.ToInt32(textBox4.Text.Trim());
            string connectionString = ConfigurationManager.ConnectionStrings["Connec"].ConnectionString;



            using (SqlConnection conn = new SqlConnection(connectionString))
            {

                conn.Open();
                string query = "insert into rooms values (@roomno,@roompr,@availabilty)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@roomno", roomno);
                cmd.Parameters.AddWithValue("@roompr", roompr);
                cmd.Parameters.AddWithValue("@availability", availaibility);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Room Inserted Successfully");

            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            button1.Enabled = true;
            button3.Enabled = true;
            string searchval = textBox3.Text.Trim();
            string connectionString = ConfigurationManager.ConnectionStrings["Connec"].ConnectionString;



            using (SqlConnection conn = new SqlConnection(connectionString))
            {

                conn.Open();
                string query = "select * from rooms where roomno=@searchval";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@searchval", searchval);
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {

                    textBox1.Text = reader["roomno"].ToString();
                    textBox2.Text = reader["roompr"].ToString();
                    textBox4.Text = reader["isavailable"].ToString();
                }
                else
                {
                    MessageBox.Show("Room not found");
                }


            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int roomno = Convert.ToInt32(textBox1.Text.Trim());
            int roompr = Convert.ToInt32(textBox2.Text.Trim());
            int availability = Convert.ToInt32(textBox3.Text.Trim());
            string connectionString = ConfigurationManager.ConnectionStrings["Connec"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "UPDATE rooms SET roompr = @roompr, isavailable = @availability WHERE roomno = @roomno";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@roompr", roompr);
                cmd.Parameters.AddWithValue("@availabilty", availability);
                cmd.Parameters.AddWithValue("@roomno", roomno);

                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Room updated successfully.");
                }
                else
                {
                    MessageBox.Show("Update failed");
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int roomno = Convert.ToInt32(textBox1.Text.Trim());
            int roompr = Convert.ToInt32(textBox2.Text.Trim());
            int availability = Convert.ToInt32(textBox4.Text.Trim());
            string connectionString = ConfigurationManager.ConnectionStrings["Connec"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE FROM rooms WHERE roomno = @roomno";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@roomno", roomno);

                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Room deleted successfully.");
                }

                else
                {
                    MessageBox.Show("Delete failed");
                }
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {

            OpenFileDialog open = new OpenFileDialog();
            open.Filter = "Image Files|*.jpg; *.jpeg; *.png; *.gif; *.bmp";
            open.Multiselect = true;

            if (open.ShowDialog() == DialogResult.OK)
            {
                
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {

        }




    }
}

