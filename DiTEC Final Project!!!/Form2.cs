using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace DiTEC_Final_Project___
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }
        String User = "admin";
        String Pass = "123";

        private void btnLogin_Click(object sender, EventArgs e)
        {

            if (txtBoxUser.Text == User && txtBoxPass.Text == Pass)
            {
                DialogResult m1;
                m1 = MessageBox.Show("Login Successfull!!", "Login", MessageBoxButtons.OK, MessageBoxIcon.Information);
                if (m1.ToString() == "OK")
                {
                    this.Hide();
                    Form3 f3 = new Form3();
                    f3.Show();
                }
            }
            else if (txtBoxPass.Text == Pass)
            {
                DialogResult m2;
                m2 = MessageBox.Show("Invalid Username", "Invalid", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);
                if (m2.ToString() == "Retry")
                {
                    txtBoxUser.Clear();
                    txtBoxUser.Focus();
                }
            }
            else if (txtBoxUser.Text == User)
            {
                DialogResult m3;
                m3 = MessageBox.Show("Invalid Password", "Invalid", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);
                if (m3.ToString() == "Retry")
                {
                    txtBoxPass.Clear();
                    txtBoxPass.Focus();
                }
            }
            else
            {
                DialogResult m4;
                m4 = MessageBox.Show("Invalid Username & Password", "Invalids", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);
                if (m4.ToString() == "Retry")
                {
                    txtBoxUser.Clear();
                    txtBoxPass.Clear();
                    txtBoxUser.Focus();
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtBoxUser.Clear();
            txtBoxPass.Clear();
            txtBoxUser.Focus();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            DialogResult m5;
            m5 = MessageBox.Show("Are you sure do you want to Exit??", "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (m5.ToString() == "Yes")
            {
                this.Hide();
                Form1 F1 = new Form1();
                F1.Show();
            }
        }

        private void txtBoxPass_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

