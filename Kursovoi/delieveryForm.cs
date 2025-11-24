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
        public partial class delieveryWindow : Form
        {
            public delieveryWindow()
            {
                InitializeComponent();
                StartPosition = FormStartPosition.CenterScreen;
            }

            private void panel1_Paint(object sender, PaintEventArgs e)
            {

            }

            private void panel1_Click(object sender, EventArgs e)
            {
                DeliveryOrders deliveryOrders = new DeliveryOrders();
                deliveryOrders.Show();
                this.Hide();
            }

            private void label1_Click(object sender, EventArgs e)
            {
                DeliveryOrders deliveryOrder = new DeliveryOrders();
                deliveryOrder.Show();
                this.Hide();
            }

            private void label2_Click(object sender, EventArgs e)
            {
                DeliveryAcceptedOrders delivery = new DeliveryAcceptedOrders();
                delivery.Show();
                this.Hide();
            }

            private void panel2_Click(object sender, EventArgs e)
            {
                DeliveryAcceptedOrders delivery = new DeliveryAcceptedOrders();
                delivery.Show();
                this.Hide();
            }

            private void pictureBox2_Click(object sender, EventArgs e)
            {
                loginForm loginForm = new loginForm();
                loginForm.Show();
                this.Hide();
            }

            private void delieveryWindow_Load(object sender, EventArgs e)
            {

            }

            private void panel3_Click(object sender, EventArgs e)
            {
                deliveryReturnOrders deliveryReturnOrders = new deliveryReturnOrders();
                deliveryReturnOrders.Show();
                this.Hide();
            }

            private void label4_Click(object sender, EventArgs e)
            {
                deliveryReturnOrders deliveryReturnOrders = new deliveryReturnOrders();
                deliveryReturnOrders.Show();
                this.Hide();
            }
        }
    }
