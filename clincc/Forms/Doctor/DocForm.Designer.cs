namespace clincc.Forms.Doctor
{
    partial class DocForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.Button btnHome;
        private System.Windows.Forms.Button btnAppointments;
        private System.Windows.Forms.Button btnLabReports;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Label lblUserName;
        private System.Windows.Forms.Panel contentPanel_doc;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnLabReports = new System.Windows.Forms.Button();
            this.btnAppointments = new System.Windows.Forms.Button();
            this.btnHome = new System.Windows.Forms.Button();
            this.lblRole = new System.Windows.Forms.Label();
            this.lblLogo = new System.Windows.Forms.Label();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblUserName = new System.Windows.Forms.Label();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.contentPanel_doc = new System.Windows.Forms.Panel();
            this.pnlSidebar.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(234, 242, 255);
            this.pnlSidebar.Controls.Add(this.btnLogout);
            this.pnlSidebar.Controls.Add(this.btnLabReports);
            this.pnlSidebar.Controls.Add(this.btnAppointments);
            this.pnlSidebar.Controls.Add(this.btnHome);
            this.pnlSidebar.Controls.Add(this.lblUserName);
            this.pnlSidebar.Controls.Add(this.lblRole);
            this.pnlSidebar.Controls.Add(this.lblLogo);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlSidebar.Location = new System.Drawing.Point(940, 0);
            this.pnlSidebar.Size = new System.Drawing.Size(250, 720);
            // 
            // lblLogo
            // 
            this.lblLogo.Font = new System.Drawing.Font("Tajawal", 14.5F, System.Drawing.FontStyle.Bold);
            this.lblLogo.ForeColor = System.Drawing.Color.FromArgb(30, 58, 138);
            this.lblLogo.Location = new System.Drawing.Point(10, 18);
            this.lblLogo.Size = new System.Drawing.Size(230, 34);
            this.lblLogo.Text = "مجمع العيادات";
            this.lblLogo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblRole
            // 
            this.lblRole.Font = new System.Drawing.Font("Tajawal", 9.5F);
            this.lblRole.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.lblRole.Location = new System.Drawing.Point(10, 52);
            this.lblRole.Size = new System.Drawing.Size(230, 22);
            this.lblRole.Text = "بوابة الطبيب والمختبر";
            this.lblRole.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblUserName (اسم الطبيب والعيادة والتاريخ أعلى السايد منيو)
            // 
            this.lblUserName.BackColor = System.Drawing.Color.FromArgb(219, 234, 254);
            this.lblUserName.Font = new System.Drawing.Font("Tajawal", 9F, System.Drawing.FontStyle.Bold);
            this.lblUserName.ForeColor = System.Drawing.Color.FromArgb(30, 58, 138);
            this.lblUserName.Location = new System.Drawing.Point(12, 82);
            this.lblUserName.Padding = new System.Windows.Forms.Padding(6);
            this.lblUserName.Size = new System.Drawing.Size(226, 74);
            this.lblUserName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnHome
            // 
            this.btnHome.BackColor = System.Drawing.Color.FromArgb(25, 118, 210);
            this.btnHome.FlatAppearance.BorderSize = 0;
            this.btnHome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHome.Font = new System.Drawing.Font("Tajawal", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnHome.ForeColor = System.Drawing.Color.White;
            this.btnHome.Location = new System.Drawing.Point(0, 174);
            this.btnHome.Padding = new System.Windows.Forms.Padding(12, 0, 20, 0);
            this.btnHome.Size = new System.Drawing.Size(250, 48);
            this.btnHome.Text = "الرئيسية";
            this.btnHome.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnHome.Click += new System.EventHandler(this.btnHome_Click);
            // 
            // btnAppointments
            // 
            this.btnAppointments.BackColor = System.Drawing.Color.FromArgb(13, 71, 161);
            this.btnAppointments.FlatAppearance.BorderSize = 0;
            this.btnAppointments.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAppointments.Font = new System.Drawing.Font("Tajawal", 10.5F);
            this.btnAppointments.ForeColor = System.Drawing.Color.White;
            this.btnAppointments.Location = new System.Drawing.Point(0, 228);
            this.btnAppointments.Padding = new System.Windows.Forms.Padding(12, 0, 20, 0);
            this.btnAppointments.Size = new System.Drawing.Size(250, 48);
            this.btnAppointments.Text = "مواعيد المرضى";
            this.btnAppointments.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnAppointments.Click += new System.EventHandler(this.btnAppointments_Click);
            // 
            // btnLabReports
            // 
            this.btnLabReports.BackColor = System.Drawing.Color.FromArgb(13, 71, 161);
            this.btnLabReports.FlatAppearance.BorderSize = 0;
            this.btnLabReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLabReports.Font = new System.Drawing.Font("Tajawal", 10.5F);
            this.btnLabReports.ForeColor = System.Drawing.Color.White;
            this.btnLabReports.Location = new System.Drawing.Point(0, 282);
            this.btnLabReports.Padding = new System.Windows.Forms.Padding(12, 0, 20, 0);
            this.btnLabReports.Size = new System.Drawing.Size(250, 48);
            this.btnLabReports.Text = "تقارير الفحوصات";
            this.btnLabReports.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnLabReports.Click += new System.EventHandler(this.btnLabReports_Click);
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
            this.btnLogout.Size = new System.Drawing.Size(218, 42);
            this.btnLogout.Text = "تسجيل الخروج";
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // pnlHeader (خلفية فاتحة بدون حدود سوداء)
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(248, 251, 255);
            this.pnlHeader.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.pnlHeader.Controls.Add(this.lblPageTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Size = new System.Drawing.Size(930, 56);
            // 
            // lblPageTitle
            // 
            this.lblPageTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPageTitle.Font = new System.Drawing.Font("Tajawal", 14F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblPageTitle.Padding = new System.Windows.Forms.Padding(16, 0, 20, 0);
            this.lblPageTitle.Text = "لوحة الطبيب";
            this.lblPageTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // contentPanel_doc
            // 
            this.contentPanel_doc.BackColor = System.Drawing.Color.FromArgb(244, 248, 253);
            this.contentPanel_doc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentPanel_doc.Location = new System.Drawing.Point(0, 64);
            this.contentPanel_doc.Padding = new System.Windows.Forms.Padding(0);
            this.contentPanel_doc.Size = new System.Drawing.Size(940, 656);
            // 
            // DocForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 247, 251);
            this.ClientSize = new System.Drawing.Size(1180, 720);
            this.Controls.Add(this.contentPanel_doc);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlSidebar);
            this.Font = new System.Drawing.Font("Tajawal", 9.5F);
            this.MinimumSize = new System.Drawing.Size(1024, 650);
            this.Name = "DocForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "واجهة الطبيب - نظام مجمع العيادات";
            this.Load += new System.EventHandler(this.DocForm_Load);
            this.pnlSidebar.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
