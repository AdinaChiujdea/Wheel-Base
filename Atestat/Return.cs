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
    public partial class Return : Form
    {
        public Return()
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
                string query = "SELECT * from RentalTbl";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                var ds = new DataSet();
                da.Fill(ds);
                dataGridViewOnRent.DataSource = ds.Tables[0];
            }
            finally
            {
                con.Close();
            }
        }

        private void toUserListReturn()
        {
            try
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }
                string query = "SELECT * from ReturnTbl";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                var ds = new DataSet();
                da.Fill(ds);
                dataGridViewReturned.DataSource = ds.Tables[0];
            }
            finally
            {
                con.Close();
            }
        }

        private void Return_Load(object sender, EventArgs e)
        {
            toUserList();
            toUserListReturn();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void dataGridViewOnRent_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void dataGridViewOnRent_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            textBoxCarID.Text = dataGridViewOnRent.SelectedRows[0].Cells[1]?.Value?.ToString();
            textBoxReturnName.Text = dataGridViewOnRent.SelectedRows[0].Cells[2]?.Value?.ToString();
            ReturnDate1.Text = dataGridViewOnRent.SelectedRows[0].Cells[4]?.Value?.ToString();
            DateTime d1 = ReturnDate1.Value.Date;
            DateTime d2 = DateTime.Now;
            TimeSpan t = d2 - d1;
            int NrOfDays = Convert.ToInt32(t.TotalDays);
            if (NrOfDays <= 0)
            {
                textBoxDelay.Text = "No Delay";
                textBoxFine.Text = "No Fine";
            }
            else
            {
                textBoxDelay.Text = "" + NrOfDays;
                textBoxFine.Text = "" + (NrOfDays * 250);
            }
        }

        private void buttonRBack_Click(object sender, EventArgs e)
        {
            this.Hide();
            MainForm main = new MainForm();
            main.Show();
        }

        private void buttonRADD_Click(object sender, EventArgs e)
        {
            if (textBoxReturnId.Text == "" || textBoxReturnName.Text == "" || textBoxFine.Text == "" || textBoxDelay.Text == "" || textBoxCarID.Text == "")
            {
                MessageBox.Show("Missing information");
                return;
            }

            int returnId;
            if (!int.TryParse(textBoxReturnId.Text, out returnId))
            {
                MessageBox.Show("Return Id must be a number");
                return;
            }

            if (dataGridViewOnRent.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a rental from the table");
                return;
            }

            // Inchirierea si masina se citesc din randul selectat, ca sa fie mereu consecvente
            int rentId = Convert.ToInt32(dataGridViewOnRent.SelectedRows[0].Cells[0].Value);
            string carReg = dataGridViewOnRent.SelectedRows[0].Cells[1].Value.ToString();

            // Daca masina e returnata la timp, casetele contin textul "No Delay" / "No Fine"
            int delay;
            if (!int.TryParse(textBoxDelay.Text, out delay))
            {
                delay = 0;
            }
            decimal fine;
            if (!decimal.TryParse(textBoxFine.Text, out fine))
            {
                fine = 0;
            }

            SqlTransaction transaction = null;
            try
            {
                DateTime returnDate = DateTime.Parse(ReturnDate1.Text);

                con.Open();
                transaction = con.BeginTransaction();

                string insertQuery = "INSERT INTO ReturnTbl (ReturnId, CarReg, CustName, ReturnDate, Delay, Fees) " +
                                     "VALUES (@ReturnId, @CarReg, @CustName, @ReturnDate, @Delay, @Fees)";
                using (SqlCommand cmd = new SqlCommand(insertQuery, con, transaction))
                {
                    cmd.Parameters.AddWithValue("@ReturnId", returnId);
                    cmd.Parameters.AddWithValue("@CarReg", carReg);
                    cmd.Parameters.AddWithValue("@CustName", textBoxReturnName.Text);
                    cmd.Parameters.AddWithValue("@ReturnDate", returnDate);
                    cmd.Parameters.AddWithValue("@Delay", delay);
                    cmd.Parameters.AddWithValue("@Fees", fine);
                    cmd.ExecuteNonQuery();
                }

                using (SqlCommand cmd = new SqlCommand("DELETE FROM RentalTbl WHERE RentId = @RentId", con, transaction))
                {
                    cmd.Parameters.AddWithValue("@RentId", rentId);
                    cmd.ExecuteNonQuery();
                }

                // Masina returnata devine din nou disponibila
                using (SqlCommand cmd = new SqlCommand("UPDATE CarTbl SET Available = 'YES' WHERE RegNum = @RegNum", con, transaction))
                {
                    cmd.Parameters.AddWithValue("@RegNum", carReg);
                    cmd.ExecuteNonQuery();
                }

                transaction.Commit();
                con.Close();

                toUserList();
                toUserListReturn();
                MessageBox.Show("Car Returned");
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

    }
}
