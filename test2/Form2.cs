using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace test2
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            LoadAvailableRooms();
        }
        private void LoadAvailableRooms()
        {
            DateTime fromDate = dateTimePicker1.Value.Date;
            DateTime toDate = dateTimePicker2.Value.Date;
            string connectionString = ConfigurationManager.ConnectionStrings["Connec"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT RoomNo FROM Rooms WHERE RoomNo NOT IN (SELECT RoomNo FROM customerbooking WHERE (@fromDate <= @toDate) AND (@toDate >= @fromDate))";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@fromDate", fromDate);
                cmd.Parameters.AddWithValue("@toDate", toDate);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                comboBox1.DataSource = dt;
                comboBox1.DisplayMember = "roomno"; 
                comboBox1.ValueMember = "roomno";

            }
        }


        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string name = textBox5.Text.Trim();
            string surname = textBox1.Text.Trim();
            long aadhar = Convert.ToInt64(textBox2.Text.Trim());
            long phoneno = Convert.ToInt64(textBox3.Text.Trim());
            string address = textBox4.Text.Trim();
            int roompr = Convert.ToInt32(textBox6.Text.Trim());
            int amtpaid = Convert.ToInt32(textBox7.Text.Trim());
            int amtrem = Convert.ToInt32(textBox8.Text.Trim());
            DateTime indate = dateTimePicker1.Value;
            DateTime outdate = dateTimePicker2.Value;
            string roomno = comboBox1.SelectedValue.ToString();
            string imagepath = pictureBox1.ImageLocation ?? "";
            string email = textBox9.Text.Trim();
            string connectionString = ConfigurationManager.ConnectionStrings["Connec"].ConnectionString;



            using (SqlConnection conn = new SqlConnection(connectionString))
            {


                conn.Open();
                string query = "INSERT INTO customerbooking VALUES ( @name ,  @surname ,  @aadhar , @phoneno , @address , @roomno ,  @roompr , @amtpaid , @amtrem ,@indate, @imagepath, @outdate,@email )";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@surname", surname);
                cmd.Parameters.AddWithValue("@phoneno", phoneno);
                cmd.Parameters.AddWithValue("@address", address);
                cmd.Parameters.AddWithValue("@aadhar", aadhar);
                cmd.Parameters.AddWithValue("@roomno", roomno);
                cmd.Parameters.AddWithValue("@roompr", roompr);
                cmd.Parameters.AddWithValue("@amtpaid", amtpaid);
                cmd.Parameters.AddWithValue("@amtrem", amtrem);
                cmd.Parameters.AddWithValue("@indate", indate);
                cmd.Parameters.AddWithValue("@outdate", outdate);
                cmd.Parameters.AddWithValue("@imagepath", imagepath);
                cmd.Parameters.AddWithValue("@email", email);




                int i = cmd.ExecuteNonQuery();

                if (i == 1)
                {
                    string smtpAddress = "smtp.gmail.com";
                    int portNumber = 587;
                    bool enableSSL = true;
                    string emailFromAddress = "payojamitra04@gmail.com"; //Sender Email Address  
                    string password = "kyqq ebhk igen wjhx"; //Sender Password  
                    string emailToAddress = textBox9.Text.Trim(); //Receiver Email Address  
                    string subject = "Hello";
                    string htmlContent = "<html><body><h1>Welcome to our Newsletter!</h1><p>This is a sample HTML email body.</p></body></html>";
                    

                    using (MailMessage mail = new MailMessage())
                    {
                        mail.From = new MailAddress(emailFromAddress);
                        mail.To.Add(emailToAddress);
                        mail.Subject = subject;
                        mail.Body = htmlContent;
                        
                        
                        mail.IsBodyHtml = true;
                        //mail.Attachments.Add(new Attachment("D:\\TestFile.txt"));//--Uncomment this to send any attachment  
                        using (SmtpClient smtp = new SmtpClient(smtpAddress, portNumber))
                        {
                            smtp.Credentials = new NetworkCredential(emailFromAddress, password);
                            smtp.EnableSsl = enableSSL;
                            smtp.Send(mail);


                        }
                    }
                }
                MessageBox.Show("Customer Added Successfully!");
                LoadAvailableRooms();
            }
        }



        private void textBox7_TextChanged(object sender, EventArgs e)
        {
            CalculateRemaining();
        }
        private void CalculateRemaining()
        {
            DateTime indate = dateTimePicker1.Value;
            DateTime outdate = dateTimePicker2.Value;
            if (int.TryParse(textBox6.Text, out int price) &&
                int.TryParse(textBox7.Text, out int paid))
            {
                int numberOfDays = (outdate - indate).Days;
                textBox8.Text =( (price  - paid)* numberOfDays)  .ToString();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.ImageLocation = ofd.FileName;
            }
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["Connec"].ConnectionString;
            if (comboBox1.SelectedValue == null || comboBox1.SelectedValue.ToString() == "System.Data.DataRowView")
                return;

            string selectedRoom = comboBox1.SelectedValue.ToString();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                DateTime indate = dateTimePicker1.Value;
                DateTime outdate = dateTimePicker2.Value;
                int numberOfDays = (outdate - indate).Days;
                conn.Open();
                string query = "SELECT roompr FROM Rooms WHERE RoomNo = @roomNo";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@roomNo", selectedRoom);
                object price = cmd.ExecuteScalar();

                if (price != null && int.TryParse(price.ToString(), out int roomPrice))
                {
                    int total = roomPrice * numberOfDays;
                    textBox6.Text = total.ToString();
                }
                else
                {
                    textBox6.Text = "0";
                }

            }
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            LoadAvailableRooms();
        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {
            LoadAvailableRooms();
        }
    }
}



