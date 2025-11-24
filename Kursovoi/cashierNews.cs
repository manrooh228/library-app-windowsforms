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
    public partial class cashierNews : Form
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

        DataBase database = new DataBase();

        int selectedRow;

        public cashierNews()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
            this.loginFormInstance = loginFormInstance;
        }

        private void CreateColumns()
        {
            dataGridView1.Columns.Add("id_order", "id");
            dataGridView1.Columns.Add("name_book", "Book");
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

            string queryString = $"select * from newsCashier";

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

            int rowCount = dataGridView1.Rows.Count;

            for (int i = 0; i < rowCount; i++)
            {
                if (dataGridView1.Rows[i].Cells[0].Value.ToString() == string.Empty)
                {
                    dataGridView1.Rows[i].Cells[4].Value = RowState.Deleted;
                    return;
                }
                dataGridView1.Rows[i].Cells[4].Value = RowState.Deleted;
            }
        }

        private void Update()
        {
            try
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
                        var deleteQuery = $"delete from newsCashier";

                        var command = new SqlCommand(deleteQuery, database.GetConnection());
                        command.ExecuteNonQuery();
                    }

                }

                database.closeConnection();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                MessageBox.Show("An error occurred. Please check the logs for more details.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        ////////

        private void cashierNews_Load(object sender, EventArgs e)
        {
            CreateColumns();
            RefreshDataGrid(dataGridView1);
            if (dataGridView1.Rows.Count == 0)
            {
                dataGridView1.Visible = false;
                NewsLabel.Text = "Жаңа кітап келген жок!";
            }
            else
            {
                dataGridView1.Visible = true;

            }

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            deleteRow();
            Update();
            cashierWindow cashierWindow = new cashierWindow();
            cashierWindow.Show();
            this.Hide();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
