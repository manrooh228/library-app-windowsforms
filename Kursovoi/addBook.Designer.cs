namespace Kursovoi
{
    partial class addBook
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
            publishCombo = new ComboBox();
            genreCombo = new ComboBox();
            nameTextBox = new TextBox();
            addButton = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // publishCombo
            // 
            publishCombo.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Point);
            publishCombo.FormattingEnabled = true;
            publishCombo.Location = new Point(32, 235);
            publishCombo.Name = "publishCombo";
            publishCombo.Size = new Size(227, 31);
            publishCombo.TabIndex = 8;
            publishCombo.Text = "Жарияландыру таңдаңыз";
            // 
            // genreCombo
            // 
            genreCombo.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Point);
            genreCombo.FormattingEnabled = true;
            genreCombo.Items.AddRange(new object[] { "Фантастика", "", "Фэнтази", "", "Драма", "", "Детектив", "", "Гылыми", "", "Омирбайны", "", "Роман", "", "Поэзия", "", "Ужас", "", "Тарихи" });
            genreCombo.Location = new Point(32, 183);
            genreCombo.Name = "genreCombo";
            genreCombo.Size = new Size(227, 31);
            genreCombo.TabIndex = 9;
            genreCombo.Text = "Жанр таңдаңыз";
            // 
            // nameTextBox
            // 
            nameTextBox.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Point);
            nameTextBox.Location = new Point(32, 128);
            nameTextBox.Name = "nameTextBox";
            nameTextBox.PlaceholderText = "Кітаптың аты";
            nameTextBox.Size = new Size(227, 31);
            nameTextBox.TabIndex = 7;
            // 
            // addButton
            // 
            addButton.BackColor = Color.Tomato;
            addButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            addButton.ForeColor = Color.White;
            addButton.Location = new Point(93, 299);
            addButton.Name = "addButton";
            addButton.Size = new Size(109, 40);
            addButton.TabIndex = 6;
            addButton.Text = "ЕНГІЗУ";
            addButton.UseVisualStyleBackColor = false;
            addButton.Click += addButton_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Tomato;
            label1.Font = new Font("Segoe UI Semibold", 20.25F, FontStyle.Bold, GraphicsUnit.Point);
            label1.ForeColor = Color.White;
            label1.Location = new Point(71, 51);
            label1.Name = "label1";
            label1.Size = new Size(148, 37);
            label1.TabIndex = 5;
            label1.Text = "Kітап қосу";
            // 
            // addBook
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(291, 378);
            Controls.Add(publishCombo);
            Controls.Add(genreCombo);
            Controls.Add(nameTextBox);
            Controls.Add(addButton);
            Controls.Add(label1);
            Name = "addBook";
            Text = "Form1";
            Load += addBook_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox publishCombo;
        private ComboBox genreCombo;
        private TextBox nameTextBox;
        private Button addButton;
        private Label label1;
    }
}