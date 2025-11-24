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

namespace Kursovoi
{
    public partial class addBook : Form
    {
        DataBase database = new DataBase();

        public addBook()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
        }


        private void FillPublishCombo()
        {  
            database.openConnection();

            string query = "SELECT name_pub FROM publish";
            SqlCommand command = new SqlCommand(query, database.GetConnection());
            SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                string namePub = reader["name_pub"].ToString();
                publishCombo.Items.Add(namePub);
            }

            reader.Close();
            database.closeConnection();
        }

        private void addButton_Click(object sender, EventArgs e)
        {
            database.openConnection();

            var name = nameTextBox.Text;
            var country = genreCombo.Text;
            var lang = publishCombo.Text;

            database.openConnection();

            string proverka1 = genreCombo.Text;
            string proverka2 = publishCombo.Text;
            string proverka3 = nameTextBox.Text;

            if (proverka1 == "Жанр таңдаңыз")
            {
                MessageBox.Show("Жанр таңдалғаң жоқ!");
            }
            else if (proverka2 == "Жарияландыру таңдаңыз")
            {
                MessageBox.Show("Жарияландыру таңдаңыз!");
            }
            else if (proverka3 == "")
            {
                MessageBox.Show("Кітаптың атауын енгізіңіз!");
            }
            else
            {
                var addQuery = $"insert into Books (name_book, type_book, name_publish) values ('{name}', '{country}', '{lang}')";

                var command = new SqlCommand(addQuery, database.GetConnection());
                command.ExecuteNonQuery();

                var NewsBook = $"insert into newsCashier (name_book, type_book, name_publish) values ('{name}', '{country}', '{lang}')";

                var newcommand = new SqlCommand(NewsBook, database.GetConnection());
                newcommand.ExecuteNonQuery();
                MessageBox.Show("Жаңа кітап сәтті енгізілді!", "Success!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Hide();
            }
        }

        private void addBook_Load(object sender, EventArgs e)
        {
            FillPublishCombo();
            genreCombo.KeyPress += (sender, e) => e.Handled = true;
            publishCombo.KeyPress += (sender, e) => e.Handled = true;
        }
    }
}   