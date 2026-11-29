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
    public partial class Rental : Form
    {
        public Rental()
        {
            InitializeComponent();
        }

        SqlConnection con = Db.CreateConnection();


        private void fillComboCarReg()
        {
            con.Open();
            string query = "select RegNum from CarTbl where Available='" + "YES" + "'";
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataReader rdr;
            rdr = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Columns.Add("RegNum", typeof(string));
            dt.Load(rdr);
            comboBoxCarReg.ValueMember = "RegNum";
            comboBoxCarReg.DataSource = dt;
            con.Close();
        }

        private void fetchCustName()
        {
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }

            string query = "select * from CustomerTbl where CustId = " + comboBoxCustId.SelectedValue.ToString() + "";
            SqlCommand cmd = new SqlCommand(query, con);
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            foreach (DataRow dr in dt.Rows)
            {
                textBoxRentName.Text = dr["CustName"].ToString();
            }
            con.Close();
        }
        private void fillComboCustId()
        {
            con.Open();
            string query = "select CustId from CustomerTbl";
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataReader rdr;
            rdr = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Columns.Add("CustId", typeof(int));
            dt.Load(rdr);
            comboBoxCustId.ValueMember = "CustId";
            comboBoxCustId.DataSource = dt;
            con.Close();
        }

        private void Rental_Load(object sender, EventArgs e)
        {
            fillComboCarReg();
            fillComboCustId();
            toUserList();
        }

        private void buttonREDIT_Click(object sender, EventArgs e)
        {
            if (textBoxRentId.Text == "" || textBoxRentName.Text == "" || textBoxFees.Text == "")
            {
                MessageBox.Show("Missing information");
                return;
            }

            int rentId;
            if (!int.TryParse(textBoxRentId.Text, out rentId))
            {
                MessageBox.Show("Rent Id must be a number");
                return;
            }

            decimal fee;
            if (!decimal.TryParse(textBoxFees.Text, out fee))
            {
                MessageBox.Show("Fees must be a number");
                return;
            }

            try
            {
                DateTime rentalDate = DateTime.Parse(RetalDate.Text);
                DateTime returnDate = DateTime.Parse(ReturnDate.Text);

                if (returnDate < rentalDate)
                {
                    MessageBox.Show("The return date cannot be before the rental date");
                    return;
                }

                con.Open();

                // Masina inchirierii nu se schimba la editare, se modifica doar clientul, datele si taxa
                string query = "UPDATE RentalTbl SET CustName = @CustName, RentDate = @RentDate, ReturnDate = @ReturnDate, RentFee = @RentFee WHERE RentId = @RentId";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@RentId", rentId);
                    cmd.Parameters.AddWithValue("@CustName", textBoxRentName.Text);
                    cmd.Parameters.AddWithValue("@RentDate", rentalDate);
                    cmd.Parameters.AddWithValue("@ReturnDate", returnDate);
                    cmd.Parameters.AddWithValue("@RentFee", fee);
                    cmd.ExecuteNonQuery();
                }
                con.Close();

                toUserList();
                MessageBox.Show("Rental Successfully Updated");
            }
            catch (Exception Myex)
            {
                MessageBox.Show("Error: " + Myex.Message);
            }
            finally
            {
                con.Close();
            }
        }


        private void comboBoxCustId_SelectedIndexChanged(object sender, EventArgs e)
        {
            fetchCustName();
        }

        private void comboBoxCarReg_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            textBoxRentId.Text = dataGridViewRental.SelectedRows[0].Cells[0]?.Value?.ToString();
            comboBoxCarReg.Text = dataGridViewRental.SelectedRows[0].Cells[1]?.Value?.ToString();
            textBoxRentName.Text = dataGridViewRental.SelectedRows[0].Cells[2]?.Value?.ToString();
            textBoxFees.Text = dataGridViewRental.SelectedRows[0].Cells[5]?.Value?.ToString();
        }
        private void toUserList()
        {
            try
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }
                string query = "SELECT * from RentalTbl";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                var ds = new DataSet();
                da.Fill(ds);
                dataGridViewRental.DataSource = ds.Tables[0];
            }
            finally
            {
                con.Close();
            }
        }

        private void buttonRADD_Click(object sender, EventArgs e)
        {
            if (textBoxRentId.Text == "" || textBoxRentName.Text == "" || textBoxFees.Text == "")
            {
                MessageBox.Show("Missing information");
                return;
            }

            int rentId;
            if (!int.TryParse(textBoxRentId.Text, out rentId))
            {
                MessageBox.Show("Rent Id must be a number");
                return;
            }

            decimal fee;
            if (!decimal.TryParse(textBoxFees.Text, out fee))
            {
                MessageBox.Show("Fees must be a number");
                return;
            }

            string carReg = comboBoxCarReg.Text;
            if (carReg == "")
            {
                MessageBox.Show("Please select an available car");
                return;
            }

            SqlTransaction transaction = null;
            try
            {
                DateTime rentalDate = DateTime.Parse(RetalDate.Text);
                DateTime returnDate = DateTime.Parse(ReturnDate.Text);

                if (returnDate < rentalDate)
                {
                    MessageBox.Show("The return date cannot be before the rental date");
                    return;
                }

                con.Open();
                transaction = con.BeginTransaction();

                // In CarReg se salveaza numarul masinii (nu id-ul clientului)
                string insertQuery = "INSERT INTO RentalTbl VALUES(@RentId, @CarReg, @CustName, @RentDate, @ReturnDate, @RentFee)";
                using (SqlCommand cmd = new SqlCommand(insertQuery, con, transaction))
                {
                    cmd.Parameters.AddWithValue("@RentId", rentId);
                    cmd.Parameters.AddWithValue("@CarReg", carReg);
                    cmd.Parameters.AddWithValue("@CustName", textBoxRentName.Text);
                    cmd.Parameters.AddWithValue("@RentDate", rentalDate);
                    cmd.Parameters.AddWithValue("@ReturnDate", returnDate);
                    cmd.Parameters.AddWithValue("@RentFee", fee);
                    cmd.ExecuteNonQuery();
                }

                // Masina inchiriata nu mai este disponibila
                using (SqlCommand cmd = new SqlCommand("UPDATE CarTbl SET Available = 'NO' WHERE RegNum = @RegNum", con, transaction))
                {
                    cmd.Parameters.AddWithValue("@RegNum", carReg);
                    cmd.ExecuteNonQuery();
                }

                transaction.Commit();
                con.Close();

                fillComboCarReg();
                toUserList();
                MessageBox.Show("Car Successfully Rented");
            }
            catch (Exception Myex)
            {
                if (transaction != null && con.State == ConnectionState.Open)
                {
                    try
                    {
                        transaction.Rollback();
                    }
                    catch (Exception)
                    {
                        // tranzactia a fost deja finalizata
                    }
                }
                MessageBox.Show("Error: " + Myex.Message);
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

        private void comboBoxCarReg_SelectionChangeCommitted(object sender, EventArgs e)
        {

        }

        private void comboBoxCustId_SelectionChangeCommitted(object sender, EventArgs e)
        {
            fetchCustName();
        }

        private void dataGridViewRental_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void buttonRBack_Click(object sender, EventArgs e)
        {
            this.Hide();
            MainForm main = new MainForm();
            main.Show();
        }

        private void buttonRDELETE_Click(object sender, EventArgs e)
        {
            if (textBoxRentId.Text == "")
            {
                MessageBox.Show("Missing Information");
                return;
            }

            int rentId;
            if (!int.TryParse(textBoxRentId.Text, out rentId))
            {
                MessageBox.Show("Rent Id must be a number");
                return;
            }

            SqlTransaction transaction = null;
            try
            {
                con.Open();
                transaction = con.BeginTransaction();

                // Masina inchirierii sterse se afla din baza de date, nu din formular
                string carReg = null;
                using (SqlCommand cmd = new SqlCommand("SELECT CarReg FROM RentalTbl WHERE RentId = @RentId", con, transaction))
                {
                    cmd.Parameters.AddWithValue("@RentId", rentId);
                    carReg = cmd.ExecuteScalar() as string;
                }

                if (carReg == null)
                {
                    transaction.Rollback();
                    MessageBox.Show("Rental not found");
                    return;
                }

                using (SqlCommand cmd = new SqlCommand("DELETE FROM RentalTbl WHERE RentId = @RentId", con, transaction))
                {
                    cmd.Parameters.AddWithValue("@RentId", rentId);
                    cmd.ExecuteNonQuery();
                }

                // Masina devine din nou disponibila
                using (SqlCommand cmd = new SqlCommand("UPDATE CarTbl SET Available = 'YES' WHERE RegNum = @RegNum", con, transaction))
                {
                    cmd.Parameters.AddWithValue("@RegNum", carReg);
                    cmd.ExecuteNonQuery();
                }

                transaction.Commit();
                con.Close();

                fillComboCarReg();
                toUserList();
                MessageBox.Show("Rental Deleted Successfully");
            }
            catch (Exception Myex)
            {
                if (transaction != null && con.State == ConnectionState.Open)
                {
                    try
                    {
                        transaction.Rollback();
                    }
                    catch (Exception)
                    {
                        // tranzactia a fost deja finalizata
                    }
                }
                MessageBox.Show(Myex.Message);
            }
            finally
            {
                con.Close();
            }
        }
    }
}
