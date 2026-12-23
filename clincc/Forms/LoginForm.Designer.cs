namespace clincc.Forms
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlBrand;
        private System.Windows.Forms.Label lblBrandTitle;
        private System.Windows.Forms.Label lblBrandSubtitle;
        private System.Windows.Forms.Label lblBrandNote;
        private System.Windows.Forms.Panel pnlFormArea;
        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.CheckBox chkShowPassword;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Label lblQuickTitle;
        private System.Windows.Forms.Button btnQuickAdmin;
        private System.Windows.Forms.Button btnQuickDoctor;
        private System.Windows.Forms.Button btnQuickReception;
        private System.Windows.Forms.Label lblStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlBrand = new System.Windows.Forms.Panel();
            this.lblBrandNote = new System.Windows.Forms.Label();
            this.lblBrandSubtitle = new System.Windows.Forms.Label();
            this.lblBrandTitle = new System.Windows.Forms.Label();
            this.pnlFormArea = new System.Windows.Forms.Panel();
            this.pnlCard = new System.Windows.Forms.Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnQuickReception = new System.Windows.Forms.Button();
            this.btnQuickDoctor = new System.Windows.Forms.Button();
            this.btnQuickAdmin = new System.Windows.Forms.Button();
            this.lblQuickTitle = new System.Windows.Forms.Label();
            this.btnLogin = new System.Windows.Forms.Button();
            this.chkShowPassword = new System.Windows.Forms.CheckBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblUsername = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlBrand.SuspendLayout();
            this.pnlFormArea.SuspendLayout();
            this.pnlCard.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBrand
            // 
            this.pnlBrand.BackColor = System.Drawing.Color.FromArgb(234, 242, 255);
            this.pnlBrand.Controls.Add(this.lblBrandNote);
            this.pnlBrand.Controls.Add(this.lblBrandSubtitle);
            this.pnlBrand.Controls.Add(this.lblBrandTitle);
            this.pnlBrand.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlBrand.Location = new System.Drawing.Point(560, 0);
            this.pnlBrand.Name = "pnlBrand";
            this.pnlBrand.Padding = new System.Windows.Forms.Padding(30);
            this.pnlBrand.Size = new System.Drawing.Size(340, 560);
            this.pnlBrand.TabIndex = 0;
            // 
            // lblBrandTitle
            // 
            this.lblBrandTitle.Font = new System.Drawing.Font("Tajawal", 20F, System.Drawing.FontStyle.Bold);
            this.lblBrandTitle.ForeColor = System.Drawing.Color.FromArgb(30, 58, 138);
            this.lblBrandTitle.Location = new System.Drawing.Point(25, 165);
            this.lblBrandTitle.Name = "lblBrandTitle";
            this.lblBrandTitle.Size = new System.Drawing.Size(290, 55);
            this.lblBrandTitle.TabIndex = 0;
            this.lblBrandTitle.Text = "نظام مجمع العيادات";
            this.lblBrandTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblBrandSubtitle
            // 
            this.lblBrandSubtitle.Font = new System.Drawing.Font("Tajawal", 11F, System.Drawing.FontStyle.Regular);
            this.lblBrandSubtitle.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblBrandSubtitle.Location = new System.Drawing.Point(25, 230);
            this.lblBrandSubtitle.Name = "lblBrandSubtitle";
            this.lblBrandSubtitle.Size = new System.Drawing.Size(290, 70);
            this.lblBrandSubtitle.TabIndex = 1;
            this.lblBrandSubtitle.Text = "إدارة متكاملة للمواعيد، المرضى، التشخيص الطبي، وتقارير المختبر الخارجي";
            this.lblBrandSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblBrandNote
            // 
            this.lblBrandNote.Font = new System.Drawing.Font("Tajawal", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblBrandNote.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblBrandNote.Location = new System.Drawing.Point(25, 480);
            this.lblBrandNote.Name = "lblBrandNote";
            this.lblBrandNote.Size = new System.Drawing.Size(290, 45);
            this.lblBrandNote.TabIndex = 2;
            this.lblBrandNote.Text = "متصل بقاعدة بيانات SQL Server (ClinicDB)\r\nواجهة الإدارة • الطبيب • الاستقبال";
            this.lblBrandNote.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlFormArea
            // 
            this.pnlFormArea.BackColor = System.Drawing.Color.FromArgb(244, 247, 251);
            this.pnlFormArea.Controls.Add(this.pnlCard);
            this.pnlFormArea.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFormArea.Location = new System.Drawing.Point(0, 0);
            this.pnlFormArea.Name = "pnlFormArea";
            this.pnlFormArea.Size = new System.Drawing.Size(560, 560);
            this.pnlFormArea.TabIndex = 1;
            // 
            // pnlCard
            // 
            this.pnlCard.BackColor = System.Drawing.Color.White;
            this.pnlCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCard.Controls.Add(this.lblStatus);
            this.pnlCard.Controls.Add(this.btnQuickReception);
            this.pnlCard.Controls.Add(this.btnQuickDoctor);
            this.pnlCard.Controls.Add(this.btnQuickAdmin);
            this.pnlCard.Controls.Add(this.lblQuickTitle);
            this.pnlCard.Controls.Add(this.btnLogin);
            this.pnlCard.Controls.Add(this.chkShowPassword);
            this.pnlCard.Controls.Add(this.txtPassword);
            this.pnlCard.Controls.Add(this.lblPassword);
            this.pnlCard.Controls.Add(this.txtUsername);
            this.pnlCard.Controls.Add(this.lblUsername);
            this.pnlCard.Controls.Add(this.lblSubtitle);
            this.pnlCard.Controls.Add(this.lblTitle);
            this.pnlCard.Location = new System.Drawing.Point(65, 50);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Size = new System.Drawing.Size(430, 460);
            this.pnlCard.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Tajawal", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(38, 50, 56);
            this.lblTitle.Location = new System.Drawing.Point(35, 28);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(360, 38);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "تسجيل الدخول";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.Font = new System.Drawing.Font("Tajawal", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(96, 125, 139);
            this.lblSubtitle.Location = new System.Drawing.Point(35, 66);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(360, 26);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "أدخل بيانات حسابك للوصول إلى لوحة التحكم الخاصة بك";
            this.lblSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblUsername
            // 
            this.lblUsername.Font = new System.Drawing.Font("Tajawal", 10F, System.Drawing.FontStyle.Bold);
            this.lblUsername.ForeColor = System.Drawing.Color.FromArgb(38, 50, 56);
            this.lblUsername.Location = new System.Drawing.Point(35, 110);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(360, 24);
            this.lblUsername.TabIndex = 2;
            this.lblUsername.Text = "اسم المستخدم";
            this.lblUsername.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtUsername
            // 
            this.txtUsername.Font = new System.Drawing.Font("Tajawal", 11F, System.Drawing.FontStyle.Regular);
            this.txtUsername.Location = new System.Drawing.Point(35, 138);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(360, 32);
            this.txtUsername.TabIndex = 3;
            // 
            // lblPassword
            // 
            this.lblPassword.Font = new System.Drawing.Font("Tajawal", 10F, System.Drawing.FontStyle.Bold);
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(38, 50, 56);
            this.lblPassword.Location = new System.Drawing.Point(35, 184);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(360, 24);
            this.lblPassword.TabIndex = 4;
            this.lblPassword.Text = "كلمة المرور";
            this.lblPassword.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtPassword
            // 
            this.txtPassword.Font = new System.Drawing.Font("Tajawal", 11F, System.Drawing.FontStyle.Regular);
            this.txtPassword.Location = new System.Drawing.Point(35, 212);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(360, 32);
            this.txtPassword.TabIndex = 5;
            this.txtPassword.UseSystemPasswordChar = true;
            // 
            // chkShowPassword
            // 
            this.chkShowPassword.Font = new System.Drawing.Font("Tajawal", 9F, System.Drawing.FontStyle.Regular);
            this.chkShowPassword.ForeColor = System.Drawing.Color.FromArgb(96, 125, 139);
            this.chkShowPassword.Location = new System.Drawing.Point(255, 250);
            this.chkShowPassword.Name = "chkShowPassword";
            this.chkShowPassword.Size = new System.Drawing.Size(140, 24);
            this.chkShowPassword.TabIndex = 6;
            this.chkShowPassword.Text = "إظهار كلمة المرور";
            this.chkShowPassword.UseVisualStyleBackColor = true;
            this.chkShowPassword.CheckedChanged += new System.EventHandler(this.chkShowPassword_CheckedChanged);
            // 
            // btnLogin
            // 
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(25, 118, 210);
            this.btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.Font = new System.Drawing.Font("Tajawal", 11F, System.Drawing.FontStyle.Bold);
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.Location = new System.Drawing.Point(35, 286);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(360, 42);
            this.btnLogin.TabIndex = 7;
            this.btnLogin.Text = "دخول";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // lblQuickTitle
            // 
            this.lblQuickTitle.Font = new System.Drawing.Font("Tajawal", 9F, System.Drawing.FontStyle.Bold);
            this.lblQuickTitle.ForeColor = System.Drawing.Color.FromArgb(96, 125, 139);
            this.lblQuickTitle.Location = new System.Drawing.Point(35, 346);
            this.lblQuickTitle.Name = "lblQuickTitle";
            this.lblQuickTitle.Size = new System.Drawing.Size(360, 22);
            this.lblQuickTitle.TabIndex = 8;
            this.lblQuickTitle.Text = "دخول سريع بالحسابات التجريبية (كلمة المرور: 1234):";
            this.lblQuickTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnQuickAdmin
            // 
            this.btnQuickAdmin.BackColor = System.Drawing.Color.FromArgb(227, 242, 253);
            this.btnQuickAdmin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnQuickAdmin.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(25, 118, 210);
            this.btnQuickAdmin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuickAdmin.Font = new System.Drawing.Font("Tajawal", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnQuickAdmin.ForeColor = System.Drawing.Color.FromArgb(13, 71, 161);
            this.btnQuickAdmin.Location = new System.Drawing.Point(281, 376);
            this.btnQuickAdmin.Name = "btnQuickAdmin";
            this.btnQuickAdmin.Size = new System.Drawing.Size(114, 34);
            this.btnQuickAdmin.TabIndex = 9;
            this.btnQuickAdmin.Text = "المدير";
            this.btnQuickAdmin.UseVisualStyleBackColor = false;
            this.btnQuickAdmin.Click += new System.EventHandler(this.btnQuickAdmin_Click);
            // 
            // btnQuickDoctor
            // 
            this.btnQuickDoctor.BackColor = System.Drawing.Color.FromArgb(227, 242, 253);
            this.btnQuickDoctor.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnQuickDoctor.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(25, 118, 210);
            this.btnQuickDoctor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuickDoctor.Font = new System.Drawing.Font("Tajawal", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnQuickDoctor.ForeColor = System.Drawing.Color.FromArgb(13, 71, 161);
            this.btnQuickDoctor.Location = new System.Drawing.Point(158, 376);
            this.btnQuickDoctor.Name = "btnQuickDoctor";
            this.btnQuickDoctor.Size = new System.Drawing.Size(114, 34);
            this.btnQuickDoctor.TabIndex = 10;
            this.btnQuickDoctor.Text = "الطبيب";
            this.btnQuickDoctor.UseVisualStyleBackColor = false;
            this.btnQuickDoctor.Click += new System.EventHandler(this.btnQuickDoctor_Click);
            // 
            // btnQuickReception
            // 
            this.btnQuickReception.BackColor = System.Drawing.Color.FromArgb(227, 242, 253);
            this.btnQuickReception.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnQuickReception.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(25, 118, 210);
            this.btnQuickReception.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuickReception.Font = new System.Drawing.Font("Tajawal", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnQuickReception.ForeColor = System.Drawing.Color.FromArgb(13, 71, 161);
            this.btnQuickReception.Location = new System.Drawing.Point(35, 376);
            this.btnQuickReception.Name = "btnQuickReception";
            this.btnQuickReception.Size = new System.Drawing.Size(114, 34);
            this.btnQuickReception.TabIndex = 11;
            this.btnQuickReception.Text = "الاستقبال";
            this.btnQuickReception.UseVisualStyleBackColor = false;
            this.btnQuickReception.Click += new System.EventHandler(this.btnQuickReception_Click);
            // 
            // lblStatus
            // 
            this.lblStatus.Font = new System.Drawing.Font("Tajawal", 9F, System.Drawing.FontStyle.Regular);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(198, 40, 40);
            this.lblStatus.Location = new System.Drawing.Point(35, 420);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(360, 26);
            this.lblStatus.TabIndex = 12;
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // LoginForm
            // 
            this.AcceptButton = this.btnLogin;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 247, 251);
            this.ClientSize = new System.Drawing.Size(900, 560);
            this.Controls.Add(this.pnlFormArea);
            this.Controls.Add(this.pnlBrand);
            this.Font = new System.Drawing.Font("Tajawal", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "LoginForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "تسجيل الدخول - نظام مجمع العيادات";
            this.pnlBrand.ResumeLayout(false);
            this.pnlFormArea.ResumeLayout(false);
            this.pnlCard.ResumeLayout(false);
            this.pnlCard.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
