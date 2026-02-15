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
    public partial class Form6 : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=LAPTOP-N4G9NKTU\SQLEXPRESS;Initial Catalog=""Final Project"";Integrated Security=True");

        public Form6()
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
            String commandstring = @"INSERT INTO [dbo].[Course_Registration]
           ([re]
           ,[fn]
           ,[stream]
           ,[course]
           ,[duration]
           ,[fee]
           ,[eq])
     VALUES
        (@re,@fn,@stream,@course,@duration,@fee,@eq)";

            SqlCommand cmd = new SqlCommand(commandstring, con);

            cmd.Parameters.AddWithValue("@re", comboBox2.Text);
            cmd.Parameters.AddWithValue("@fn",txtBoxFN.Text);
            cmd.Parameters.AddWithValue("@stream", cmbBoxStream.Text);
            cmd.Parameters.AddWithValue("@course", cmbBoxCourse.Text);
            cmd.Parameters.AddWithValue("@duration", cmbBoxDu.Text);
            cmd.Parameters.AddWithValue("@fee", cmbBoxCofee.Text);
            cmd.Parameters.AddWithValue("@eq", cmbBoxEQ.Text);

            con.Open();
             

            MessageBox.Show("Record Registered Successfully", "Course Register", MessageBoxButtons.OK, MessageBoxIcon.Information);


            comboBox2.Text = "";
            txtBoxFN.Clear();
            cmbBoxStream.Text = "";
            cmbBoxCourse.Text = "";
            cmbBoxDu.Text = "";
            cmbBoxCofee.Text = "";
            cmbBoxEQ.Text = "";
           
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            comboBox2.Text = "";
            txtBoxFN.Clear();
            cmbBoxStream.Text = "";
            cmbBoxCourse.Text = "";
            cmbBoxDu.Text = "";
            cmbBoxCofee.Text = "";
            cmbBoxEQ.Text = "";

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            string connection = (@"Data Source=LAPTOP-N4G9NKTU\SQLEXPRESS;Initial Catalog=""Final Project"";Integrated Security=True");
            string Delete = "DELETE FROM [dbo].[Course_Registration] WHERE re = '" + comboBox2 + "'";
            SqlConnection con = new SqlConnection(connection);
            SqlCommand cmd = new SqlCommand(Delete, con);

            if (MessageBox.Show("Are you sure do you want to Delete an exsisting record??", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }
            else
            {
                con.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Recored Deleted Successfully", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                con.Close();

                comboBox2.Text = "";
                txtBoxFN.Clear();
                cmbBoxStream.Text = "";
                cmbBoxCourse.Text = "";
                cmbBoxDu.Text = "";
                cmbBoxCofee.Text = "";
                cmbBoxEQ.Text = "";
            }
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbBoxStream_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
