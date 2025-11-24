using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kursovoi
{
    public partial class cashierWindow : Form
    {

        public cashierWindow()
        {
            InitializeComponent();

            StartPosition = FormStartPosition.CenterScreen;
        }


















        /////////
        private void cashierWindow_Load(object sender, EventArgs e)
        {

        }


        //////////OrdersClick///////////////
        private void panel1_Click(object sender, EventArgs e)
        {
            OrdersForm ordersForm = new OrdersForm();
            ordersForm.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            OrdersForm ordersForm = new OrdersForm();
            ordersForm.Show();
            this.Hide();
        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        ////////////CashiersNewClick
        ///
        private void label2_Click(object sender, EventArgs e)
        {
            cashierNews cashierNews = new cashierNews();
            cashierNews.Show();
            this.Hide();

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
        ////////
        private void panel2_Click(object sender, EventArgs e)
        {
            cashierNews cashierNews = new cashierNews();
            cashierNews.Show();
            this.Hide();
        }


        ////////CashierQueryClick
        private void label4_Click(object sender, EventArgs e)
        {
            CashierQuery cashierQuery = new CashierQuery();
            cashierQuery.Show();
            this.Hide();
        }

        private void panel3_Click(object sender, EventArgs e)
        {
            CashierQuery cashierQuery = new CashierQuery();
            cashierQuery.Show();
            this.Hide();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            loginForm loginForm = new loginForm();
            this.Hide();
            loginForm.Show();

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }
    }


}

