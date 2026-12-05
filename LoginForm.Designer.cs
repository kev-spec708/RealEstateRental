namespace RealEstateRental
{
    partial class LoginForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
            pnl_left = new Panel();
            pic_logo = new PictureBox();
            lbl_appName = new Label();
            lbl_title = new Label();
            lbl_username = new Label();
            tb_username = new TextBox();
            lbl_password = new Label();
            tb_password = new TextBox();
            cb_showPassword = new CheckBox();
            btn_login = new Button();
            btn_exit = new Button();
            pnl_left.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pic_logo).BeginInit();
            SuspendLayout();
            // 
            // pnl_left
            // 
            pnl_left.BackColor = Color.FromArgb(0, 82, 147);
            pnl_left.Controls.Add(lbl_appName);
            pnl_left.Controls.Add(pic_logo);
            pnl_left.Dock = DockStyle.Left;
            pnl_left.Location = new Point(0, 0);
            pnl_left.Name = "pnl_left";
            pnl_left.Size = new Size(200, 381);
            pnl_left.TabIndex = 0;
            // 
            // pic_logo
            // 
            pic_logo.Image = (Image)resources.GetObject("pic_logo.Image");
            pic_logo.Location = new Point(-3, 0);
            pic_logo.Name = "pic_logo";
            pic_logo.Size = new Size(200, 200);
            pic_logo.SizeMode = PictureBoxSizeMode.Zoom;
            pic_logo.TabIndex = 1;
            pic_logo.TabStop = false;
            // 
            // lbl_appName
            // 
            lbl_appName.AutoSize = true;
            lbl_appName.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_appName.ForeColor = SystemColors.ControlLight;
            lbl_appName.Location = new Point(12, 203);
            lbl_appName.Name = "lbl_appName";
            lbl_appName.Size = new Size(167, 25);
            lbl_appName.TabIndex = 1;
            lbl_appName.Text = "Real Estate Rental";
            // 
            // lbl_title
            // 
            lbl_title.AutoSize = true;
            lbl_title.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_title.ForeColor = Color.FromArgb(0, 82, 147);
            lbl_title.Location = new Point(316, 57);
            lbl_title.Name = "lbl_title";
            lbl_title.Size = new Size(179, 32);
            lbl_title.TabIndex = 1;
            lbl_title.Text = "Welcome Back";
            // 
            // lbl_username
            // 
            lbl_username.AutoSize = true;
            lbl_username.Font = new Font("Segoe UI", 10F);
            lbl_username.Location = new Point(241, 106);
            lbl_username.Name = "lbl_username";
            lbl_username.Size = new Size(71, 19);
            lbl_username.TabIndex = 2;
            lbl_username.Text = "Username";
            // 
            // tb_username
            // 
            tb_username.Font = new Font("Segoe UI", 10F);
            tb_username.Location = new Point(318, 106);
            tb_username.Name = "tb_username";
            tb_username.Size = new Size(249, 25);
            tb_username.TabIndex = 3;
            // 
            // lbl_password
            // 
            lbl_password.AutoSize = true;
            lbl_password.Font = new Font("Segoe UI", 10F);
            lbl_password.Location = new Point(245, 170);
            lbl_password.Name = "lbl_password";
            lbl_password.Size = new Size(67, 19);
            lbl_password.TabIndex = 4;
            lbl_password.Text = "Password";
            // 
            // tb_password
            // 
            tb_password.Font = new Font("Segoe UI", 10F);
            tb_password.Location = new Point(318, 164);
            tb_password.Name = "tb_password";
            tb_password.Size = new Size(249, 25);
            tb_password.TabIndex = 3;
            tb_password.UseSystemPasswordChar = true;
            // 
            // cb_showPassword
            // 
            cb_showPassword.AutoSize = true;
            cb_showPassword.Location = new Point(573, 168);
            cb_showPassword.Name = "cb_showPassword";
            cb_showPassword.Size = new Size(108, 19);
            cb_showPassword.TabIndex = 5;
            cb_showPassword.Text = "Show Password";
            cb_showPassword.UseVisualStyleBackColor = true;
            // 
            // btn_login
            // 
            btn_login.BackColor = Color.FromArgb(0, 82, 147);
            btn_login.FlatStyle = FlatStyle.Flat;
            btn_login.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_login.ForeColor = SystemColors.ControlLightLight;
            btn_login.Location = new Point(296, 267);
            btn_login.Name = "btn_login";
            btn_login.Size = new Size(300, 40);
            btn_login.TabIndex = 6;
            btn_login.Text = "Login";
            btn_login.UseVisualStyleBackColor = false;
            btn_login.Click += this.btn_login_Click;
            // 
            // btn_exit
            // 
            btn_exit.FlatStyle = FlatStyle.Flat;
            btn_exit.Location = new Point(296, 334);
            btn_exit.Name = "btn_exit";
            btn_exit.Size = new Size(300, 35);
            btn_exit.TabIndex = 7;
            btn_exit.Text = "Exit";
            btn_exit.UseVisualStyleBackColor = true;
            // 
            // LoginForm
            // 
            AcceptButton = btn_login;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(684, 381);
            Controls.Add(btn_exit);
            Controls.Add(btn_login);
            Controls.Add(cb_showPassword);
            Controls.Add(lbl_password);
            Controls.Add(tb_password);
            Controls.Add(tb_username);
            Controls.Add(lbl_username);
            Controls.Add(lbl_title);
            Controls.Add(pnl_left);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Real Estate Rental - Login";
            Load += this.LoginForm_Load;
            pnl_left.ResumeLayout(false);
            pnl_left.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pic_logo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnl_left;
        private PictureBox pic_logo;
        private Label lbl_appName;
        private Label lbl_title;
        private Label lbl_username;
        private TextBox tb_username;
        private Label lbl_password;
        private TextBox tb_password;
        private CheckBox cb_showPassword;
        private Button btn_login;
        private Button btn_exit;
    }
}
