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
    public partial class Users : Form
    {
        public Users()
        {
            InitializeComponent();
        }
        
        SqlConnection con = Db.CreateConnection();

        private void label5_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
 
        private void toUserList()
        {
            try
            {
                if (con.State == ConnectionState.Closed)
                {
                    con.Open();
                }
                string query = "SELECT * from UserTbl";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                var ds = new DataSet();
                da.Fill(ds);
                dataGridView.DataSource = ds.Tables[0];
            }
            finally
            {
                con.Close();
            }
        }
        private void labelUserID_Click(object sender, EventArgs e)
        {

        }

        private void buttonADD_Click(object sender, EventArgs e)
        {
            if (textBoxUId.Text == "" || textBoxUName.Text == "" || textBoxUpass.Text == "")
            {
                MessageBox.Show("Missing information");
            }
            else
            {
                try
                {
                    if (con.State == ConnectionState.Closed)
                    {
                        con.Open();
                    }

                    string query = "INSERT INTO UserTbl (Id, Uname, Upass) VALUES (@UId, @UName, @UPass)";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@UId", textBoxUId.Text);
                        cmd.Parameters.AddWithValue("@UName", textBoxUName.Text);
                        cmd.Parameters.AddWithValue("@UPass", PasswordHasher.Hash(textBoxUpass.Text));
                        cmd.ExecuteNonQuery();
                        toUserList();
                    }

                    MessageBox.Show("User Successfully Added");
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
        }

        private void Users_Load(object sender, EventArgs e)
        {
            toUserList();
        }

        private void buttonDELETE_Click(object sender, EventArgs e)
        {
            if (textBoxUId.Text == "")
            {
                MessageBox.Show("Missing Information");
                return;
            }

            int userId;
            if (!int.TryParse(textBoxUId.Text, out userId))
            {
                MessageBox.Show("User Id must be a number");
                return;
            }

            try
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("DELETE FROM UserTbl WHERE Id = @Id", con))
                {
                    cmd.Parameters.AddWithValue("@Id", userId);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("User Deleted Successfully");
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

        private void UserDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void buttonEDIT_Click(object sender, EventArgs e)
        {
            if (textBoxUId.Text == "" || textBoxUName.Text == "" || textBoxUpass.Text == "")
            {
                MessageBox.Show("Missing information (type the new password to save the changes)");
                return;
            }

            int userId;
            if (!int.TryParse(textBoxUId.Text, out userId))
            {
                MessageBox.Show("User Id must be a number");
                return;
            }

            try
            {
                con.Open();
                string query = "UPDATE UserTbl SET Uname = @Uname, Upass = @Upass WHERE Id = @Id";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Uname", textBoxUName.Text);
                    cmd.Parameters.AddWithValue("@Upass", PasswordHasher.Hash(textBoxUpass.Text));
                    cmd.Parameters.AddWithValue("@Id", userId);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("User Successfully Updated");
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

        private void buttonBack_Click(object sender, EventArgs e)
        {
            this.Hide();
            MainForm main = new MainForm();
            main.Show();
        }

        private void dataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            textBoxUId.Text = dataGridView.SelectedRows[0].Cells[0]?.Value?.ToString();
            textBoxUName.Text = dataGridView.SelectedRows[0].Cells[1]?.Value?.ToString();
            textBoxUpass.Text = "";
        }
    }
}
