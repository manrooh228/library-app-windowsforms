namespace Kursovoi
{
    partial class RegistrationWindow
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RegistrationWindow));
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            checkboxShowPassword = new CheckBox();
            label1 = new Label();
            regButton = new Button();
            passwordTextBox = new TextBox();
            usernameTextBox = new TextBox();
            textboxConfirmPassword = new TextBox();
            labelToLogin = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(pictureBox1);
            panel1.Location = new Point(-2, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(357, 100);
            panel1.TabIndex = 4;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.InitialImage = (Image)resources.GetObject("pictureBox1.InitialImage");
            pictureBox1.Location = new Point(45, -17);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(269, 142);
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // checkboxShowPassword
            // 
            checkboxShowPassword.AutoSize = true;
            checkboxShowPassword.Cursor = Cursors.Hand;
            checkboxShowPassword.FlatStyle = FlatStyle.Flat;
            checkboxShowPassword.Location = new Point(185, 289);
            checkboxShowPassword.Name = "checkboxShowPassword";
            checkboxShowPassword.Size = new Size(67, 19);
            checkboxShowPassword.TabIndex = 10;
            checkboxShowPassword.Text = "Көрсету";
            checkboxShowPassword.UseVisualStyleBackColor = true;
            checkboxShowPassword.CheckedChanged += checkboxShowPassword_CheckedChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point);
            label1.ForeColor = Color.DimGray;
            label1.Location = new Point(68, 114);
            label1.Name = "label1";
            label1.Size = new Size(209, 37);
            label1.TabIndex = 9;
            label1.Text = "REGISTRATION";
            // 
            // regButton
            // 
            regButton.BackColor = Color.Tomato;
            regButton.FlatAppearance.BorderSize = 0;
            regButton.FlatStyle = FlatStyle.Flat;
            regButton.ForeColor = SystemColors.ButtonHighlight;
            regButton.Location = new Point(95, 329);
            regButton.Name = "regButton";
            regButton.Size = new Size(170, 33);
            regButton.TabIndex = 8;
            regButton.Text = "registration";
            regButton.UseVisualStyleBackColor = false;
            regButton.Click += regButton_Click;
            // 
            // passwordTextBox
            // 
            passwordTextBox.BorderStyle = BorderStyle.None;
            passwordTextBox.Location = new Point(100, 227);
            passwordTextBox.Name = "passwordTextBox";
            passwordTextBox.PasswordChar = '*';
            passwordTextBox.PlaceholderText = "Құпиясөз";
            passwordTextBox.Size = new Size(152, 16);
            passwordTextBox.TabIndex = 7;
            // 
            // usernameTextBox
            // 
            usernameTextBox.BorderStyle = BorderStyle.None;
            usernameTextBox.ForeColor = SystemColors.ActiveCaptionText;
            usernameTextBox.Location = new Point(99, 184);
            usernameTextBox.Name = "usernameTextBox";
            usernameTextBox.PlaceholderText = "Паудаланушы";
            usernameTextBox.Size = new Size(152, 16);
            usernameTextBox.TabIndex = 6;
            // 
            // textboxConfirmPassword
            // 
            textboxConfirmPassword.BorderStyle = BorderStyle.None;
            textboxConfirmPassword.Location = new Point(100, 267);
            textboxConfirmPassword.Name = "textboxConfirmPassword";
            textboxConfirmPassword.PasswordChar = '*';
            textboxConfirmPassword.PlaceholderText = "Құпиясөзді тексеру";
            textboxConfirmPassword.Size = new Size(152, 16);
            textboxConfirmPassword.TabIndex = 7;
            // 
            // labelToLogin
            // 
            labelToLogin.AutoSize = true;
            labelToLogin.Cursor = Cursors.Hand;
            labelToLogin.ForeColor = SystemColors.ControlDarkDark;
            labelToLogin.Location = new Point(118, 384);
            labelToLogin.Name = "labelToLogin";
            labelToLogin.Size = new Size(121, 15);
            labelToLogin.TabIndex = 11;
            labelToLogin.Text = "Already have account";
            labelToLogin.Click += labelToLogin_Click;
            // 
            // RegistrationWindow
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(355, 450);
            Controls.Add(labelToLogin);
            Controls.Add(checkboxShowPassword);
            Controls.Add(label1);
            Controls.Add(regButton);
            Controls.Add(textboxConfirmPassword);
            Controls.Add(passwordTextBox);
            Controls.Add(usernameTextBox);
            Controls.Add(panel1);
            Name = "RegistrationWindow";
            Text = "Form1";
            Load += RegistrationWindow_Load;
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private PictureBox pictureBox1;
        private CheckBox checkboxShowPassword;
        private Label label1;
        private Button regButton;
        private TextBox passwordTextBox;
        private TextBox usernameTextBox;
        private TextBox textboxConfirmPassword;
        private Label labelToLogin;
    }
}