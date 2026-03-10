using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp12
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            //get value from the textbox and remove extra space 
            string Username = txtUsername.Text.Trim();
            string Password = txtPassword.Text.Trim();

            if (Username == "" || Password == "")
            {
                MessageBox.Show("Please enter username and password.");
                return;
            }

            DBConnect db = new DBConnect();
            try
            {
                db.Open();

                string query = "select count(*) FROM users WHERE Username=@Username and Password=@Password";


                MySql.Data.MySqlClient.MySqlCommand cmd =
                new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);

                cmd.Parameters.AddWithValue("@Username", Username);
                cmd.Parameters.AddWithValue("@Password", Password);

                int count = Convert.ToInt32(cmd.ExecuteScalar());
                if (count == 1)
                {

                    MessageBox.Show("Login Successful!");

                    Dashboard dashboard = new Dashboard();
                    dashboard.Show();
                    this.Hide();
                }
                else
                {

                    MessageBox.Show("invalid username or password");
                }
            }
            catch
            {

                MessageBox.Show("Somethinh went wrong!");
            }
            finally
            {
                db.Close();
            }
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }
    }
}
