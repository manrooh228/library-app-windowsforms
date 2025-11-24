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

    public partial class CashierQuery : Form
    {
        DataBase database = new DataBase();

        public CashierQuery()
        {
            InitializeComponent();
        }


        private void messageAdmin()
        {
            database.openConnection();


            var type = typeCombo.Text;
            var text = textBox.Text;
            if (type == "Cұрау типі" || text == "")
            {
                MessageBox.Show("Мәлімет толықтырыңыз!");
            }
            else
            {
                string query = $"insert into queryCashier (type_query, text_query) values ('{type}','{text}')";
                var command = new SqlCommand(query, database.GetConnection());
                command.ExecuteNonQuery();
                MessageBox.Show("Сіздің сұрауныз жберілді!");
            }
            database.closeConnection();
        }








        private void CashierQuery_Load(object sender, EventArgs e)
        {
            typeCombo.KeyPress += (sender, e) => e.Handled = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            messageAdmin();
        }
    }
}
