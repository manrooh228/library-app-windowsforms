using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using System.Windows.Forms;

namespace Kursovoi
{
    public partial class StartForm : Form
    {

        public StartForm()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
            // Создаем таймер для ожидания 1 секунды
            System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
            timer.Interval = 1000; // Интервал в миллисекундах
            timer.Tick += Timer_Tick;
            timer.Start();
        }
        private void Timer_Tick(object sender, EventArgs e)
        {
            // Останавливаем таймер
            ((System.Windows.Forms.Timer)sender).Stop();
            this.Hide();
            // Создаем и отображаем вторую форму
            loginForm form2 = new loginForm();
            form2.Show();

            // Закрываем текущую форму

        }
        private void StartForm_Load(object sender, EventArgs e)
        {

        }
    }
}
