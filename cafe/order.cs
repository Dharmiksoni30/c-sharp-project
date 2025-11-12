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
    public partial class order : Form
    {
        public order()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {


                Name = dataGridView1.SelectedRows[0].Cells[1].Value.ToString();

                price = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells[2].Value.ToString());
                flag = 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void order_Load(object sender, EventArgs e)
        {
            table.Columns.Add("num", typeof(int));
            table.Columns.Add("item", typeof(string));
            table.Columns.Add("quantity", typeof(int));
            table.Columns.Add("price", typeof(int));
            table.Columns.Add("total", typeof(int));
            dataGridView2.DataSource = table;

            label8.Text = Convert.ToString(total);

            Class1.cn.Open();
            SqlCommand cmd = new SqlCommand("select* from menu ", Class1.cn);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            Class1.cn.Close();

            string sql = "select name from customer";
            SqlDataAdapter sda = new SqlDataAdapter(sql, Class1.cn);
            DataTable sdt = new DataTable();
            sda.Fill(sdt);
            comboBox1.DataSource = sdt;
            comboBox1.DisplayMember="name";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            home h = new home();
            h.Show();
            this.Hide();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (printPreviewDialog1.ShowDialog() == DialogResult.OK)
                printDocument1.Print();


        }
        int num = 0;
        int price;
        int flag = 0;
        int total,qty;
        string item;


        int subtotal,service,gst,grandtotal;
        
        private void button3_Click(object sender, EventArgs e)
        {
            if(textBox1.Text != "")
            {
                foreach(DataGridViewColumn column in dataGridView2.SelectedColumns)
                {
                    MessageBox.Show("selected");
                }
                qty = Convert.ToInt32(textBox1.Text);
                num = num + 1;
                item = dataGridView1.SelectedRows[0].Cells[0].Value.ToString();
                price = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells[1].Value.ToString());
                total = price * qty;
               
                subtotal += total;
                service = subtotal * 10 / 100;
                gst = subtotal * 18 / 100;
                grandtotal = subtotal +service+gst;
                table.Rows.Add(num,item,qty,price,total);
                dataGridView2.DataSource = table;
                flag = 0;
               
                if (table.Rows.Count>0)
                {
                    MessageBox.Show("item added");
                     label8.Text = Convert.ToString(subtotal);
                    label9.Text= Convert.ToString(service);
                    label10.Text= Convert.ToString(gst);
                    label11.Text= Convert.ToString(grandtotal);
                    
                }

            }
            else if(flag == 0)
            {
                MessageBox.Show("please enter quanitity");
            }
            else
            {
                MessageBox.Show("please enter quanitity");
            }
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {

             
          

           // e.Graphics.DrawString("_________________________________________________", new Font("arial", 24, FontStyle.Italic), Brushes.Black, new Point(1, 140));
            e.Graphics.DrawString("-------------------------------------------------------------------------------------------------", new Font("arial", 24, FontStyle.Italic), Brushes.Black, new Point(1, 160));
            e.Graphics.DrawString("-------------------------------------------------------------------------------------------------", new Font("arial", 24, FontStyle.Italic), Brushes.Black, new Point(1, 180));
            e.Graphics.DrawString("Customer Name:                                 " + comboBox1.Text, new Font("arial", 20, FontStyle.Bold), Brushes.Black, new Point(150, 220));
            e.Graphics.DrawString("------------------------------------------------------------------------------------------------------", new Font("arial", 24, FontStyle.Italic), Brushes.Black, new Point(1, 240));
            e.Graphics.DrawString("------------------------------------------------------------------------------------------------------", new Font("arial", 24, FontStyle.Italic), Brushes.Black, new Point(1, 260));
            e.Graphics.DrawString("Total Amount:                                   "+subtotal, new Font("arial", 20, FontStyle.Italic), Brushes.Black, new Point(150, 300));
            e.Graphics.DrawString("------------------------------------------------------------------------------------------------------", new Font("arial", 24, FontStyle.Italic), Brushes.Black, new Point(1, 320));
            e.Graphics.DrawString("------------------------------------------------------------------------------------------------------", new Font("arial", 24, FontStyle.Italic), Brushes.Black, new Point(1, 340));
            e.Graphics.DrawString("GST(18%):                                       "+gst , new Font("arial", 20, FontStyle.Italic), Brushes.Black, new Point(150, 380));
            e.Graphics.DrawString("------------------------------------------------------------------------------------------------------", new Font("arial", 24, FontStyle.Italic), Brushes.Black, new Point(1, 400));
            e.Graphics.DrawString("------------------------------------------------------------------------------------------------------", new Font("arial", 24, FontStyle.Italic), Brushes.Black, new Point(1, 420));
            e.Graphics.DrawString("Service Charge(10%):                        "+service, new Font("arial", 20, FontStyle.Italic), Brushes.Black, new Point(150, 460));
            e.Graphics.DrawString("------------------------------------------------------------------------------------------------------", new Font("arial", 24, FontStyle.Italic), Brushes.Black, new Point(1, 480));
           
            
            e.Graphics.DrawString("----------------------------------", new Font("arial", 24, FontStyle.Italic), Brushes.Black, new Point(500, 500));
            e.Graphics.DrawString("Total To Pay:   "+grandtotal , new Font("arial", 20, FontStyle.Italic), Brushes.Black, new Point(550, 540));
            e.Graphics.DrawString("----------------------------------", new Font("arial", 24, FontStyle.Italic), Brushes.Black, new Point(500, 560));
            e.Graphics.DrawString("----------------------------------", new Font("arial", 24, FontStyle.Italic), Brushes.Black, new Point(500, 580));
        }

        private void printPreviewDialog1_Load(object sender, EventArgs e)
        {

        }

        DataTable table = new DataTable();

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
            
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {
            
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
