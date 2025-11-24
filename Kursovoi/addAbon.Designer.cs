namespace Kursovoi
{
    partial class addAbon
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
            deliveryCombo = new ComboBox();
            lgotaCombo = new ComboBox();
            nameTextBox = new TextBox();
            addButton = new Button();
            label1 = new Label();
            addressTextbox = new TextBox();
            numberTextbox = new TextBox();
            pIndexTextbox = new TextBox();
            SuspendLayout();
            // 
            // deliveryCombo
            // 
            deliveryCombo.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Point);
            deliveryCombo.FormattingEnabled = true;
            deliveryCombo.Items.AddRange(new object[] { "Poshta bolimshesi", "Jetkizu" });
            deliveryCombo.Location = new Point(302, 180);
            deliveryCombo.Name = "deliveryCombo";
            deliveryCombo.Size = new Size(187, 31);
            deliveryCombo.TabIndex = 13;
            deliveryCombo.Text = "Жеткізу әдісі";
            // 
            // lgotaCombo
            // 
            lgotaCombo.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Point);
            lgotaCombo.FormattingEnabled = true;
            lgotaCombo.Items.AddRange(new object[] { "Lgota jok", "Zeinetkerlik lgota", "Studenttik lgota" });
            lgotaCombo.Location = new Point(302, 121);
            lgotaCombo.Name = "lgotaCombo";
            lgotaCombo.Size = new Size(187, 31);
            lgotaCombo.TabIndex = 14;
            lgotaCombo.Text = "Льгота таңдаңыз";
            // 
            // nameTextBox
            // 
            nameTextBox.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Point);
            nameTextBox.Location = new Point(42, 121);
            nameTextBox.Name = "nameTextBox";
            nameTextBox.PlaceholderText = "Толық Аты Жөні";
            nameTextBox.Size = new Size(187, 31);
            nameTextBox.TabIndex = 12;
            // 
            // addButton
            // 
            addButton.BackColor = Color.Tomato;
            addButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            addButton.ForeColor = Color.White;
            addButton.Location = new Point(177, 318);
            addButton.Name = "addButton";
            addButton.Size = new Size(173, 44);
            addButton.TabIndex = 11;
            addButton.Text = "ENTER";
            addButton.UseVisualStyleBackColor = false;
            addButton.Click += addButton_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Tomato;
            label1.Font = new Font("Segoe UI Semibold", 20.25F, FontStyle.Bold, GraphicsUnit.Point);
            label1.ForeColor = Color.White;
            label1.Location = new Point(156, 40);
            label1.Name = "label1";
            label1.Size = new Size(224, 37);
            label1.TabIndex = 10;
            label1.Text = "Абонемент қосу";
            // 
            // addressTextbox
            // 
            addressTextbox.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Point);
            addressTextbox.Location = new Point(42, 180);
            addressTextbox.Name = "addressTextbox";
            addressTextbox.PlaceholderText = "Адрес";
            addressTextbox.Size = new Size(187, 31);
            addressTextbox.TabIndex = 12;
            // 
            // numberTextbox
            // 
            numberTextbox.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Point);
            numberTextbox.Location = new Point(42, 240);
            numberTextbox.Name = "numberTextbox";
            numberTextbox.PlaceholderText = "Телефон номері";
            numberTextbox.Size = new Size(187, 31);
            numberTextbox.TabIndex = 12;
            // 
            // pIndexTextbox
            // 
            pIndexTextbox.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Point);
            pIndexTextbox.Location = new Point(302, 240);
            pIndexTextbox.Name = "pIndexTextbox";
            pIndexTextbox.PlaceholderText = "Пошта Индекс";
            pIndexTextbox.Size = new Size(187, 31);
            pIndexTextbox.TabIndex = 12;
            // 
            // addAbon
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(563, 398);
            Controls.Add(addButton);
            Controls.Add(deliveryCombo);
            Controls.Add(lgotaCombo);
            Controls.Add(pIndexTextbox);
            Controls.Add(numberTextbox);
            Controls.Add(addressTextbox);
            Controls.Add(nameTextBox);
            Controls.Add(label1);
            Name = "addAbon";
            Text = "addAbon";
            Load += addAbon_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox deliveryCombo;
        private ComboBox lgotaCombo;
        private TextBox nameTextBox;
        private Button addButton;
        private Label label1;
        private TextBox addressTextbox;
        private TextBox numberTextbox;
        private TextBox pIndexTextbox;
    }
}