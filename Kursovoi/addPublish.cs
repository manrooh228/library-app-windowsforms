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
    public partial class addPublish : Form
    {

        DataBase database = new DataBase();

        public addPublish()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void addButton_Click(object sender, EventArgs e)
        {
            database.openConnection();

            var name = nameTextBox.Text;
            var country = countryCombo.Text;
            var lang = languageCombo.Text;

            database.openConnection();

            string proverka1 = countryCombo.Text;
            string proverka2 = languageCombo.Text;
            string proverka3 = nameTextBox.Text;

            if (proverka1 == "Елді таңдаңыз")
            {
                MessageBox.Show("Ел таңдаңыз!");
            }
            else if (proverka2 == "Тіл таңдаңыз")
            {
                MessageBox.Show("Тіл таңдаңыз!");
            }
            else if (proverka3 == "")
            {
                MessageBox.Show("Атауын таңдаңыз!");
            }
            else
            {
                var addQuery = $"insert into publish (name_pub, country_pub, lang_pub) values ('{name}', '{country}', '{lang}')";

                var command = new SqlCommand(addQuery, database.GetConnection());
                command.ExecuteNonQuery();

                MessageBox.Show("New publish created succesfully!", "Success!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Hide();
            }

            database.closeConnection();

        }

        private void addPublish_Load(object sender, EventArgs e)
        {
            countryCombo.KeyPress += (sender, e) => e.Handled = true;
            languageCombo.KeyPress += (sender, e) => e.Handled = true;
        }
    }
}
