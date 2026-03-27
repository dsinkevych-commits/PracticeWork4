namespace PracticeWork4
{
    partial class Form1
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            btnRegister = new Button();
            txtResult = new TextBox();
            txtLogin = new TextBox();
            txtPassword = new TextBox();
            txtConfirmPassword = new TextBox();
            txtEmailUser = new TextBox();
            label5 = new Label();
            cmbEmailServer = new ComboBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 12);
            label1.Name = "label1";
            label1.Size = new Size(37, 15);
            label1.TabIndex = 0;
            label1.Text = "Login";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 78);
            label2.Name = "label2";
            label2.Size = new Size(57, 15);
            label2.TabIndex = 1;
            label2.Text = "Password";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(13, 135);
            label3.Name = "label3";
            label3.Size = new Size(104, 15);
            label3.TabIndex = 2;
            label3.Text = "Confirm Password";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 186);
            label4.Name = "label4";
            label4.Size = new Size(36, 15);
            label4.TabIndex = 3;
            label4.Text = "eMail";
            // 
            // btnRegister
            // 
            btnRegister.Location = new Point(9, 247);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(109, 23);
            btnRegister.TabIndex = 4;
            btnRegister.Text = "Зареєструватися";
            btnRegister.UseVisualStyleBackColor = true;
            btnRegister.Click += btnRegister_Click;
            // 
            // txtResult
            // 
            txtResult.Location = new Point(12, 291);
            txtResult.Multiline = true;
            txtResult.Name = "txtResult";
            txtResult.Size = new Size(244, 110);
            txtResult.TabIndex = 5;
            // 
            // txtLogin
            // 
            txtLogin.Location = new Point(8, 30);
            txtLogin.Name = "txtLogin";
            txtLogin.Size = new Size(247, 23);
            txtLogin.TabIndex = 6;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(8, 96);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(247, 23);
            txtPassword.TabIndex = 7;
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.Location = new Point(8, 160);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.Size = new Size(247, 23);
            txtConfirmPassword.TabIndex = 8;
            // 
            // txtEmailUser
            // 
            txtEmailUser.Location = new Point(9, 204);
            txtEmailUser.Name = "txtEmailUser";
            txtEmailUser.Size = new Size(137, 23);
            txtEmailUser.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(152, 207);
            label5.Name = "label5";
            label5.Size = new Size(18, 15);
            label5.TabIndex = 10;
            label5.Text = "@";
            // 
            // cmbEmailServer
            // 
            cmbEmailServer.FormattingEnabled = true;
            cmbEmailServer.Items.AddRange(new object[] { "gamil.com", "ukr.net" });
            cmbEmailServer.Location = new Point(176, 204);
            cmbEmailServer.Name = "cmbEmailServer";
            cmbEmailServer.Size = new Size(121, 23);
            cmbEmailServer.TabIndex = 11;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(cmbEmailServer);
            Controls.Add(label5);
            Controls.Add(txtEmailUser);
            Controls.Add(txtConfirmPassword);
            Controls.Add(txtPassword);
            Controls.Add(txtLogin);
            Controls.Add(txtResult);
            Controls.Add(btnRegister);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button btnRegister;
        private TextBox txtResult;
        private TextBox txtLogin;
        private TextBox txtPassword;
        private TextBox txtConfirmPassword;
        private TextBox txtEmailUser;
        private Label label5;
        private ComboBox cmbEmailServer;
    }
}
