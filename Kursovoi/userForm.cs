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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Microsoft.VisualBasic.ApplicationServices;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Kursovoi
{


    public partial class userForm : Form
    {


        private loginForm loginFormInstance;

        public class VisibilityController
        {
            private Control control; // Элемент управления, который нужно скрывать/показывать

            public VisibilityController(Control control)
            {
                this.control = control;
            }

            public void MakeVisible()
            {
                control.Visible = true;
            }

            public void MakeInvisible()
            {
                control.Visible = false;
            }
        }

        enum RowState
        {
            Existed,
            New,
            Modified,
            ModifiedNew,
            Deleted
        }

        public userForm(loginForm loginFormInstance)
        {
            InitializeComponent();
            this.loginFormInstance = loginFormInstance;
            StartPosition = FormStartPosition.CenterScreen;
        }




        DataBase database = new DataBase();

        int selectedRow;

        private void CreatColumns()
        {
            dataGridView1.Columns.Add("id_book", "id");
            dataGridView1.Columns.Add("name_book", "Name");
            dataGridView1.Columns.Add("type_book", "Genre");
            dataGridView1.Columns.Add("name_publish", "Publish");
            dataGridView1.Columns.Add("isNew", String.Empty);
        }

        private void ReadSinleRow(DataGridView dgw, IDataRecord record)
        {
            dgw.Rows.Add(record.GetInt32(0), record.GetString(1), record.GetString(2), record.GetString(3), RowState.ModifiedNew);


        }

        private void RefreshDataGrid(DataGridView dgw)
        {
            dgw.Rows.Clear();

            string queryString = $"select * from Books";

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



            string searchString = $"select * from Books where concat (id_book, name_book, type_book, name_publish) like '%" + searchTextbox.Text + "%'";

            SqlCommand com = new SqlCommand(searchString, database.GetConnection());

            database.openConnection();

            SqlDataReader read = com.ExecuteReader();

            while (read.Read())
            {
                ReadSinleRow(dgw, read);
            }
            read.Close();
        }

        private void Sort(DataGridView dgw)
        {


            if (comboBox1.Text == "Select Genre")
            {
                RefreshDataGrid(dgw);
            }
            else
            {
                dgw.Rows.Clear();



                string searchString = $"select * from Books where concat (id_book, name_book, type_book, name_publish) like '%" + comboBox1.Text + "%'";

                SqlCommand com = new SqlCommand(searchString, database.GetConnection());

                database.openConnection();

                SqlDataReader read = com.ExecuteReader();

                while (read.Read())
                {
                    ReadSinleRow(dgw, read);
                }
                read.Close();
            }

        }


        private void ClearFields()
        {
            nameLabel.Text = "";
            genreLabel.Text = "";
            publishLabel.Text = "";

        }

        public void CheckAbon()
        {

            var username = loginFormInstance.Username;



            SqlDataAdapter adapter = new SqlDataAdapter();
            DataTable table = new DataTable();

            string querystring = $"select * from register where concat (id_user, login_user, password_user, have_Abon) like '%" + username + "%'";

            SqlCommand command = new SqlCommand(querystring, database.GetConnection());

            adapter.SelectCommand = command;
            adapter.Fill(table);

            bool userHasAbon = Convert.ToBoolean(table.Rows[0]["have_Abon"]);

            if (userHasAbon)
            {
                return;
            }
            else
            {

                MessageBox.Show("Sizde adbonement zhok!", "Abonement!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                addAbon add = new addAbon(loginFormInstance);
                add.Show();
                this.Hide();
            }


        }

        public void addOrder()
        {
            if (nameLabel.Text != "")
            {
                string queryString = $"select * from AbonementUsers where username = '{loginFormInstance.Username}'";

                SqlCommand command = new SqlCommand(queryString, database.GetConnection());

                database.openConnection();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    string bookname = nameLabel.Text;
                    string name = reader["name_ab"].ToString();
                    string num = reader["num_ab"].ToString();
                    string add = reader["address_ab"].ToString();
                    string del = reader["del_ab"].ToString();
                    string ind = reader["ind_ab"].ToString();
                    reader.Close();

                    string addQuery = $"insert into Orders (book_name, name_ab, num_ab, address_ab, del_ab, ind_ab) values ('{bookname}','{name}','{num}','{add}','{del}','{ind}')";

                    SqlCommand cmd = new SqlCommand(addQuery, database.GetConnection());
                    cmd.ExecuteNonQuery();


                    MessageBox.Show("Бізді таңдағанызды рақмет! Сіздің сұрауыныз өңделеді!");
                }
                else
                {
                    reader.Close();
                    CheckAbon();
                }



            }
            else
            {
                MessageBox.Show("Кітап таңданыз!");
            }
        }








        ////////////////////////////////////////////////////////


        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void addButton_Click(object sender, EventArgs e)
        {

            addOrder();

        }

        private void userForm_Load(object sender, EventArgs e)
        {


            CreatColumns();
            RefreshDataGrid(dataGridView1);
            VisibilityController buttonController = new VisibilityController(addButton);
            buttonController.MakeInvisible();

            comboBox1.KeyPress += (sender, e) => e.Handled = true;
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            selectedRow = e.RowIndex;

            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[selectedRow];


                nameLabel.Text = row.Cells[1].Value.ToString();


            }
            VisibilityController buttonController = new VisibilityController(addButton);
            buttonController.MakeVisible();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {

            RefreshDataGrid(dataGridView1);
            VisibilityController buttonController = new VisibilityController(addButton);
            buttonController.MakeInvisible();

            ClearFields();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            Sort(dataGridView1);
        }

        private void searchTextbox_TextChanged(object sender, EventArgs e)
        {
            Search(dataGridView1);
        }

        private void logoutButton_Click(object sender, EventArgs e)
        {
            loginForm loginForm = new loginForm();
            loginForm.ShowDialog();
            this.Hide();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            loginForm loginForm = new loginForm();
            loginForm.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            userBooks userBooks = new userBooks();
            userBooks.Show();
            this.Hide();
        }
    }
}
