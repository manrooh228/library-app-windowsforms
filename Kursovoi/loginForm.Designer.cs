namespace Kursovoi
{
    partial class loginForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(loginForm));
            usernameTextBox = new TextBox();
            passwordTextBox = new TextBox();
            loginButton = new Button();
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            checkboxShowPassword = new CheckBox();
            labelToRegister = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // usernameTextBox
            // 
            usernameTextBox.BorderStyle = BorderStyle.None;
            usernameTextBox.ForeColor = SystemColors.ActiveCaptionText;
            usernameTextBox.Location = new Point(99, 176);
            usernameTextBox.Name = "usernameTextBox";
            usernameTextBox.PlaceholderText = "Пайдаланушы";
            usernameTextBox.Size = new Size(152, 16);
            usernameTextBox.TabIndex = 0;
            // 
            // passwordTextBox
            // 
            passwordTextBox.BorderStyle = BorderStyle.None;
            passwordTextBox.Location = new Point(100, 219);
            passwordTextBox.Name = "passwordTextBox";
            passwordTextBox.PasswordChar = '*';
            passwordTextBox.PlaceholderText = "Құпия сөз";
            passwordTextBox.Size = new Size(152, 16);
            passwordTextBox.TabIndex = 1;
            // 
            // loginButton
            // 
            loginButton.BackColor = Color.Tomato;
            loginButton.FlatAppearance.BorderSize = 0;
            loginButton.FlatStyle = FlatStyle.Flat;
            loginButton.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            loginButton.ForeColor = SystemColors.ButtonHighlight;
            loginButton.Location = new Point(92, 288);
            loginButton.Name = "loginButton";
            loginButton.Size = new Size(170, 33);
            loginButton.TabIndex = 2;
            loginButton.Text = "Кіру";
            loginButton.UseVisualStyleBackColor = false;
            loginButton.Click += loginButton_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(pictureBox1);
            panel1.Location = new Point(-2, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(357, 100);
            panel1.TabIndex = 3;
            panel1.Paint += panel1_Paint;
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
            pictureBox1.Click += pictureBox1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point);
            label1.ForeColor = Color.DimGray;
            label1.Location = new Point(130, 114);
            label1.Name = "label1";
            label1.Size = new Size(99, 37);
            label1.TabIndex = 4;
            label1.Text = "LOGIN";
            // 
            // checkboxShowPassword
            // 
            checkboxShowPassword.AutoSize = true;
            checkboxShowPassword.Cursor = Cursors.Hand;
            checkboxShowPassword.FlatStyle = FlatStyle.Flat;
            checkboxShowPassword.Location = new Point(184, 241);
            checkboxShowPassword.Name = "checkboxShowPassword";
            checkboxShowPassword.Size = new Size(67, 19);
            checkboxShowPassword.TabIndex = 5;
            checkboxShowPassword.Text = "Көрсету";
            checkboxShowPassword.UseVisualStyleBackColor = true;
            checkboxShowPassword.CheckedChanged += checkboxShowPassword_CheckedChanged;
            // 
            // labelToRegister
            // 
            labelToRegister.AutoSize = true;
            labelToRegister.Cursor = Cursors.Hand;
            labelToRegister.ForeColor = SystemColors.ControlDarkDark;
            labelToRegister.Location = new Point(116, 346);
            labelToRegister.Name = "labelToRegister";
            labelToRegister.Size = new Size(113, 15);
            labelToRegister.TabIndex = 6;
            labelToRegister.Text = "Менде аккаунт жоқ";
            labelToRegister.Click += labelToRegister_Click;
            // 
            // loginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(355, 450);
            Controls.Add(labelToRegister);
            Controls.Add(checkboxShowPassword);
            Controls.Add(label1);
            Controls.Add(panel1);
            Controls.Add(loginButton);
            Controls.Add(passwordTextBox);
            Controls.Add(usernameTextBox);
            Name = "loginForm";
            Text = "Кітапхана";
            Load += loginForm_Load;
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox usernameTextBox;
        private TextBox passwordTextBox;
        private Button loginButton;
        private Panel panel1;
        private PictureBox pictureBox1;
        private Label label1;
        private CheckBox checkboxShowPassword;
        private Label labelToRegister;
    }
}