using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kursovoi
{
    public partial class adminNotifications : Form
    {

        private FlowLayoutPanel panelContainer; // контейнер для панелей
        private VScrollBar vScrollBar;
        private Panel topPanel;
        DataBase database = new DataBase();
        public adminNotifications()
        {
            InitializeComponents();
            InitializeComponent();
        }
        private void InitializeComponents()
        {

            panelContainer = new FlowLayoutPanel();
            panelContainer.Dock = DockStyle.Fill; // Заполняет оставшееся пространство под topPanel
            panelContainer.FlowDirection = FlowDirection.LeftToRight;
            panelContainer.AutoScroll = true; // Включаем автоматическую прокрутку
            Label backLabel = new Label();
            backLabel.Text = "артқа";
            backLabel.Font = new Font("Segoe UI Semibold", 16, FontStyle.Bold);
            backLabel.AutoSize = true;
            backLabel.Location = new Point(10, 20);
            backLabel.Click += new EventHandler(label_Click);
            Controls.Add(backLabel);
            Controls.Add(panelContainer);


            Controls.Add(topPanel);




            database.openConnection();
            
            
                string query = "SELECT id_query, type_query, text_query FROM queryCashier";

                    SqlCommand command = new SqlCommand(query, database.GetConnection());
                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    Label label1 = new Label();
                    label1.Text = "NOTIFICATIONS";
                    label1.Font = new Font("Segoe UI Semibold", 24, FontStyle.Bold);
                    label1.AutoSize = true;
                    label1.Margin = new Padding(120, 50, 0, 50);

                    panelContainer.Controls.Add(label1);


                    foreach (DataRow row in dataTable.Rows)
                    {
                        Panel panel = new Panel();
                        panel.BorderStyle = BorderStyle.FixedSingle;
                        panel.Width = 350;
                        panel.Height = 120;
                        panel.Margin = new Padding(90, 10, 0, 0);

                        Label label = new Label();
                        label.Font = new Font("Segoe UI", 12, FontStyle.Regular);
                        label.Text = $"ID: {row["id_query"]}\nType: {row["type_query"]}\nText: {row["text_query"]}";
                        label.MaximumSize = new Size(250, 0);
                        label.Dock = DockStyle.Fill;
                        panel.Controls.Add(label);

                        panelContainer.Controls.Add(panel);
                    
                    }   
            
        }
        private void VScrollBar_Scroll(object sender, ScrollEventArgs e)
        {

        }
        private void adminNotifications_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            AdminWindow adminWindow = new AdminWindow();    
            adminWindow.Show();
            this.Hide();
        }
        private void label_Click(object sender, EventArgs e)
            {
            AdminWindow adminWindow = new AdminWindow();
            adminWindow.Show();
            this.Hide();
        }

    }
}
