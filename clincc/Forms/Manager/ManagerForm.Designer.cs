namespace clincc.Forms.Manager
{
    partial class ManagerForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.Button btnClinics;
        private System.Windows.Forms.Button btnEmployees;
        private System.Windows.Forms.Button btnLeaves;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Label lblUserName;
        private System.Windows.Forms.Panel pnlContent;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnLeaves = new System.Windows.Forms.Button();
            this.btnEmployees = new System.Windows.Forms.Button();
            this.btnClinics = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.lblRole = new System.Windows.Forms.Label();
            this.lblLogo = new System.Windows.Forms.Label();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblUserName = new System.Windows.Forms.Label();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.pnlSidebar.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(234, 242, 255);
            this.pnlSidebar.Controls.Add(this.btnLogout);
            this.pnlSidebar.Controls.Add(this.btnLeaves);
            this.pnlSidebar.Controls.Add(this.btnEmployees);
            this.pnlSidebar.Controls.Add(this.btnClinics);
            this.pnlSidebar.Controls.Add(this.btnReports);
            this.pnlSidebar.Controls.Add(this.lblRole);
            this.pnlSidebar.Controls.Add(this.lblLogo);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlSidebar.Location = new System.Drawing.Point(940, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(240, 720);
            // 
            // lblLogo
            // 
            this.lblLogo.Font = new System.Drawing.Font("Tajawal", 14.5F, System.Drawing.FontStyle.Bold);
            this.lblLogo.ForeColor = System.Drawing.Color.FromArgb(30, 58, 138);
            this.lblLogo.Location = new System.Drawing.Point(10, 24);
            this.lblLogo.Size = new System.Drawing.Size(220, 36);
            this.lblLogo.Text = "مجمع العيادات";
            this.lblLogo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblRole
            // 
            this.lblRole.Font = new System.Drawing.Font("Tajawal", 9.5F);
            this.lblRole.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.lblRole.Location = new System.Drawing.Point(10, 60);
            this.lblRole.Size = new System.Drawing.Size(220, 26);
            this.lblRole.Text = "بوابة الإدارة والتقارير";
            this.lblRole.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnReports
            // 
            this.btnReports.BackColor = System.Drawing.Color.FromArgb(25, 118, 210);
            this.btnReports.FlatAppearance.BorderSize = 0;
            this.btnReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReports.Font = new System.Drawing.Font("Tajawal", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnReports.ForeColor = System.Drawing.Color.White;
            this.btnReports.Location = new System.Drawing.Point(0, 120);
            this.btnReports.Padding = new System.Windows.Forms.Padding(12, 0, 20, 0);
            this.btnReports.Size = new System.Drawing.Size(240, 48);
            this.btnReports.Text = "التقارير والإحصائيات";
            this.btnReports.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnReports.Click += new System.EventHandler(this.btnReports_Click);
            // 
            // btnClinics
            // 
            this.btnClinics.BackColor = System.Drawing.Color.FromArgb(13, 71, 161);
            this.btnClinics.FlatAppearance.BorderSize = 0;
            this.btnClinics.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClinics.Font = new System.Drawing.Font("Tajawal", 10.5F);
            this.btnClinics.ForeColor = System.Drawing.Color.White;
            this.btnClinics.Location = new System.Drawing.Point(0, 174);
            this.btnClinics.Padding = new System.Windows.Forms.Padding(12, 0, 20, 0);
            this.btnClinics.Size = new System.Drawing.Size(240, 48);
            this.btnClinics.Text = "إدارة العيادات";
            this.btnClinics.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnClinics.Click += new System.EventHandler(this.btnClinics_Click);
            // 
            // btnEmployees
            // 
            this.btnEmployees.BackColor = System.Drawing.Color.FromArgb(13, 71, 161);
            this.btnEmployees.FlatAppearance.BorderSize = 0;
            this.btnEmployees.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEmployees.Font = new System.Drawing.Font("Tajawal", 10.5F);
            this.btnEmployees.ForeColor = System.Drawing.Color.White;
            this.btnEmployees.Location = new System.Drawing.Point(0, 228);
            this.btnEmployees.Padding = new System.Windows.Forms.Padding(12, 0, 20, 0);
            this.btnEmployees.Size = new System.Drawing.Size(240, 48);
            this.btnEmployees.Text = "الموارد البشرية";
            this.btnEmployees.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnEmployees.Click += new System.EventHandler(this.btnEmployees_Click);
            // 
            // btnLeaves
            // 
            this.btnLeaves.BackColor = System.Drawing.Color.FromArgb(13, 71, 161);
            this.btnLeaves.FlatAppearance.BorderSize = 0;
            this.btnLeaves.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLeaves.Font = new System.Drawing.Font("Tajawal", 10.5F);
            this.btnLeaves.ForeColor = System.Drawing.Color.White;
            this.btnLeaves.Location = new System.Drawing.Point(0, 282);
            this.btnLeaves.Padding = new System.Windows.Forms.Padding(12, 0, 20, 0);
            this.btnLeaves.Size = new System.Drawing.Size(240, 48);
            this.btnLeaves.Text = "طلبات الإجازة";
            this.btnLeaves.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnLeaves.Click += new System.EventHandler(this.btnLeaves_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(21, 101, 192);
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Tajawal", 10F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(16, 650);
            this.btnLogout.Size = new System.Drawing.Size(208, 42);
            this.btnLogout.Text = "تسجيل الخروج";
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // pnlHeader (خلفية فاتحة بدون حدود سوداء)
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(248, 251, 255);
            this.pnlHeader.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.pnlHeader.Controls.Add(this.lblUserName);
            this.pnlHeader.Controls.Add(this.lblPageTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Size = new System.Drawing.Size(940, 64);
            // 
            // lblPageTitle
            // 
            this.lblPageTitle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPageTitle.Font = new System.Drawing.Font("Tajawal", 14F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(38, 50, 56);
            this.lblPageTitle.Location = new System.Drawing.Point(560, 14);
            this.lblPageTitle.Size = new System.Drawing.Size(355, 36);
            this.lblPageTitle.Text = "لوحة المدير";
            this.lblPageTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblUserName
            // 
            this.lblUserName.Font = new System.Drawing.Font("Tajawal", 10F);
            this.lblUserName.ForeColor = System.Drawing.Color.FromArgb(96, 125, 139);
            this.lblUserName.Location = new System.Drawing.Point(20, 18);
            this.lblUserName.Size = new System.Drawing.Size(380, 28);
            this.lblUserName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(244, 247, 251);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(0, 64);
            this.pnlContent.Padding = new System.Windows.Forms.Padding(16);
            this.pnlContent.Size = new System.Drawing.Size(940, 656);
            // 
            // ManagerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 247, 251);
            this.ClientSize = new System.Drawing.Size(1180, 720);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlSidebar);
            this.Font = new System.Drawing.Font("Tajawal", 9.5F);
            this.MinimumSize = new System.Drawing.Size(1024, 650);
            this.Name = "ManagerForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "واجهة المدير - نظام مجمع العيادات";
            this.Load += new System.EventHandler(this.ManagerForm_Load);
            this.pnlSidebar.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
