namespace Kursovoi
{
    partial class AdminWindow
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminWindow));
            label1 = new Label();
            panel1 = new Panel();
            pictureBox2 = new PictureBox();
            notificationButton = new Button();
            publishesListButton = new Button();
            booksListButton = new Button();
            usersListButton = new Button();
            dataGridView1 = new DataGridView();
            panel2 = new Panel();
            ClearBtn = new Label();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            delTextbox = new TextBox();
            cashierTextbox = new TextBox();
            adminTextbox = new TextBox();
            abonementTextbox = new TextBox();
            passwordTextbox = new TextBox();
            usernameTextbox = new TextBox();
            idTextBox = new TextBox();
            btnRefresh = new PictureBox();
            panel3 = new Panel();
            overrideButton = new Button();
            saveButton = new Button();
            deleteButton = new Button();
            searchTextbox = new TextBox();
            pictureBox1 = new PictureBox();
            label6 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)btnRefresh).BeginInit();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(39, 84);
            label1.Name = "label1";
            label1.Size = new Size(170, 30);
            label1.TabIndex = 0;
            label1.Text = "Пайданушылар";
            // 
            // panel1
            // 
            panel1.BackColor = Color.Tomato;
            panel1.Controls.Add(pictureBox2);
            panel1.Controls.Add(notificationButton);
            panel1.Controls.Add(publishesListButton);
            panel1.Controls.Add(booksListButton);
            panel1.Controls.Add(usersListButton);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(801, 74);
            panel1.TabIndex = 3;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(724, 14);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(53, 50);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 5;
            pictureBox2.TabStop = false;
            pictureBox2.Click += pictureBox2_Click;
            // 
            // notificationButton
            // 
            notificationButton.BackColor = Color.Transparent;
            notificationButton.FlatAppearance.BorderColor = Color.White;
            notificationButton.FlatStyle = FlatStyle.Flat;
            notificationButton.ForeColor = Color.White;
            notificationButton.Location = new Point(612, 26);
            notificationButton.Name = "notificationButton";
            notificationButton.Size = new Size(97, 30);
            notificationButton.TabIndex = 3;
            notificationButton.Text = "Notifications";
            notificationButton.UseVisualStyleBackColor = false;
            notificationButton.Click += notificationButton_Click;
            // 
            // publishesListButton
            // 
            publishesListButton.BackColor = Color.Transparent;
            publishesListButton.FlatAppearance.BorderColor = Color.White;
            publishesListButton.FlatStyle = FlatStyle.Flat;
            publishesListButton.ForeColor = Color.White;
            publishesListButton.Location = new Point(279, 14);
            publishesListButton.Name = "publishesListButton";
            publishesListButton.Size = new Size(114, 42);
            publishesListButton.TabIndex = 3;
            publishesListButton.Text = "Publishes";
            publishesListButton.UseVisualStyleBackColor = false;
            publishesListButton.Click += publishesListButton_Click;
            // 
            // booksListButton
            // 
            booksListButton.BackColor = Color.Transparent;
            booksListButton.FlatAppearance.BorderColor = Color.White;
            booksListButton.FlatStyle = FlatStyle.Flat;
            booksListButton.ForeColor = SystemColors.Control;
            booksListButton.Location = new Point(159, 14);
            booksListButton.Name = "booksListButton";
            booksListButton.Size = new Size(114, 42);
            booksListButton.TabIndex = 3;
            booksListButton.Text = "Books";
            booksListButton.UseVisualStyleBackColor = false;
            booksListButton.Click += button1_Click;
            // 
            // usersListButton
            // 
            usersListButton.BackColor = Color.White;
            usersListButton.FlatStyle = FlatStyle.Flat;
            usersListButton.ForeColor = Color.OrangeRed;
            usersListButton.Location = new Point(39, 14);
            usersListButton.Name = "usersListButton";
            usersListButton.Size = new Size(114, 42);
            usersListButton.TabIndex = 3;
            usersListButton.Text = "Users";
            usersListButton.UseVisualStyleBackColor = false;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.BackgroundColor = SystemColors.ButtonHighlight;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(39, 120);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowTemplate.Height = 25;
            dataGridView1.Size = new Size(354, 393);
            dataGridView1.TabIndex = 4;
            dataGridView1.CellClick += dataGridView1_CellClick;
            // 
            // panel2
            // 
            panel2.BackColor = Color.LightGray;
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(ClearBtn);
            panel2.Controls.Add(label9);
            panel2.Controls.Add(label8);
            panel2.Controls.Add(label7);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(delTextbox);
            panel2.Controls.Add(cashierTextbox);
            panel2.Controls.Add(adminTextbox);
            panel2.Controls.Add(abonementTextbox);
            panel2.Controls.Add(passwordTextbox);
            panel2.Controls.Add(usernameTextbox);
            panel2.Controls.Add(idTextBox);
            panel2.Location = new Point(417, 123);
            panel2.Name = "panel2";
            panel2.Size = new Size(356, 320);
            panel2.TabIndex = 5;
            // 
            // ClearBtn
            // 
            ClearBtn.AutoSize = true;
            ClearBtn.Location = new Point(291, 286);
            ClearBtn.Name = "ClearBtn";
            ClearBtn.Size = new Size(49, 15);
            ClearBtn.TabIndex = 2;
            ClearBtn.Text = "Тазалау";
            ClearBtn.Click += ClearBtn_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(27, 263);
            label9.Name = "label9";
            label9.Size = new Size(63, 15);
            label9.TabIndex = 1;
            label9.Text = "Жеткізуші";
            label9.Click += label9_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(27, 228);
            label8.Name = "label8";
            label8.Size = new Size(46, 15);
            label8.TabIndex = 1;
            label8.Text = "Кассир";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(27, 189);
            label7.Name = "label7";
            label7.Size = new Size(44, 15);
            label7.TabIndex = 1;
            label7.Text = "Админ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(27, 151);
            label5.Name = "label5";
            label5.Size = new Size(69, 15);
            label5.TabIndex = 1;
            label5.Text = "Абонемент";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(27, 110);
            label4.Name = "label4";
            label4.Size = new Size(61, 15);
            label4.TabIndex = 1;
            label4.Text = "Құпия сөз";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(27, 70);
            label3.Name = "label3";
            label3.Size = new Size(87, 15);
            label3.TabIndex = 1;
            label3.Text = "Пайдаланушы";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(27, 31);
            label2.Name = "label2";
            label2.Size = new Size(18, 15);
            label2.TabIndex = 1;
            label2.Text = "ID";
            // 
            // delTextbox
            // 
            delTextbox.Location = new Point(134, 260);
            delTextbox.Name = "delTextbox";
            delTextbox.Size = new Size(206, 23);
            delTextbox.TabIndex = 0;
            delTextbox.TextChanged += delTextbox_TextChanged;
            // 
            // cashierTextbox
            // 
            cashierTextbox.Location = new Point(134, 225);
            cashierTextbox.Name = "cashierTextbox";
            cashierTextbox.Size = new Size(206, 23);
            cashierTextbox.TabIndex = 0;
            // 
            // adminTextbox
            // 
            adminTextbox.Location = new Point(134, 186);
            adminTextbox.Name = "adminTextbox";
            adminTextbox.Size = new Size(206, 23);
            adminTextbox.TabIndex = 0;
            // 
            // abonementTextbox
            // 
            abonementTextbox.Location = new Point(134, 148);
            abonementTextbox.Name = "abonementTextbox";
            abonementTextbox.Size = new Size(206, 23);
            abonementTextbox.TabIndex = 0;
            // 
            // passwordTextbox
            // 
            passwordTextbox.Location = new Point(134, 107);
            passwordTextbox.Name = "passwordTextbox";
            passwordTextbox.Size = new Size(206, 23);
            passwordTextbox.TabIndex = 0;
            // 
            // usernameTextbox
            // 
            usernameTextbox.Location = new Point(134, 67);
            usernameTextbox.Name = "usernameTextbox";
            usernameTextbox.Size = new Size(206, 23);
            usernameTextbox.TabIndex = 0;
            // 
            // idTextBox
            // 
            idTextBox.Location = new Point(134, 28);
            idTextBox.Name = "idTextBox";
            idTextBox.Size = new Size(206, 23);
            idTextBox.TabIndex = 0;
            idTextBox.TextChanged += idTextBox_TextChanged;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = SystemColors.Control;
            btnRefresh.Image = (Image)resources.GetObject("btnRefresh.Image");
            btnRefresh.Location = new Point(368, 89);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(25, 28);
            btnRefresh.SizeMode = PictureBoxSizeMode.Zoom;
            btnRefresh.TabIndex = 4;
            btnRefresh.TabStop = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // panel3
            // 
            panel3.BackColor = Color.White;
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.Controls.Add(overrideButton);
            panel3.Controls.Add(saveButton);
            panel3.Controls.Add(deleteButton);
            panel3.Location = new Point(418, 449);
            panel3.Name = "panel3";
            panel3.Size = new Size(355, 64);
            panel3.TabIndex = 5;
            // 
            // overrideButton
            // 
            overrideButton.FlatAppearance.BorderColor = Color.Tomato;
            overrideButton.FlatAppearance.BorderSize = 2;
            overrideButton.FlatStyle = FlatStyle.Flat;
            overrideButton.ForeColor = Color.Tomato;
            overrideButton.Location = new Point(238, 12);
            overrideButton.Name = "overrideButton";
            overrideButton.Size = new Size(97, 38);
            overrideButton.TabIndex = 0;
            overrideButton.Text = "Өзгерту";
            overrideButton.UseVisualStyleBackColor = true;
            overrideButton.Click += overrideButton_Click;
            // 
            // saveButton
            // 
            saveButton.FlatAppearance.BorderColor = Color.Tomato;
            saveButton.FlatAppearance.BorderSize = 2;
            saveButton.FlatStyle = FlatStyle.Flat;
            saveButton.ForeColor = Color.Tomato;
            saveButton.Location = new Point(133, 12);
            saveButton.Name = "saveButton";
            saveButton.Size = new Size(99, 38);
            saveButton.TabIndex = 0;
            saveButton.Text = "Сақтау";
            saveButton.UseVisualStyleBackColor = true;
            saveButton.Click += saveButton_Click;
            // 
            // deleteButton
            // 
            deleteButton.FlatAppearance.BorderColor = Color.Tomato;
            deleteButton.FlatAppearance.BorderSize = 2;
            deleteButton.FlatStyle = FlatStyle.Flat;
            deleteButton.ForeColor = Color.Tomato;
            deleteButton.Location = new Point(28, 12);
            deleteButton.Name = "deleteButton";
            deleteButton.Size = new Size(99, 38);
            deleteButton.TabIndex = 0;
            deleteButton.Text = "Өшіру";
            deleteButton.UseVisualStyleBackColor = true;
            deleteButton.Click += deleteButton_Click;
            // 
            // searchTextbox
            // 
            searchTextbox.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point);
            searchTextbox.Location = new Point(226, 92);
            searchTextbox.Name = "searchTextbox";
            searchTextbox.PlaceholderText = "Іздеу";
            searchTextbox.Size = new Size(100, 22);
            searchTextbox.TabIndex = 6;
            searchTextbox.TextChanged += searchTextbox_TextChanged;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(332, 89);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(30, 28);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 7;
            pictureBox1.TabStop = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Point);
            label6.Location = new Point(418, 87);
            label6.Name = "label6";
            label6.Size = new Size(165, 30);
            label6.TabIndex = 0;
            label6.Text = "Өзгерту панелі";
            // 
            // AdminWindow
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 542);
            Controls.Add(pictureBox1);
            Controls.Add(searchTextbox);
            Controls.Add(btnRefresh);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(dataGridView1);
            Controls.Add(panel1);
            Controls.Add(label6);
            Controls.Add(label1);
            Name = "AdminWindow";
            Text = "Form2";
            Load += AdminWindow_Load;
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)btnRefresh).EndInit();
            panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Panel panel1;
        private Button usersListButton;
        private Button publishesListButton;
        private Button booksListButton;
        private DataGridView dataGridView1;
        private PictureBox btnRefresh;
        private Panel panel2;
        private Panel panel3;
        private Button overrideButton;
        private Button saveButton;
        private Button deleteButton;
        private TextBox idTextBox;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private TextBox passwordTextbox;
        private TextBox usernameTextbox;
        private TextBox searchTextbox;
        private PictureBox pictureBox1;
        private Label label6;
        private Label ClearBtn;
        private Label label9;
        private Label label8;
        private Label label7;
        private TextBox cashierTextbox;
        private TextBox adminTextbox;
        private TextBox abonementTextbox;
        private TextBox delTextbox;
        private PictureBox pictureBox2;
        private Button notificationButton;
    }
}