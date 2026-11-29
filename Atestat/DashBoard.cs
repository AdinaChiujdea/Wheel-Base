using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
namespace Atestat
{
    public partial class DashBoard : Form
    {
        public DashBoard()
        {
            InitializeComponent();
        }

        SqlConnection con = Db.CreateConnection();

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void DashBoard_Load(object sender, EventArgs e)
        {
            string querycar = "select Count(*) from CarTbl";
            SqlDataAdapter sda = new SqlDataAdapter(querycar, con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            labelCars.Text = dt.Rows[0][0].ToString();

            string queryuser = "select Count(*) from UserTbl";
            SqlDataAdapter sda1 = new SqlDataAdapter(queryuser, con);
            DataTable dt1 = new DataTable();
            sda1.Fill(dt1);
            labelUser.Text = dt1.Rows[0][0].ToString();

            string querycustomer = "select Count(*) from CustomerTbl";
            SqlDataAdapter sda2 = new SqlDataAdapter(querycustomer, con);
            DataTable dt2 = new DataTable();
            sda2.Fill(dt2);
            labelCustomer.Text = dt2.Rows[0][0].ToString();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            this.Hide();
            MainForm main = new MainForm();
            main.Show();
        }
    }
}
