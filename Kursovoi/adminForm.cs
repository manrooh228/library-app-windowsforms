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
    enum RowState
    {
        Existed,
        New,
        Modified,
        ModifiedNew,
        Deleted
    }

    public partial class AdminWindow : Form
    {



        DataBase database = new DataBase();

        int selectedRow;
        private void CreatColumns()
        {
            dataGridView1.Columns.Add("id_user", "id");
            dataGridView1.Columns.Add("login_user", "Username");
            dataGridView1.Columns.Add("password_user", "Password");
            dataGridView1.Columns.Add("have_Abon", "Abonement");
            dataGridView1.Columns.Add("is_admin", "Admin");
            dataGridView1.Columns.Add("is_cashier", "Cashier");
            dataGridView1.Columns.Add("is_deliv", "Deliviery");
            dataGridView1.Columns.Add("isNew", String.Empty);
        }
        private void ClearFields()
        {
            idTextBox.Text = "";
            usernameTextbox.Text = "";
            passwordTextbox.Text = "";
            abonementTextbox.Text = "";
            adminTextbox.Text = "";
            cashierTextbox.Text = "";
            delTextbox.Text = "";
        }
        private void ReadSinleRow(DataGridView dgw, IDataRecord record)
        {
            dgw.Rows.Add(record.GetInt32(0), record.GetString(1), record.GetString(2), record.GetBoolean(3), record.GetBoolean(4), record.GetBoolean(5), record.GetBoolean(6), RowState.ModifiedNew);


        }

        private void RefreshDataGrid(DataGridView dgw)
        {
            dgw.Rows.Clear();

            string queryString = $"select * from register";

            SqlCommand command = new SqlCommand(queryString, database.GetConnection());

            database.openConnection();

            SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                ReadSinleRow(dgw, reader);
            }
            reader.Close();
        }

        public AdminWindow()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;

        }
        private void AdminWindow_Load(object sender, EventArgs e)
        {
            CreatColumns();
            RefreshDataGrid(dataGridView1);
        }









        private void Search(DataGridView dgw)
        {
            dgw.Rows.Clear();



            string searchString = $"select * from Users where concat (id_user, login_user, password_user) like '%" + searchTextbox.Text + "%'";

            SqlCommand com = new SqlCommand(searchString, database.GetConnection());

            database.openConnection();

            SqlDataReader read = com.ExecuteReader();

            while (read.Read())
            {
                ReadSinleRow(dgw, read);
            }
            read.Close();
        }

        private void All(DataGridView dgw)
        {
            dgw.Rows.Clear();



            string searchString = $"select * from Users";

            SqlCommand com = new SqlCommand(searchString, database.GetConnection());

            database.openConnection();

            SqlDataReader read = com.ExecuteReader();

            while (read.Read())
            {
                ReadSinleRow(dgw, read);
            }
            read.Close();
        }
        private void Teachers(DataGridView dgw)
        {
            dgw.Rows.Clear();



            string searchString = $"select * from Users where concat (is_teacher) like '%true%'";

            SqlCommand com = new SqlCommand(searchString, database.GetConnection());

            database.openConnection();

            SqlDataReader read = com.ExecuteReader();

            while (read.Read())
            {
                ReadSinleRow(dgw, read);
            }
            read.Close();
        }
        private void Students(DataGridView dgw)
        {
            dgw.Rows.Clear();



            string searchString = $"select * from Users where concat (is_student) like '%true%'";

            SqlCommand com = new SqlCommand(searchString, database.GetConnection());

            database.openConnection();

            SqlDataReader read = com.ExecuteReader();

            while (read.Read())
            {
                ReadSinleRow(dgw, read);
            }
            read.Close();
        }



        private void deleteRow()
        {
            int index = dataGridView1.CurrentCell.RowIndex;
            dataGridView1.Rows[index].Visible = false;

            if (dataGridView1.Rows[index].Cells[0].Value.ToString() == string.Empty)
            {
                dataGridView1.Rows[index].Cells[7].Value = RowState.Deleted;
                return;
            }
            dataGridView1.Rows[index].Cells[7].Value = RowState.Deleted;
        }

        private void Update()
        {
            database.openConnection();

            for (int index = 0; index < dataGridView1.Rows.Count; index++)
            {

                var rowState = (RowState)dataGridView1.Rows[index].Cells[7].Value;

                if (rowState == RowState.Existed)
                {

                    continue;
                }

                if (rowState == RowState.Deleted)
                {
                    var id = Convert.ToInt32(dataGridView1.Rows[index].Cells[0].Value);
                    var deleteQuery = $"delete from register where id_user = {id}";


                    var command = new SqlCommand(deleteQuery, database.GetConnection());
                    command.ExecuteNonQuery();
                }

                if (rowState == RowState.Modified)
                {
                    var id = dataGridView1.Rows[index].Cells[0].Value.ToString();

                    var username = dataGridView1.Rows[index].Cells[1].Value.ToString();

                    var password = dataGridView1.Rows[index].Cells[2].Value.ToString();

                    var abon = dataGridView1.Rows[index].Cells[3].Value.ToString();

                    var adm = dataGridView1.Rows[index].Cells[4].Value.ToString();

                    var cas = dataGridView1.Rows[index].Cells[5].Value.ToString();

                    var del = dataGridView1.Rows[index].Cells[6].Value.ToString();

                    var changeQuery = $"update register set login_user = '{username}', password_user = '{password}', have_Abon = '{abon}', is_admin = '{adm}', is_cashier = '{cas}', is_deliv = '{del}' where id_user = '{id}'";

                    var command = new SqlCommand(changeQuery, database.GetConnection());
                    command.ExecuteNonQuery();
                }
            }
            database.closeConnection();
        }


        private void Change()
        {
            var selectedRowIndex = dataGridView1.CurrentCell.RowIndex;

            var id = idTextBox.Text;
            var user = usernameTextbox.Text;
            var pass = passwordTextbox.Text;
            var abon = abonementTextbox.Text;
            var adm = adminTextbox.Text;
            var cas = cashierTextbox.Text;
            var del = delTextbox.Text;

            if (dataGridView1.Rows[selectedRowIndex].Cells[0].Value.ToString() != string.Empty)
            {

                dataGridView1.Rows[selectedRowIndex].SetValues(id, user, pass, abon, adm, cas, del);
                dataGridView1.Rows[selectedRowIndex].Cells[7].Value = RowState.Modified;

            }
            else
            {
                MessageBox.Show("Еңгізілген мәліметтің форматы дұрыс емес!");
            }
        }






        /////////////////////////////////////////////////////////////////////////////////////
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            selectedRow = e.RowIndex;

            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[selectedRow];

                idTextBox.Text = row.Cells[0].Value.ToString();
                usernameTextbox.Text = row.Cells[1].Value.ToString();
                passwordTextbox.Text = row.Cells[2].Value.ToString();
                abonementTextbox.Text = row.Cells[3].Value.ToString();
                adminTextbox.Text = row.Cells[4].Value.ToString();
                cashierTextbox.Text = row.Cells[5].Value.ToString();
                delTextbox.Text = row.Cells[6].Value.ToString();
            }
        }


        private void newButton_Click(object sender, EventArgs e)
        {


        }

        private void searchTextbox_TextChanged(object sender, EventArgs e)
        {
            Search(dataGridView1);
        }

        private void logoutButton_Click(object sender, EventArgs e)
        {
            loginForm loginForm = new loginForm();
            loginForm.Show();
            this.Hide();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshDataGrid(dataGridView1);
        }




        private void deleteButton_Click(object sender, EventArgs e)
        {
            deleteRow();
            ClearFields();
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            Update();
        }

        private void overrideButton_Click(object sender, EventArgs e)
        {
            Change();
        }

        private void ClearBtn_Click(object sender, EventArgs e)
        {
            Change();
            ClearFields();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            adminBooksWindow BooksEdit = new adminBooksWindow();
            BooksEdit.Show();
            this.Hide();
        }

        private void publishesListButton_Click(object sender, EventArgs e)
        {
            adminPublishesWindow adminPublishesWindow = new adminPublishesWindow();
            adminPublishesWindow.Show();
            this.Hide();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            loginForm loginForm = new loginForm();
            loginForm.Show();
            this.Hide();
        }

        private void notificationButton_Click(object sender, EventArgs e)
        {
            adminNotifications adminNotifications = new adminNotifications();
            adminNotifications.Show();
            this.Hide();
        }

        private void delTextbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {
        }

        private void idTextBox_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
