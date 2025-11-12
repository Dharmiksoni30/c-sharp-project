using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace cafe
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (progressBar1.Value < 100)
            {
                progressBar1.Value += 2;
                label1.Text = "Loading:" + progressBar1.Value + "%";

            }
            else
            {
                timer1.Enabled = false;
                MessageBox.Show("loading completed");
                login l = new login();
                l.Show();
                this.Hide();
            }
        }
    }
}
