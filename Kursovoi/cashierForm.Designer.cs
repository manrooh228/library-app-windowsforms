namespace Kursovoi
{
    partial class cashierWindow
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(cashierWindow));
            panel1 = new Panel();
            label1 = new Label();
            yourName = new Label();
            panel2 = new Panel();
            label2 = new Label();
            pictureBox2 = new PictureBox();
            label3 = new Label();
            panel3 = new Panel();
            label4 = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Tomato;
            panel1.Controls.Add(label1);
            panel1.Location = new Point(25, 112);
            panel1.Name = "panel1";
            panel1.Size = new Size(357, 96);
            panel1.TabIndex = 0;
            panel1.Click += panel1_Click;
            panel1.Paint += panel1_Paint;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point);
            label1.ForeColor = Color.White;
            label1.Location = new Point(38, 32);
            label1.Name = "label1";
            label1.Size = new Size(196, 32);
            label1.TabIndex = 0;
            label1.Text = "ТАПСЫРЫСТАР";
            label1.Click += label1_Click;
            // 
            // yourName
            // 
            yourName.AutoSize = true;
            yourName.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            yourName.ForeColor = Color.Tomato;
            yourName.Location = new Point(25, 23);
            yourName.Name = "yourName";
            yourName.Size = new Size(0, 21);
            yourName.TabIndex = 1;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Silver;
            panel2.Controls.Add(label2);
            panel2.Location = new Point(25, 223);
            panel2.Name = "panel2";
            panel2.Size = new Size(357, 96);
            panel2.TabIndex = 0;
            panel2.Click += panel2_Click;
            panel2.Paint += panel2_Paint;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point);
            label2.ForeColor = Color.White;
            label2.Location = new Point(38, 28);
            label2.Name = "label2";
            label2.Size = new Size(196, 32);
            label2.TabIndex = 0;
            label2.Text = "ЖАҢАЛЫҚТАР";
            label2.Click += label2_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(341, 34);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(41, 39);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 23;
            pictureBox2.TabStop = false;
            pictureBox2.Click += pictureBox2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Black", 27.75F, FontStyle.Bold, GraphicsUnit.Point);
            label3.Location = new Point(121, 34);
            label3.Name = "label3";
            label3.Size = new Size(150, 50);
            label3.TabIndex = 24;
            label3.Text = "КАССА";
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(224, 224, 224);
            panel3.Controls.Add(label4);
            panel3.Location = new Point(25, 335);
            panel3.Name = "panel3";
            panel3.Size = new Size(357, 96);
            panel3.TabIndex = 0;
            panel3.Click += panel3_Click;
            panel3.Paint += panel3_Paint;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point);
            label4.ForeColor = Color.White;
            label4.Location = new Point(38, 28);
            label4.Name = "label4";
            label4.Size = new Size(179, 32);
            label4.TabIndex = 0;
            label4.Text = "СҰРАУ ЖБЕРУ";
            label4.Click += label4_Click;
            // 
            // cashierWindow
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(409, 532);
            Controls.Add(label3);
            Controls.Add(pictureBox2);
            Controls.Add(yourName);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "cashierWindow";
            Text = "x";
            Load += cashierWindow_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Label yourName;
        private Panel panel2;
        private Label label2;
        private PictureBox pictureBox2;
        private Label label3;
        private Panel panel3;
        private Label label4;
    }
}