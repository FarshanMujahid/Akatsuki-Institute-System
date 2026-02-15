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

namespace DiTEC_Final_Project___
{
    public partial class Form5 : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=LAPTOP-N4G9NKTU\SQLEXPRESS;Initial Catalog=""Final Project"";Integrated Security=True");

        public Form5()
        {
            InitializeComponent();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            Form4 f4 = new Form4();
            f4.Show();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (radioButton1.Checked == true && radioButton2.Checked == false)
            {
                lbl14.Text = "Male";
            }
            else if (radioButton1.Checked == false && radioButton2.Checked == true)
            {
                lbl14.Text = "Female";
            }
            else
            {
                lbl14.Text = "Selected None";
            }

            String commandstring = @"INSERT INTO [dbo].[Student_Registration]
           ([reg]
           ,[first]
           ,[last]
           ,[dob]
           ,[gen]
           ,[address]
           ,[email]
           ,[mobile]
           ,[home]
           ,[parent]
           ,[nic]
           ,[contact])
    VALUES
        (@reg,@first,@last,@dob,@gen,@address,@email,@mobile,@home,@parent,@nic,@contact)";

            SqlCommand cmd = new SqlCommand(commandstring, con);

            cmd.Parameters.AddWithValue("@reg", comboBox1.Text);
            cmd.Parameters.AddWithValue("@first", txtBoxFirst.Text);
            cmd.Parameters.AddWithValue("@last", txtBoxLast.Text);
            cmd.Parameters.AddWithValue("@dob", Convert.ToDateTime(dateTimePicker2.Text));
            cmd.Parameters.AddWithValue("@gen", lbl14.Text);
            cmd.Parameters.AddWithValue("@address", txtBoxAddress.Text);
            cmd.Parameters.AddWithValue("@email", txtBoxEmail.Text);
            cmd.Parameters.AddWithValue("@mobile", txtBoxMobile.Text);
            cmd.Parameters.AddWithValue("@home", txtBoxHome.Text);
            cmd.Parameters.AddWithValue("@parent", txtBoxParent.Text);
            cmd.Parameters.AddWithValue("@nic", txtBoxNic.Text);
            cmd.Parameters.AddWithValue("@contact", txtBoxContact.Text);

            con.Open();
            

            MessageBox.Show("Record Added Successfully", "Register", MessageBoxButtons.OK, MessageBoxIcon.Information);

            comboBox1.Text = "";
            txtBoxFirst.Clear();
            txtBoxLast.Clear();
            dateTimePicker2.Text = "";
            radioButton1.Checked = false;
            radioButton2.Checked = false;
            lbl14.Text = "";
            txtBoxAddress.Clear();
            txtBoxEmail.Clear();
            txtBoxMobile.Clear();
            txtBoxHome.Clear();
            txtBoxParent.Clear();
            txtBoxNic.Clear();
            txtBoxContact.Clear();

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (lbl14.Text == "Male")
            {
                radioButton1.Checked = true;
            }
            else if (lbl14.Text == "Female")
            {
                radioButton2.Checked = true;
            }
            string connection = (@"Data Source=LAPTOP-N4G9NKTU\SQLEXPRESS;Initial Catalog=""Final Project"";Integrated Security=True");

            SqlConnection con = new SqlConnection(connection);

            string update = "UPDATE [dbo].[Student_Registration] SET first = '" + txtBoxFirst.Text + "', last = '" + txtBoxLast.Text + "', dob = '" + dateTimePicker2.Text + "', gen = '" + lbl14.Text + "', address = '" + txtBoxAddress.Text + "', email = '" + txtBoxEmail.Text + "', mobile = '" + txtBoxMobile.Text + "', home = '" + txtBoxHome.Text + "', parent = '" + txtBoxParent + "', nic = '" + txtBoxNic.Text + "', contact = '" + txtBoxContact.Text + "')";

            SqlCommand cmd = new SqlCommand(update, con);

            if (MessageBox.Show("Are you sure do you want to Update an exsisting record??", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }
            else
            {
                con.Open();
                
                MessageBox.Show("Record Updated Successfully", "Update", MessageBoxButtons.OK, MessageBoxIcon.Information);

                con.Close();

                comboBox1.Text = "";
                txtBoxFirst.Clear();
                txtBoxLast.Clear();
                dateTimePicker2.Text = "";
                radioButton1.Checked = false;
                radioButton2.Checked = false;
                lbl14.Text = "";
                txtBoxAddress.Clear();
                txtBoxEmail.Clear();
                txtBoxMobile.Clear();
                txtBoxHome.Clear();
                txtBoxParent.Clear();
                txtBoxNic.Clear();
                txtBoxContact.Clear();
            }
        }


        private void btnClear_Click(object sender, EventArgs e)
        {
            comboBox1.Text = "";
            txtBoxFirst.Clear();
            txtBoxLast.Clear();
            dateTimePicker2.Text = "";
            radioButton1.Checked = false;
            radioButton2.Checked = false;
            lbl14.Text = "";
            txtBoxAddress.Clear();
            txtBoxEmail.Clear();
            txtBoxMobile.Clear();
            txtBoxHome.Clear();
            txtBoxParent.Clear();
            txtBoxNic.Clear();
            txtBoxContact.Clear();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            string connection = (@"Data Source=LAPTOP-N4G9NKTU\SQLEXPRESS;Initial Catalog=""Final Project"";Integrated Security=True");
            string Delete = "DELETE FROM [dbo].[Student_Registration] WHERE reg = '" + comboBox1.Text + "'";
            SqlConnection con = new SqlConnection(connection);
            SqlCommand cmd = new SqlCommand(Delete, con);

            if(MessageBox.Show("Are you sure do you want to Delete an exsisting record??","Confirm",MessageBoxButtons.YesNo,MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }
            else
            {
                con.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Recored Deleted Successfully","Delete",MessageBoxButtons.OK,MessageBoxIcon.Information);
                con.Close();


                comboBox1.Text = "";
                txtBoxFirst.Clear();
                txtBoxLast.Clear();
                dateTimePicker2.Text = "";
                radioButton1.Checked = false;
                radioButton2.Checked = false;
                lbl14.Text = "";
                txtBoxAddress.Clear();
                txtBoxEmail.Clear();
                txtBoxMobile.Clear();
                txtBoxHome.Clear();
                txtBoxParent.Clear();
                txtBoxNic.Clear();
                txtBoxContact.Clear();

            }
        }
    }
}
