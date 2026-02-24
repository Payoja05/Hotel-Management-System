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

namespace test2
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DateTime fromDate = dateTimePicker1.Value.Date;
            DateTime toDate = dateTimePicker2.Value.Date;
           

            string connectionString = ConfigurationManager.ConnectionStrings["Connec"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"SELECT name, surname, bookingdate, outdate, roomno, amtpaid 
                         FROM customerbooking 
                         WHERE bookingdate >= @fromDate AND outdate <= @toDate";


                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@fromDate", fromDate);
                cmd.Parameters.AddWithValue("@toDate", toDate);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.DataSource = dt;

                
                int total = 0;
                foreach (DataRow row in dt.Rows)
                {
                    if (int.TryParse(row["amtpaid"].ToString(), out int paid))
                    {
                        total += paid;
                    }
                }

                textBox1.Text = total.ToString("0");
            }
        }
    }
}


