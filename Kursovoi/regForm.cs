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

namespace Kursovoi
{
    public partial class RegistrationWindow : Form
    {
        DataBase database = new DataBase();
        public RegistrationWindow()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
        }

        private void labelToLogin_Click(object sender, EventArgs e)
        {
            loginForm loginForm = new loginForm();
            loginForm.Show();
            this.Hide();
        }

        private void regButton_Click(object sender, EventArgs e)
        {


            var password = passwordTextBox.Text;
            var login = usernameTextBox.Text;

            if (checkuser())
            {
                return;
            }
            else
            {
                string querystring = $"insert into register(login_user, password_user) values('{login}','{password}')";

                SqlCommand command = new SqlCommand(querystring, database.GetConnection());

                database.openConnection();

                if (command.ExecuteNonQuery() == 1)
                {
                    MessageBox.Show("Аккаунт сәтті қосылды!", "SUCCESS");
                    loginForm loginForm = new loginForm();
                    loginForm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("АККАУНТ ҚОСЫЛМАДЫ!!!!!", "ERROR228");
                }
                database.closeConnection();
            }
        }

        private Boolean checkuser()
        {
            var loginUser = usernameTextBox.Text;
            var passUser = passwordTextBox.Text;

            SqlDataAdapter adapter = new SqlDataAdapter();
            DataTable table = new DataTable();

            string querystring = $"select * from register where login_user = '{loginUser}' and password_user = '{passUser}'";

            SqlCommand command = new SqlCommand(querystring, database.GetConnection());

            adapter.SelectCommand = command;
            adapter.Fill(table);

            if (table.Rows.Count > 0)
            {
                MessageBox.Show("Account already been created!");
                return true;
            }
            else
            {
                return false;
            }

        }

        private void RegistrationWindow_Load(object sender, EventArgs e)
        {

        }

        private void checkboxShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            passwordTextBox.PasswordChar = checkboxShowPassword.Checked ? '\0' : '*'; textboxConfirmPassword.PasswordChar = checkboxShowPassword.Checked ? '\0' : '*';
        }
    }
}
