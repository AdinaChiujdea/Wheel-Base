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
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        SqlConnection con = Db.CreateConnection();


        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void textBoxUserID_TextChanged(object sender, EventArgs e)
        {

        }

        private void maskedTextBoxPassword_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void labelPassword_Click(object sender, EventArgs e)
        {

        }

        private void labelClear_Click(object sender, EventArgs e)
        {
            textBoxUserID.Text = "";
            textBoxPassword.Text = "";
        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            if (textBoxUserID.Text == "" || textBoxPassword.Text == "")
            {
                MessageBox.Show("Please enter your username and password");
                return;
            }

            try
            {
                string storedHash = null;
                con.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT Upass FROM UserTbl WHERE Uname = @Uname", con))
                {
                    cmd.Parameters.AddWithValue("@Uname", textBoxUserID.Text);
                    storedHash = cmd.ExecuteScalar() as string;
                }

                if (storedHash != null && PasswordHasher.Verify(textBoxPassword.Text, storedHash))
                {
                    MainForm main = new MainForm();
                    main.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Wrong UserName or Password");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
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
    }
}
