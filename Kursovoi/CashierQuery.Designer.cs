namespace Kursovoi
{
    partial class CashierQuery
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
            textBox = new RichTextBox();
            typeCombo = new ComboBox();
            label3 = new Label();
            label1 = new Label();
            button1 = new Button();
            SuspendLayout();
            // 
            // textBox
            // 
            textBox.Location = new Point(34, 161);
            textBox.Name = "textBox";
            textBox.Size = new Size(447, 129);
            textBox.TabIndex = 0;
            textBox.Text = "";
            // 
            // typeCombo
            // 
            typeCombo.FormattingEnabled = true;
            typeCombo.Items.AddRange(new object[] { "Book add", "Publish add", "Other" });
            typeCombo.Location = new Point(34, 83);
            typeCombo.Name = "typeCombo";
            typeCombo.Size = new Size(121, 23);
            typeCombo.TabIndex = 1;
            typeCombo.Text = "Сұрау типі";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Black", 27.75F, FontStyle.Bold, GraphicsUnit.Point);
            label3.Location = new Point(184, 24);
            label3.Name = "label3";
            label3.Size = new Size(133, 50);
            label3.TabIndex = 25;
            label3.Text = "Cұрау";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(34, 126);
            label1.Name = "label1";
            label1.Size = new Size(141, 15);
            label1.TabIndex = 26;
            label1.Text = "Сұрауынызды жазыңыз:";
            // 
            // button1
            // 
            button1.Location = new Point(167, 311);
            button1.Name = "button1";
            button1.Size = new Size(166, 43);
            button1.TabIndex = 27;
            button1.Text = "Жберу";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // CashierQuery
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(528, 395);
            Controls.Add(button1);
            Controls.Add(label1);
            Controls.Add(label3);
            Controls.Add(typeCombo);
            Controls.Add(textBox);
            Name = "CashierQuery";
            Text = "CashierQuery";
            Load += CashierQuery_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RichTextBox textBox;
        private ComboBox typeCombo;
        private Label label3;
        private Label label1;
        private Button button1;
    }
}