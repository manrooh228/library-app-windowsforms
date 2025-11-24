namespace Kursovoi
{
    partial class addPublish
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
            label1 = new Label();
            addButton = new Button();
            nameTextBox = new TextBox();
            countryCombo = new ComboBox();
            languageCombo = new ComboBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Tomato;
            label1.Font = new Font("Segoe UI Semibold", 20.25F, FontStyle.Bold, GraphicsUnit.Point);
            label1.ForeColor = Color.White;
            label1.Location = new Point(31, 33);
            label1.Name = "label1";
            label1.Size = new Size(278, 37);
            label1.TabIndex = 0;
            label1.Text = "Жарияландыру қосу";
            // 
            // addButton
            // 
            addButton.BackColor = Color.Tomato;
            addButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            addButton.ForeColor = Color.White;
            addButton.Location = new Point(98, 291);
            addButton.Name = "addButton";
            addButton.Size = new Size(109, 40);
            addButton.TabIndex = 1;
            addButton.Text = "ЕНГІЗУ";
            addButton.UseVisualStyleBackColor = false;
            addButton.Click += addButton_Click;
            // 
            // nameTextBox
            // 
            nameTextBox.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Point);
            nameTextBox.Location = new Point(41, 118);
            nameTextBox.Name = "nameTextBox";
            nameTextBox.PlaceholderText = "Атауы";
            nameTextBox.Size = new Size(252, 31);
            nameTextBox.TabIndex = 3;
            // 
            // countryCombo
            // 
            countryCombo.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Point);
            countryCombo.FormattingEnabled = true;
            countryCombo.Items.AddRange(new object[] { "Qazaqstan", "Russia", "Great Britain", "Germany", "Japan", "China" });
            countryCombo.Location = new Point(41, 172);
            countryCombo.Name = "countryCombo";
            countryCombo.Size = new Size(252, 31);
            countryCombo.TabIndex = 4;
            countryCombo.Text = "Елді таңдаңыз";
            // 
            // languageCombo
            // 
            languageCombo.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Point);
            languageCombo.FormattingEnabled = true;
            languageCombo.Items.AddRange(new object[] { "Kazakh", "Russian", "English", "Japanese" });
            languageCombo.Location = new Point(41, 224);
            languageCombo.Name = "languageCombo";
            languageCombo.Size = new Size(252, 31);
            languageCombo.TabIndex = 4;
            languageCombo.Text = "Тіл таңдаңыз";
            // 
            // addPublish
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(339, 378);
            Controls.Add(languageCombo);
            Controls.Add(countryCombo);
            Controls.Add(nameTextBox);
            Controls.Add(addButton);
            Controls.Add(label1);
            Name = "addPublish";
            Text = "Form1";
            Load += addPublish_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button addButton;
        private TextBox nameTextBox;
        private ComboBox countryCombo;
        private ComboBox languageCombo;
    }
}