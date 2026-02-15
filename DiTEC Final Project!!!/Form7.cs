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
    public partial class Form7 : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=LAPTOP-N4G9NKTU\SQLEXPRESS;Initial Catalog=""Final Project"";Integrated Security=True");

        public Form7()
        {
            InitializeComponent();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            Form4 f4 = new Form4();
            f4.Show();
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            String commandstring = @"INSERT INTO [dbo].[Payments]
           ([RN]
           ,[FN]
           ,[PN]
           ,[CO]
           ,[TF]
           ,[PA])
     VALUES
        (@RN,@FN,@PN,@CO,@TF,@PA)";

            SqlCommand cmd = new SqlCommand(commandstring);

            cmd.Parameters.AddWithValue("@RN", txtBoxRE.Text);
            cmd.Parameters.AddWithValue("@FN", txtBoxFN.Text);
            cmd.Parameters.AddWithValue("@PN", txtBoxPN.Text);
            cmd.Parameters.AddWithValue("@CO", cmbBoxCO.Text);
            cmd.Parameters.AddWithValue("@TF", cmbBoxTF.Text);
            cmd.Parameters.AddWithValue("@PA", txtBoxPA.Text);

            con.Open();
      

            MessageBox.Show("Payment Submitted","Payment",MessageBoxButtons.OK,MessageBoxIcon.Information);

            txtBoxRE.Clear();
            txtBoxFN.Clear();
            txtBoxPN.Clear();
            cmbBoxCO.Text = "";
            cmbBoxTF.Text = "";
            txtBoxPA.Clear();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {

            txtBoxRE.Clear();
            txtBoxFN.Clear();
            txtBoxPN.Clear();
            cmbBoxCO.Text = "";
            cmbBoxTF.Text = "";
            txtBoxPA.Clear();
        }
    }
}
