using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Metrics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Kursovoi
{
    public partial class OrdersForm : Form
    {
        private loginForm loginFormInstance;
        enum RowState
        {
            Existed,
            New,
            Modified,
            ModifiedNew,
            Deleted
        }

        public OrdersForm()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
            this.loginFormInstance = loginFormInstance;
        }

        DataBase database = new DataBase();

        int selectedRow;

        private void CreatColumns()
        {
            dataGridView1.Columns.Add("id_order", "id");
            dataGridView1.Columns.Add("book_name", "Book");
            dataGridView1.Columns.Add("name_ab", "Name");
            dataGridView1.Columns.Add("num_ab", "Phone number");
            dataGridView1.Columns.Add("address_ab", "Address");
            dataGridView1.Columns.Add("del_ab", "Delievery");
            dataGridView1.Columns.Add("ind_ab", "IndexDelieviery");
            dataGridView1.Columns.Add("isNew", String.Empty);
        }
        private void ReadSinleRow(DataGridView dgw, IDataRecord record)
        {
            dgw.Rows.Add(record.GetInt32(0), record.GetString(1), record.GetString(2), record.GetString(3), record.GetString(4), record.GetString(5), record.GetString(6), RowState.ModifiedNew);

        }
        private void RefreshDataGrid(DataGridView dgw)
        {
            dgw.Rows.Clear();

            string queryString = $"select * from Orders";

            SqlCommand command = new SqlCommand(queryString, database.GetConnection());

            database.openConnection();

            SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                ReadSinleRow(dgw, reader);
            }
            reader.Close();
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
        private void Confirmation()
        {
            database.openConnection();
            if (label2.Text == "" || label3.Text == "" || label4.Text == "" || label5.Text == "" || label6.Text == "" || label7.Text == "")
            {
                MessageBox.Show("Kate! Zakaz tandaniz!!");
            }
            else
            {
                string book = label2.Text;
                string name = label3.Text;
                string number = label4.Text;
                string address = label5.Text;
                string del = label6.Text;
                string ind = label7.Text;

                var addQuery = $"insert into WatchedOrders (book_name, name_ab, num_ab, address_ab, del_ab, ind_ab) values ('{book}', '{name}', '{number}','{address}','{del}','{ind}')";

                var command = new SqlCommand(addQuery, database.GetConnection());
                command.ExecuteNonQuery();

                MessageBox.Show("Тапсырыс жеткізушіге жберілді!", "Success!", MessageBoxButtons.OK, MessageBoxIcon.Information);



            }
            database.closeConnection();
        }

        private void Update()
        {
            try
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
                        var deleteQuery = $"delete from Orders where id_order = {id}";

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
            catch (Exception ex)
            {
                // Обработка ошибки: вывод в консоль, логгирование или отображение сообщения пользователю
                Console.WriteLine($"An error occurred: {ex.Message}");
                MessageBox.Show("An error occurred. Please check the logs for more details.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }










        private void OrdersForm_Load(object sender, EventArgs e)
        {
            CreatColumns();
            RefreshDataGrid(dataGridView1);
            label2.Visible = false;
            label3.Visible = false;
            label4.Visible = false;
            label5.Visible = false;
            label6.Visible = false;
            label7.Visible = false;

            dataGridView1.AllowUserToAddRows = false;
        }

        private void confirmButton_Click(object sender, EventArgs e)
        {

            deleteRow();
            Confirmation();
            Update();

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            selectedRow = e.RowIndex;

            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[selectedRow];

                label2.Text = row.Cells[1].Value.ToString();
                label3.Text = row.Cells[2].Value.ToString();
                label4.Text = row.Cells[3].Value.ToString();
                label5.Text = row.Cells[4].Value.ToString();
                label6.Text = row.Cells[5].Value.ToString();
                label7.Text = row.Cells[6].Value.ToString();

            }
        }

        private void refuseButton_Click(object sender, EventArgs e)
        {
            deleteRow();
            Update();
        }

        private void saveButton_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            cashierWindow cashier = new cashierWindow();
            cashier.Show();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
