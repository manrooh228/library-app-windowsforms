using System.Data;
using System.Data.SqlClient;

namespace Kursovoi
{
    public partial class loginForm : Form
    {
        DataBase dataBase = new DataBase();

        public string Username { get; set; }
        public string Password { get; set; }

        public int Id { get; set; }


        private loginForm loginFormInstance;

        public loginForm()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;




            // Инициализируйте loginFormInstance в конструкторе
            loginFormInstance = this; // Присваиваем текущий экземпляр формы
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void loginButton_Click(object sender, EventArgs e)
        {


            var username = usernameTextBox.Text;
            var password = passwordTextBox.Text;
            Username = usernameTextBox.Text;
            Password = passwordTextBox.Text;
            // Проверка логина и пароля

            SqlDataAdapter adapter = new SqlDataAdapter();
            DataTable table = new DataTable();

            string querystring = $"select id_user, login_user, password_user, is_admin, is_cashier, is_deliv from register where login_user = '{username}'";

            SqlCommand command = new SqlCommand(querystring, dataBase.GetConnection());

            adapter.SelectCommand = command;
            adapter.Fill(table);


            if (table.Rows.Count > 0)
            {

                bool isAdmin = Convert.ToBoolean(table.Rows[0]["is_admin"]);
                bool isCashier = Convert.ToBoolean(table.Rows[0]["is_cashier"]);
                bool isDeliv = Convert.ToBoolean(table.Rows[0]["is_deliv"]);

                if (password != Convert.ToString(table.Rows[0]["password_user"]))
                {
                    MessageBox.Show("Құпия сөз дұрыс емес!");
                }
                else if (isAdmin)
                {
                    AdminWindow adminWindow = new AdminWindow();
                    adminWindow.Show();
                    this.Hide();
                }
                else if (isCashier)
                {
                    cashierWindow cashierWindow = new cashierWindow();
                    cashierWindow.Show();
                    this.Hide();
                }
                else if (isDeliv)
                {
                    delieveryWindow delieveryWindow = new delieveryWindow();
                    delieveryWindow.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Кош келдіңіз!", "Success!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    userForm userWindow = new userForm(loginFormInstance);
                    userWindow.Show();
                    this.Hide();
                }
                Id = Convert.ToInt32(table.Rows[0]["id_user"]);


            }
            else
            {
                MessageBox.Show("Мұндай аккаунт жоқ!", "ERROR111", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void labelToRegister_Click(object sender, EventArgs e)
        {
            RegistrationWindow registrationWindow = new RegistrationWindow();
            registrationWindow.Show();
            this.Hide();
        }

        private void loginForm_Load(object sender, EventArgs e)
        {

            usernameTextBox.MaxLength = 50;
            passwordTextBox.MaxLength = 50;
        }

        private void checkboxShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            passwordTextBox.PasswordChar = checkboxShowPassword.Checked ? '\0' : '*';
        }
    }
}