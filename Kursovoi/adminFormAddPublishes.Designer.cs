namespace Kursovoi
{
    partial class adminPublishesWindow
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(adminPublishesWindow));
            panel1 = new Panel();
            notificationButton = new Button();
            pictureBox2 = new PictureBox();
            publishesListButton = new Button();
            booksListButton = new Button();
            usersListButton = new Button();
            pictureBox1 = new PictureBox();
            searchTextbox = new TextBox();
            btnRefresh = new PictureBox();
            dataGridView1 = new DataGridView();
            label1 = new Label();
            panel3 = new Panel();
            overrideButton = new Button();
            addButton = new Button();
            saveButton = new Button();
            deleteButton = new Button();
            panel2 = new Panel();
            ClearBtn = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            languageTextbox = new TextBox();
            countryTextbox = new TextBox();
            nameTextbox = new TextBox();
            idTextBox = new TextBox();
            label6 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnRefresh).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Tomato;
            panel1.Controls.Add(notificationButton);
            panel1.Controls.Add(pictureBox2);
            panel1.Controls.Add(publishesListButton);
            panel1.Controls.Add(booksListButton);
            panel1.Controls.Add(usersListButton);
            panel1.Location = new Point(0, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(801, 74);
            panel1.TabIndex = 4;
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
            notificationButton.TabIndex = 16;
            notificationButton.Text = "Notifications";
            notificationButton.UseVisualStyleBackColor = false;
            notificationButton.Click += notificationButton_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(724, 14);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(53, 50);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 16;
            pictureBox2.TabStop = false;
            pictureBox2.Click += pictureBox2_Click;
            // 
            // publishesListButton
            // 
            publishesListButton.BackColor = Color.White;
            publishesListButton.FlatAppearance.BorderColor = Color.White;
            publishesListButton.FlatStyle = FlatStyle.Flat;
            publishesListButton.ForeColor = Color.Tomato;
            publishesListButton.Location = new Point(279, 14);
            publishesListButton.Name = "publishesListButton";
            publishesListButton.Size = new Size(114, 42);
            publishesListButton.TabIndex = 3;
            publishesListButton.Text = "Publishes";
            publishesListButton.UseVisualStyleBackColor = false;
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
            booksListButton.Click += booksListButton_Click;
            // 
            // usersListButton
            // 
            usersListButton.BackColor = Color.Transparent;
            usersListButton.FlatStyle = FlatStyle.Flat;
            usersListButton.ForeColor = Color.White;
            usersListButton.Location = new Point(39, 14);
            usersListButton.Name = "usersListButton";
            usersListButton.Size = new Size(114, 42);
            usersListButton.TabIndex = 3;
            usersListButton.Text = "Users";
            usersListButton.UseVisualStyleBackColor = false;
            usersListButton.Click += usersListButton_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(332, 92);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(30, 28);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 12;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // searchTextbox
            // 
            searchTextbox.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point);
            searchTextbox.Location = new Point(226, 95);
            searchTextbox.Name = "searchTextbox";
            searchTextbox.PlaceholderText = "Іздеу";
            searchTextbox.Size = new Size(100, 22);
            searchTextbox.TabIndex = 11;
            searchTextbox.TextChanged += searchTextbox_TextChanged;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = SystemColors.Control;
            btnRefresh.Image = (Image)resources.GetObject("btnRefresh.Image");
            btnRefresh.Location = new Point(368, 92);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(25, 28);
            btnRefresh.SizeMode = PictureBoxSizeMode.Zoom;
            btnRefresh.TabIndex = 9;
            btnRefresh.TabStop = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.BackgroundColor = SystemColors.ButtonHighlight;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(39, 123);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowTemplate.Height = 25;
            dataGridView1.Size = new Size(354, 393);
            dataGridView1.TabIndex = 10;
            dataGridView1.CellClick += dataGridView1_CellClick;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(39, 87);
            label1.Name = "label1";
            label1.Size = new Size(183, 30);
            label1.TabIndex = 8;
            label1.Text = "Жарияланымдар";
            label1.Click += label1_Click;
            // 
            // panel3
            // 
            panel3.BackColor = SystemColors.ControlLightLight;
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.Controls.Add(overrideButton);
            panel3.Controls.Add(addButton);
            panel3.Controls.Add(saveButton);
            panel3.Controls.Add(deleteButton);
            panel3.Location = new Point(414, 359);
            panel3.Name = "panel3";
            panel3.Size = new Size(355, 154);
            panel3.TabIndex = 15;
            // 
            // overrideButton
            // 
            overrideButton.FlatAppearance.BorderColor = Color.Tomato;
            overrideButton.FlatAppearance.BorderSize = 2;
            overrideButton.FlatStyle = FlatStyle.Flat;
            overrideButton.ForeColor = Color.Tomato;
            overrideButton.Location = new Point(181, 82);
            overrideButton.Name = "overrideButton";
            overrideButton.Size = new Size(154, 54);
            overrideButton.TabIndex = 0;
            overrideButton.Text = "Өзгерту";
            overrideButton.UseVisualStyleBackColor = true;
            overrideButton.Click += overrideButton_Click;
            // 
            // addButton
            // 
            addButton.FlatAppearance.BorderColor = Color.Tomato;
            addButton.FlatAppearance.BorderSize = 2;
            addButton.FlatStyle = FlatStyle.Flat;
            addButton.ForeColor = Color.Tomato;
            addButton.Location = new Point(21, 12);
            addButton.Name = "addButton";
            addButton.Size = new Size(154, 54);
            addButton.TabIndex = 0;
            addButton.Text = "Қосу";
            addButton.UseVisualStyleBackColor = true;
            addButton.Click += addButton_Click;
            // 
            // saveButton
            // 
            saveButton.FlatAppearance.BorderColor = Color.Tomato;
            saveButton.FlatAppearance.BorderSize = 2;
            saveButton.FlatStyle = FlatStyle.Flat;
            saveButton.ForeColor = Color.Tomato;
            saveButton.Location = new Point(21, 82);
            saveButton.Name = "saveButton";
            saveButton.Size = new Size(154, 54);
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
            deleteButton.Location = new Point(181, 12);
            deleteButton.Name = "deleteButton";
            deleteButton.Size = new Size(154, 54);
            deleteButton.TabIndex = 0;
            deleteButton.Text = "Өшіру";
            deleteButton.UseVisualStyleBackColor = true;
            deleteButton.Click += deleteButton_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.LightGray;
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(ClearBtn);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(languageTextbox);
            panel2.Controls.Add(countryTextbox);
            panel2.Controls.Add(nameTextbox);
            panel2.Controls.Add(idTextBox);
            panel2.Location = new Point(413, 123);
            panel2.Name = "panel2";
            panel2.Size = new Size(356, 230);
            panel2.TabIndex = 14;
            // 
            // ClearBtn
            // 
            ClearBtn.AutoSize = true;
            ClearBtn.Location = new Point(291, 186);
            ClearBtn.Name = "ClearBtn";
            ClearBtn.Size = new Size(49, 15);
            ClearBtn.TabIndex = 2;
            ClearBtn.Text = "Тазалау";
            ClearBtn.Click += ClearBtn_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(27, 151);
            label5.Name = "label5";
            label5.Size = new Size(84, 15);
            label5.TabIndex = 1;
            label5.Text = "Жариялау тілі";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(27, 110);
            label4.Name = "label4";
            label4.Size = new Size(82, 15);
            label4.TabIndex = 1;
            label4.Text = "Жариялау елі";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(27, 70);
            label3.Name = "label3";
            label3.Size = new Size(63, 15);
            label3.TabIndex = 1;
            label3.Text = "Жариялау";
            label3.Click += label3_Click;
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
            // languageTextbox
            // 
            languageTextbox.Location = new Point(134, 148);
            languageTextbox.Name = "languageTextbox";
            languageTextbox.Size = new Size(206, 23);
            languageTextbox.TabIndex = 0;
            // 
            // countryTextbox
            // 
            countryTextbox.Location = new Point(134, 107);
            countryTextbox.Name = "countryTextbox";
            countryTextbox.Size = new Size(206, 23);
            countryTextbox.TabIndex = 0;
            // 
            // nameTextbox
            // 
            nameTextbox.Location = new Point(134, 67);
            nameTextbox.Name = "nameTextbox";
            nameTextbox.Size = new Size(206, 23);
            nameTextbox.TabIndex = 0;
            // 
            // idTextBox
            // 
            idTextBox.Location = new Point(134, 28);
            idTextBox.Name = "idTextBox";
            idTextBox.Size = new Size(206, 23);
            idTextBox.TabIndex = 0;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Point);
            label6.Location = new Point(414, 87);
            label6.Name = "label6";
            label6.Size = new Size(165, 30);
            label6.TabIndex = 13;
            label6.Text = "Өзгерту панелі";
            // 
            // adminPublishesWindow
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 542);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(label6);
            Controls.Add(pictureBox1);
            Controls.Add(searchTextbox);
            Controls.Add(btnRefresh);
            Controls.Add(dataGridView1);
            Controls.Add(label1);
            Controls.Add(panel1);
            Name = "adminPublishesWindow";
            Text = "Form1";
            Load += adminPublishesWindow_Load;
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnRefresh).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel3.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Button publishesListButton;
        private Button booksListButton;
        private Button usersListButton;
        private PictureBox pictureBox1;
        private TextBox searchTextbox;
        private PictureBox btnRefresh;
        private DataGridView dataGridView1;
        private Label label1;
        private Panel panel3;
        private Button overrideButton;
        private Button saveButton;
        private Button deleteButton;
        private Panel panel2;
        private Label ClearBtn;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private TextBox languageTextbox;
        private TextBox countryTextbox;
        private TextBox nameTextbox;
        private TextBox idTextBox;
        private Label label6;
        private Button addButton;
        private PictureBox pictureBox2;
        private Button notificationButton;
    }
}