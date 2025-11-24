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
using Org.BouncyCastle.Tls;
using System.Diagnostics.Metrics;
using System.Xml.Linq;
using System.Runtime.Intrinsics.Arm;
using System.Diagnostics.Eventing.Reader;
using static Kursovoi.userForm;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolBar;

namespace Kursovoi
{
    public partial class addAbon : Form
    {


        private loginForm loginFormInstance;
        public addAbon(loginForm loginFormInstance)
        {
            InitializeComponent();
            this.loginFormInstance = loginFormInstance;
            StartPosition = FormStartPosition.CenterScreen;
        }
        DataBase database = new DataBase();
        private void Change()
        {



            ////////////////////////////////////////////





            /////////////////////////////////////

            database.openConnection();

            var name = nameTextBox.Text;
            var address = addressTextbox.Text;
            var number = numberTextbox.Text;
            var lgot = lgotaCombo.Text;
            var del = deliveryCombo.Text;
            var ind = pIndexTextbox.Text;

            //////////////////////////////////////
            ///     
            int cost = 0;
            string skidka = "";
            if (lgot == "Lgota jok")
            {
                cost = 5000;
                skidka = "-0%";
            }
            else if (lgot == "Zeinetkerlik lgota")
            {
                cost = 2000;
                skidka = "-60%";
            }
            else if (lgot == "Studenttik lgota")
            {
                cost = 3000;
                skidka = "-40%";
            }
            else
            {
                MessageBox.Show("Льгота таңдаңыз!");
            }


            if (name == "")
            {
                MessageBox.Show("Атыңызды енгізініз!");
            }
            else if (address == "")
            {
                MessageBox.Show("Адресс таңданыз!");
            }
            else if (number == "")
            {
                MessageBox.Show("Номер жазыныз!");
            }

            else if (del == "Жеткізу әдісі")
            {
                MessageBox.Show("Жеткізу әдісі танданыз!");
            }
            else if (ind == "")
            {
                MessageBox.Show("Индекс жазыныз!");
            }
            else
            {


                DialogResult result = MessageBox.Show($"Сіздің абонементіңіз {cost}! Сатып алу?", $"Скидка {skidka} !", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);

                if (result == DialogResult.Yes)
                {
                    string username = loginFormInstance.Username;
                    int id = loginFormInstance.Id;
                    bool abon = true;

                    // Исправленный SQL-запрос
                    var changeQuery = $"UPDATE register SET have_Abon = '{abon}' WHERE id_user = {id}";

                    var command = new SqlCommand(changeQuery, database.GetConnection());
                    command.ExecuteNonQuery();


                    var addQuery = $"insert into AbonementUsers (username,name_ab, address_ab, num_ab, lgot_ab, del_ab, ind_ab, cost_ab) values ('{username}','{name}', '{address}', '{number}','{lgot}','{del}','{ind}','{cost}')";

                    var command1 = new SqlCommand(addQuery, database.GetConnection());
                    command1.ExecuteNonQuery();
                    MessageBox.Show("Сатып алғаңызға рақмет!");

                    userForm userForm = new userForm(loginFormInstance);
                    userForm.Show();
                    this.Hide();
                }
                else
                {
                    userForm userForm = new userForm(loginFormInstance);
                    userForm.Show();
                    this.Hide();
                }

                this.TopMost = true;

            }


        }





















        private void addButton_Click(object sender, EventArgs e)
        {
            Change();

        }

        private void addAbon_Load(object sender, EventArgs e)
        {
            lgotaCombo.KeyPress += (sender, e) => e.Handled = true;
            deliveryCombo.KeyPress += (sender, e) => e.Handled = true;
        }
    }
}
