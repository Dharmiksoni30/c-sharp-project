using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Sql;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace cafe
{
    public partial class login : Form
    {
        public login()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string sql = "select * from login where username='" + textBox1.Text + "' AND password='" + textBox2.Text + "'";
            SqlDataAdapter da = new SqlDataAdapter( sql,Class1.cn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if(dt.Rows.Count ==1)
            {
                MessageBox.Show("login successfully");
                home h = new home();
                h.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("not login");
            }
        }
    }
}
