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
    public partial class Car : Form
    {
        public Car()
        {
            InitializeComponent();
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
                string query = "SELECT * from CarTbl";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                var ds = new DataSet();
                da.Fill(ds);
                dataGridViewCar.DataSource = ds.Tables[0];
            }
            finally
            {
                con.Close();
            }
        }

        private void Car_Load(object sender, EventArgs e)
        {
            toUserList();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void buttonCADD_Click(object sender, EventArgs e)
        {
            if (textBoxRegNumber.Text == "" || textBoxBrand.Text == "" || textBoxModel.Text == "" || textBoxPrice.Text == "")
            {
                MessageBox.Show("Missing information");
                return;
            }

            decimal price;
            if (!decimal.TryParse(textBoxPrice.Text, out price))
            {
                MessageBox.Show("Price must be a number");
                return;
            }

            if (Available.SelectedItem == null)
            {
                MessageBox.Show("Please select if the car is available");
                return;
            }

            try
            {
                if (con.State == ConnectionState.Closed)
                { con.Open(); }
                string query = "INSERT INTO CarTbl VALUES(@RegNum, @Brand, @Model, @Available, @Price)";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@RegNum", textBoxRegNumber.Text);
                    cmd.Parameters.AddWithValue("@Brand", textBoxBrand.Text);
                    cmd.Parameters.AddWithValue("@Model", textBoxModel.Text);
                    cmd.Parameters.AddWithValue("@Available", Available.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@Price", price);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Car Successfully Added");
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

        private void label5_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void buttonCDELETE_Click(object sender, EventArgs e)
        {
            if (textBoxRegNumber.Text == "")
            {
                MessageBox.Show("Missing Information");
                return;
            }

            try
            {
                if (con.State == ConnectionState.Closed)
                { con.Open(); }

                string query = "DELETE FROM CarTbl WHERE RegNum = @RegNum";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@RegNum", textBoxRegNumber.Text);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Car Deleted Successfully");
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

        private void buttonCEDIT_Click(object sender, EventArgs e)
        {
            if (textBoxRegNumber.Text == "" || textBoxBrand.Text == "" || textBoxModel.Text == "" || textBoxPrice.Text == "")
            {
                MessageBox.Show("Missing information");
                return;
            }

            decimal price;
            if (!decimal.TryParse(textBoxPrice.Text, out price))
            {
                MessageBox.Show("Price must be a number");
                return;
            }

            if (Available.SelectedItem == null)
            {
                MessageBox.Show("Please select if the car is available");
                return;
            }

            try
            {
                if (con.State == ConnectionState.Closed)
                { con.Open(); }
                string query = "UPDATE CarTbl SET Brand = @Brand, Model = @Model, Available = @Available, Price = @Price WHERE RegNum = @RegNum";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Brand", textBoxBrand.Text);
                    cmd.Parameters.AddWithValue("@Model", textBoxModel.Text);
                    cmd.Parameters.AddWithValue("@Available", Available.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@Price", price);
                    cmd.Parameters.AddWithValue("@RegNum", textBoxRegNumber.Text);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Car Successfully Updated");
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

        private void dataGridViewCar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            textBoxRegNumber.Text = dataGridViewCar.SelectedRows[0].Cells[0]?.Value?.ToString();
            textBoxBrand.Text = dataGridViewCar.SelectedRows[0].Cells[1]?.Value?.ToString();
            textBoxModel.Text = dataGridViewCar.SelectedRows[0].Cells[2]?.Value?.ToString();
            Available.SelectedItem = dataGridViewCar.SelectedRows[0].Cells[3]?.Value?.ToString();
            textBoxPrice.Text = dataGridViewCar.SelectedRows[0].Cells[4]?.Value?.ToString();
        }

        private void dataGridViewCar_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void buttonCBack_Click(object sender, EventArgs e)
        {
            this.Hide();
            MainForm main = new MainForm();
            main.Show();
        }

        private void Refresh_Click(object sender, EventArgs e)
        {
            toUserList();
        }

        private void Search_SelectionChangeCommitted(object sender, EventArgs e)
        {
            string flag = "";
            if (Search.SelectedItem.ToString() == "Available")
            {
                flag = "YES";
            }
            else
            {
                flag = "NO";
            }
            if (con.State == ConnectionState.Closed)
            { con.Open(); }

            string query = "SELECT * from CarTbl where Available = '" + flag + "'";
            SqlDataAdapter da = new SqlDataAdapter(query, con);
            SqlCommandBuilder builder = new SqlCommandBuilder(da);
            var ds = new DataSet();
            da.Fill(ds);
            dataGridViewCar.DataSource = ds.Tables[0];
            con.Close();
        }
    }
}