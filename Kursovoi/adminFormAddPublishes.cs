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
    public partial class adminPublishesWindow : Form
    {
        enum RowState
        {
            Existed,
            New,
            Modified,
            ModifiedNew,
            Deleted
        }
        public adminPublishesWindow()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
        }

        DataBase database = new DataBase();

        int selectedRow;
        private void CreatColumns()
        {
            dataGridView1.Columns.Add("id_pub", "id");
            dataGridView1.Columns.Add("name_pub", "Name");
            dataGridView1.Columns.Add("country_pub", "Country");
            dataGridView1.Columns.Add("lang_pub", "Language");
            dataGridView1.Columns.Add("isNew", String.Empty);
        }

        private void ReadSinleRow(DataGridView dgw, IDataRecord record)
        {
            dgw.Rows.Add(record.GetInt32(0), record.GetString(1), record.GetString(2), record.GetString(3), RowState.ModifiedNew);


        }

        private void RefreshDataGrid(DataGridView dgw)
        {
            dgw.Rows.Clear();

            string queryString = $"select * from publish";

            SqlCommand command = new SqlCommand(queryString, database.GetConnection());

            database.openConnection();

            SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                ReadSinleRow(dgw, reader);
            }
            reader.Close();
        }


        private void Search(DataGridView dgw)
        {
            dgw.Rows.Clear();



            string searchString = $"select * from publish where concat (id_pub, name_pub, country_pub, lang_pub) like '%" + searchTextbox.Text + "%'";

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
                dataGridView1.Rows[index].Cells[4].Value = RowState.Deleted;
                return;
            }
            dataGridView1.Rows[index].Cells[4].Value = RowState.Deleted;
        }

        private void Update()
        {
            database.openConnection();

            for (int index = 0; index < dataGridView1.Rows.Count; index++)
            {

                var rowState = (RowState)dataGridView1.Rows[index].Cells[4].Value;

                if (rowState == RowState.Existed)
                {

                    continue;
                }

                if (rowState == RowState.Deleted)
                {
                    var id = Convert.ToInt32(dataGridView1.Rows[index].Cells[0].Value);
                    var deleteQuery = $"delete from publish where id_pub = {id}";


                    var command = new SqlCommand(deleteQuery, database.GetConnection());
                    command.ExecuteNonQuery();
                }

                if (rowState == RowState.Modified)
                {
                    var id = dataGridView1.Rows[index].Cells[0].Value.ToString();

                    var username = dataGridView1.Rows[index].Cells[1].Value.ToString();

                    var country = dataGridView1.Rows[index].Cells[2].Value.ToString();

                    var lang = dataGridView1.Rows[index].Cells[3].Value.ToString();


                    var changeQuery = $"update publish set name_pub = '{username}', country_pub = '{country}', lang_pub = '{lang}' where id_pub = '{id}'";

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
            var user = nameTextbox.Text;
            var pass = countryTextbox.Text;
            var abon = languageTextbox.Text;

            if (dataGridView1.Rows[selectedRowIndex].Cells[0].Value.ToString() != string.Empty)
            {

                dataGridView1.Rows[selectedRowIndex].SetValues(id, user, pass, abon);
                dataGridView1.Rows[selectedRowIndex].Cells[4].Value = RowState.Modified;

            }
            else
            {
                MessageBox.Show("Енгізілген мәтін дұрыс емес!");
            }
        }

        private void ClearFields()
        {
            idTextBox.Text = "";
            nameTextbox.Text = "";
            countryTextbox.Text = "";
            languageTextbox.Text = "";
        }













        /////////////////////////////////////////////////

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void adminPublishesWindow_Load(object sender, EventArgs e)
        {
            CreatColumns();
            RefreshDataGrid(dataGridView1);
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            selectedRow = e.RowIndex;

            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[selectedRow];

                idTextBox.Text = row.Cells[0].Value.ToString();
                nameTextbox.Text = row.Cells[1].Value.ToString();
                countryTextbox.Text = row.Cells[2].Value.ToString();
                languageTextbox.Text = row.Cells[3].Value.ToString();

            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshDataGrid(dataGridView1);
            ClearFields();
        }

        private void addButton_Click(object sender, EventArgs e)
        {
            addPublish addPublish = new addPublish();
            addPublish.Show();

        }

        private void usersListButton_Click(object sender, EventArgs e)
        {
            AdminWindow adminWindow = new AdminWindow();
            adminWindow.Show();
            this.Hide();
        }

        private void booksListButton_Click(object sender, EventArgs e)
        {
            adminBooksWindow adminBooksWindow = new adminBooksWindow();
            adminBooksWindow.Show();
            this.Hide();
        }

        private void searchTextbox_TextChanged(object sender, EventArgs e)
        {
            Search(dataGridView1);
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
            ClearFields();
        }

        private void ClearBtn_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void logoutButton_Click(object sender, EventArgs e)
        {
            loginForm loginForm = new loginForm();
            loginForm.Show();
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
    }
}
