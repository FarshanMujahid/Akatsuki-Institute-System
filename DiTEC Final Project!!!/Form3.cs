using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DiTEC_Final_Project___
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (progressBar1.Value < 100)
            {
                progressBar1.Value += 4;
                lbl2.Text = progressBar1.Value.ToString() + "%";
            }
            else
            {
                timer1.Stop();
                DialogResult m1;
                m1 = MessageBox.Show("Loading Completed.....", "Loading", MessageBoxButtons.OK, MessageBoxIcon.Information);
                if (m1.ToString() == "OK")
                {
                    this.Hide();
                    Form4 f4 = new Form4();
                    f4.Show();
                }
            }
        }
    }
}
