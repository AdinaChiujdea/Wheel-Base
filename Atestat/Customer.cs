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
using System.Data.SqlClient;

namespace Atestat
{
    public partial class Customer : Form
    {
        public Customer()
        {
            InitializeComponent();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        SqlConnection con = Db.CreateConnection();
        private void toUserList()
        {
            try
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }
                string query = "SELECT * from CustomerTbl";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                var ds = new DataSet();
                da.Fill(ds);
                dataGridViewCustomer.DataSource = ds.Tables[0];
            }
            finally
            {
                con.Close();
            }
        }
        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void Customer_Load(object sender, EventArgs e)
        {
            toUserList();
        }

        private void buttonCosADD_Click(object sender, EventArgs e)
        {
            if (textBoxCosId.Text == "" || textBoxCosName.Text == "" || textBoxCosAddress.Text == "" || textBoxCosPhone.Text == "")
            {
                MessageBox.Show("Missing information");
                return;
            }

            int custId;
            if (!int.TryParse(textBoxCosId.Text, out custId))
            {
                MessageBox.Show("Customer Id must be a number");
                return;
            }

            try
            {
                con.Open();
                string query = "INSERT INTO CustomerTbl VALUES(@CustId, @CustName, @CustAdd, @Phone)";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@CustId", custId);
                    cmd.Parameters.AddWithValue("@CustName", textBoxCosName.Text);
                    cmd.Parameters.AddWithValue("@CustAdd", textBoxCosAddress.Text);
                    cmd.Parameters.AddWithValue("@Phone", textBoxCosPhone.Text);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Customer Successfully Added");
                toUserList();
            }
            catch (Exception Myex)
            {
                MessageBox.Show(Myex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void dataGridViewCustomer_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            this.Hide();
            MainForm main = new MainForm();
            main.Show();
        }

        private void buttonCosEDIT_Click(object sender, EventArgs e)
        {
            if (textBoxCosId.Text == "" || textBoxCosName.Text == "" || textBoxCosAddress.Text == "" || textBoxCosPhone.Text == "")
            {
                MessageBox.Show("Missing information");
                return;
            }

            int custId;
            if (!int.TryParse(textBoxCosId.Text, out custId))
            {
                MessageBox.Show("Customer Id must be a number");
                return;
            }

            try
            {
                con.Open();
                string query = "UPDATE CustomerTbl SET CustAdd = @CustAdd, CustName = @CustName, Phone = @Phone WHERE CustId = @CustId";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@CustAdd", textBoxCosAddress.Text);
                    cmd.Parameters.AddWithValue("@CustName", textBoxCosName.Text);
                    cmd.Parameters.AddWithValue("@Phone", textBoxCosPhone.Text);
                    cmd.Parameters.AddWithValue("@CustId", custId);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Customer Successfully Updated");
                toUserList();
            }
            catch (Exception Myex)
            {
                MessageBox.Show(Myex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void buttonCosDELETE_Click(object sender, EventArgs e)
        {
            if (textBoxCosId.Text == "")
            {
                MessageBox.Show("Missing Information");
                return;
            }

            int custId;
            if (!int.TryParse(textBoxCosId.Text, out custId))
            {
                MessageBox.Show("Customer Id must be a number");
                return;
            }

            try
            {
                con.Open();
                string query = "DELETE FROM CustomerTbl WHERE CustId = @CustId";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@CustId", custId);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Customer Deleted Successfully");
                toUserList();
            }
            catch (Exception Myex)
            {
                MessageBox.Show(Myex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void dataGridViewCustomer_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            textBoxCosId.Text = dataGridViewCustomer.SelectedRows[0].Cells[0]?.Value?.ToString();
            textBoxCosName.Text = dataGridViewCustomer.SelectedRows[0].Cells[1]?.Value?.ToString();
            textBoxCosAddress.Text = dataGridViewCustomer.SelectedRows[0].Cells[2]?.Value?.ToString();
            textBoxCosPhone.Text = dataGridViewCustomer.SelectedRows[0].Cells[3]?.Value?.ToString();
        }
    }
}
