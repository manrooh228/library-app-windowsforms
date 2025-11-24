namespace Kursovoi
{
    partial class userForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(userForm));
            pictureBox1 = new PictureBox();
            searchTextbox = new TextBox();
            dataGridView1 = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            addButton = new Button();
            nameLabel = new Label();
            genreLabel = new Label();
            publishLabel = new Label();
            btnRefresh = new PictureBox();
            comboBox1 = new ComboBox();
            yourName = new Label();
            Userlabel = new Label();
            pictureBox2 = new PictureBox();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnRefresh).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(347, 23);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(30, 28);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 15;
            pictureBox1.TabStop = false;
            // 
            // searchTextbox
            // 
            searchTextbox.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            searchTextbox.Location = new Point(383, 24);
            searchTextbox.Name = "searchTextbox";
            searchTextbox.PlaceholderText = "Search";
            searchTextbox.Size = new Size(171, 27);
            searchTextbox.TabIndex = 14;
            searchTextbox.TextChanged += searchTextbox_TextChanged;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.BackgroundColor = SystemColors.ButtonHighlight;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(26, 72);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowTemplate.Height = 25;
            dataGridView1.Size = new Size(528, 352);
            dataGridView1.TabIndex = 13;
            dataGridView1.CellClick += dataGridView1_CellClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(26, 19);
            label1.Name = "label1";
            label1.Size = new Size(108, 30);
            label1.TabIndex = 16;
            label1.Text = "Кітапхана";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(574, 83);
            label2.Name = "label2";
            label2.Size = new Size(137, 20);
            label2.TabIndex = 17;
            label2.Text = "Таңдалған кітап:";
            label2.Click += label2_Click;
            // 
            // addButton
            // 
            addButton.FlatAppearance.BorderColor = Color.DimGray;
            addButton.FlatAppearance.BorderSize = 2;
            addButton.FlatStyle = FlatStyle.Flat;
            addButton.ForeColor = Color.Black;
            addButton.Location = new Point(576, 162);
            addButton.Name = "addButton";
            addButton.Size = new Size(197, 42);
            addButton.TabIndex = 18;
            addButton.Text = "Тапсырыс жберу";
            addButton.UseVisualStyleBackColor = true;
            addButton.Click += addButton_Click;
            // 
            // nameLabel
            // 
            nameLabel.AutoSize = true;
            nameLabel.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point);
            nameLabel.Location = new Point(576, 115);
            nameLabel.Name = "nameLabel";
            nameLabel.Size = new Size(13, 20);
            nameLabel.TabIndex = 17;
            nameLabel.Text = " ";
            nameLabel.Click += label2_Click;
            // 
            // genreLabel
            // 
            genreLabel.AutoSize = true;
            genreLabel.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point);
            genreLabel.Location = new Point(645, 139);
            genreLabel.Name = "genreLabel";
            genreLabel.Size = new Size(13, 20);
            genreLabel.TabIndex = 17;
            genreLabel.Text = " ";
            genreLabel.Click += label3_Click;
            // 
            // publishLabel
            // 
            publishLabel.AutoSize = true;
            publishLabel.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point);
            publishLabel.Location = new Point(645, 195);
            publishLabel.Name = "publishLabel";
            publishLabel.Size = new Size(13, 20);
            publishLabel.TabIndex = 17;
            publishLabel.Text = " ";
            publishLabel.Click += label3_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = SystemColors.Control;
            btnRefresh.Image = (Image)resources.GetObject("btnRefresh.Image");
            btnRefresh.Location = new Point(316, 23);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(25, 28);
            btnRefresh.SizeMode = PictureBoxSizeMode.Zoom;
            btnRefresh.TabIndex = 19;
            btnRefresh.TabStop = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Select Genre", "Фантастика", "Фэнтази", "Драма", "Детектив", "Научное", "Биография", "Роман", "Поэзия", "Ужасы", "Историческое" });
            comboBox1.Location = new Point(189, 28);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(121, 23);
            comboBox1.TabIndex = 20;
            comboBox1.Text = "Select Genre";
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // yourName
            // 
            yourName.AutoSize = true;
            yourName.ForeColor = SystemColors.ControlLightLight;
            yourName.Location = new Point(580, -48);
            yourName.Name = "yourName";
            yourName.Size = new Size(0, 15);
            yourName.TabIndex = 4;
            // 
            // Userlabel
            // 
            Userlabel.AutoSize = true;
            Userlabel.Location = new Point(576, 26);
            Userlabel.Name = "Userlabel";
            Userlabel.Size = new Size(0, 15);
            Userlabel.TabIndex = 21;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(732, 23);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(41, 39);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 22;
            pictureBox2.TabStop = false;
            pictureBox2.Click += pictureBox2_Click;
            // 
            // button1
            // 
            button1.FlatAppearance.BorderColor = Color.DimGray;
            button1.FlatAppearance.BorderSize = 2;
            button1.FlatStyle = FlatStyle.Flat;
            button1.ForeColor = Color.Black;
            button1.Location = new Point(576, 230);
            button1.Name = "button1";
            button1.Size = new Size(197, 42);
            button1.TabIndex = 18;
            button1.Text = "Менің кітаптарым";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // userForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(pictureBox2);
            Controls.Add(Userlabel);
            Controls.Add(yourName);
            Controls.Add(comboBox1);
            Controls.Add(btnRefresh);
            Controls.Add(button1);
            Controls.Add(addButton);
            Controls.Add(publishLabel);
            Controls.Add(genreLabel);
            Controls.Add(nameLabel);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Controls.Add(searchTextbox);
            Controls.Add(dataGridView1);
            Name = "userForm";
            Text = "Form1";
            Load += userForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnRefresh).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private TextBox searchTextbox;
        private DataGridView dataGridView1;
        private Label label1;
        private Label label2;
        private Button addButton;
        private Label nameLabel;
        private Label genreLabel;
        private Label publishLabel;
        private PictureBox btnRefresh;
        private ComboBox comboBox1;
        private Label yourName;
        private Label Userlabel;
        private PictureBox pictureBox2;
        private Button button1;
    }
}