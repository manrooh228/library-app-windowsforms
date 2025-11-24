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

namespace Kursovoi
{
    public partial class userBooks : Form
    {
        enum RowState
        {
            Existed,
            New,
            Modified,
            ModifiedNew,
            Deleted
        }

        private loginForm loginFormInstance;
        public userBooks()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
        }
        DataBase database = new DataBase();

        int selectedRow;

        private void CreatColumns()
        {
            dataGridView1.Columns.Add("id_order", "id");
            dataGridView1.Columns.Add("book_name", "Book");
            dataGridView1.Columns.Add("isNew", String.Empty);
        }
        private void ReadSinleRow(DataGridView dgw, IDataRecord record)
        {
            dgw.Rows.Add(record.GetInt32(0), record.GetString(1), RowState.ModifiedNew);

        }
        private void RefreshDataGrid(DataGridView dgw)
        {
            dgw.Rows.Clear();

            string queryString = $"select id_order,book_name from DeliveredOrders";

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
                dataGridView1.Rows[index].Cells[2].Value = RowState.Deleted;
                return;
            }
            dataGridView1.Rows[index].Cells[2].Value = RowState.Deleted;
        }
        private void Update()
        {
            try
            {
                database.openConnection();

                for (int index = 0; index < dataGridView1.Rows.Count; index++)
                {
                    var rowState = (RowState)dataGridView1.Rows[index].Cells[2].Value;

                    if (rowState == RowState.Existed)
                    {
                        continue;
                    }

                    if (rowState == RowState.Deleted)
                    {
                        var id = Convert.ToInt32(dataGridView1.Rows[index].Cells[0].Value);
                        var deleteQuery = $"delete from DeliveredOrders where id_order = {id}";

                        var command = new SqlCommand(deleteQuery, database.GetConnection());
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
        private void Confirmation()
        {
            database.openConnection();
            if (label2.Text == "")
            {
                MessageBox.Show("Kate! Kitap tandaniz!!");
            }
            else
            {


                int id = int.Parse(label2.Text);

                string selectQuery = $"SELECT * FROM DeliveredOrders WHERE id_order = {id};";

                var command = new SqlCommand(selectQuery, database.GetConnection());
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {

                    string column1Value = reader["book_name"].ToString();
                    string column2Value = reader["name_ab"].ToString();
                    string column3Value = reader["num_ab"].ToString();
                    string column4Value = reader["address_ab"].ToString();
                    string column5Value = reader["del_ab"].ToString();
                    string column6Value = reader["ind_ab"].ToString();

                    string insertQuery = $"INSERT INTO ReturnOrders (book_name, name_ab, num_ab, address_ab, del_ab, ind_ab) VALUES ('{column1Value}', '{column2Value}', '{column3Value}', '{column4Value}', '{column5Value}', '{column6Value}');";

                    using (SqlCommand insertCommand = new SqlCommand(insertQuery, database.GetConnection()))
                    {
                        reader.Close();
                        insertCommand.ExecuteNonQuery();
                    }
                    deleteRow();
                    Update();

                    MessageBox.Show("Cіздің сұрауңыз жеткізушіге жберілді!.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                }
                else
                {
                    MessageBox.Show("Кітап жоқ.", "Kitap zhok", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                reader.Close();
                command.ExecuteNonQuery();
            }


        
                
            
            database.closeConnection();
        }




















        private void pictureBox1_Click(object sender, EventArgs e)
        {
            userForm userForm = new userForm(loginFormInstance);
            userForm.Show();
            this.Hide();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            selectedRow = e.RowIndex;

            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[selectedRow];

                label2.Text = row.Cells[0].Value.ToString();

            }
        }

        private void userBooks_Load(object sender, EventArgs e)
        {
            CreatColumns();
            RefreshDataGrid(dataGridView1);
            label2.Visible = false;
        }

        private void returnButton_Click(object sender, EventArgs e)
        {
            Confirmation();
        }
    }
}
