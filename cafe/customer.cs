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
    public partial class customer : Form
    {
        public customer()
        {
            InitializeComponent();
        }

        private void customer_Load(object sender, EventArgs e)
        {
            Class1.cn.Open();
            SqlCommand cmd = new SqlCommand("select * from customer", Class1.cn);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            Class1.cn.Close();
        }

        private void clearing_data()
        {
            textBox1.Text = "";
            textBox2.Text = "";
        }

        SqlDataAdapter da = new SqlDataAdapter("select * from customer", Class1.cn);
        private void Displaycustomer()
        {
            var dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            dataGridView1.Refresh();
        }

        
        private void button1_Click(object sender, EventArgs e)
        {
            string sql = "insert into customer values('" + textBox1.Text + "' ,'" + textBox2.Text + "')";
            SqlDataAdapter da = new SqlDataAdapter(sql, Class1.cn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count < 1)
            {

                MessageBox.Show("customer added ");
                clearing_data();
                Displaycustomer();
            }
            else
            {
                MessageBox.Show("customer not added");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (textBox1.Text !="" && textBox2.Text !="")
                {
                    string sql = "update  customer  set contact='" + textBox2.Text + "' where name='" + textBox1.Text + "'";
                    SqlDataAdapter da = new SqlDataAdapter(sql, Class1.cn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    if (dt.Rows.Count < 1)
                    {
                        MessageBox.Show("updated the data sucessfully");
                        Displaycustomer();
                        clearing_data();
                    }
                    else
                    {
                        MessageBox.Show("not updated the data");
                    }

                }
                else
                {
                    MessageBox.Show("please fill all details");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }


        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                if (textBox1.Text != "" && textBox2.Text != "")
                {
                    string sql = "delete from customer where name='" + textBox1.Text + "'";
                    SqlDataAdapter da = new SqlDataAdapter(sql, Class1.cn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    if (dt.Rows.Count < 1)
                    {
                        MessageBox.Show("customer deleted", "MessageBoxButtons.YesNo");
                        Displaycustomer();
                        clearing_data();
                    }
                    else
                    {
                        MessageBox.Show("not deleted");
                    }
                }

                else
                {
                    MessageBox.Show("please fill customer name...");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            clearing_data();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                textBox1.Text = dataGridView1.SelectedRows[0].Cells[0].Value.ToString();
                textBox2.Text = dataGridView1.SelectedRows[0].Cells[1].Value.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            home h = new home();
            h.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
 }

