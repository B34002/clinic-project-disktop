namespace clincc.Forms.Manager
{
    partial class EmployeesForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlFormCard;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.ComboBox cmbRole;
        private System.Windows.Forms.Label lblJobTitle;
        private System.Windows.Forms.TextBox txtJobTitle;
        private System.Windows.Forms.Label lblClinic;
        private System.Windows.Forms.ComboBox cmbClinic;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Panel pnlTableCard;
        private System.Windows.Forms.DataGridView dgvEmployees;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlFormCard = new System.Windows.Forms.Panel();
            this.btnAdd = new System.Windows.Forms.Button();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.cmbClinic = new System.Windows.Forms.ComboBox();
            this.lblClinic = new System.Windows.Forms.Label();
            this.txtJobTitle = new System.Windows.Forms.TextBox();
            this.lblJobTitle = new System.Windows.Forms.Label();
            this.cmbRole = new System.Windows.Forms.ComboBox();
            this.lblRole = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblUsername = new System.Windows.Forms.Label();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.lblFullName = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlTableCard = new System.Windows.Forms.Panel();
            this.dgvEmployees = new System.Windows.Forms.DataGridView();
            this.pnlFormCard.SuspendLayout();
            this.pnlTableCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmployees)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlFormCard
            // 
            this.pnlFormCard.BackColor = System.Drawing.Color.White;
            this.pnlFormCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlFormCard.Controls.Add(this.btnAdd);
            this.pnlFormCard.Controls.Add(this.txtEmail);
            this.pnlFormCard.Controls.Add(this.lblEmail);
            this.pnlFormCard.Controls.Add(this.txtPhone);
            this.pnlFormCard.Controls.Add(this.lblPhone);
            this.pnlFormCard.Controls.Add(this.cmbClinic);
            this.pnlFormCard.Controls.Add(this.lblClinic);
            this.pnlFormCard.Controls.Add(this.txtJobTitle);
            this.pnlFormCard.Controls.Add(this.lblJobTitle);
            this.pnlFormCard.Controls.Add(this.cmbRole);
            this.pnlFormCard.Controls.Add(this.lblRole);
            this.pnlFormCard.Controls.Add(this.txtPassword);
            this.pnlFormCard.Controls.Add(this.lblPassword);
            this.pnlFormCard.Controls.Add(this.txtUsername);
            this.pnlFormCard.Controls.Add(this.lblUsername);
            this.pnlFormCard.Controls.Add(this.txtFullName);
            this.pnlFormCard.Controls.Add(this.lblFullName);
            this.pnlFormCard.Controls.Add(this.lblTitle);
            this.pnlFormCard.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFormCard.Size = new System.Drawing.Size(908, 206);
            // 
            // Title
            // 
            this.lblTitle.Font = new System.Drawing.Font("Tajawal", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(38, 50, 56);
            this.lblTitle.Location = new System.Drawing.Point(620, 12);
            this.lblTitle.Size = new System.Drawing.Size(270, 28);
            this.lblTitle.Text = "إضافة موظف / طبيب جديد";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // Row 1
            // 
            this.lblFullName.Font = new System.Drawing.Font("Tajawal", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblFullName.Location = new System.Drawing.Point(660, 48);
            this.lblFullName.Size = new System.Drawing.Size(230, 22);
            this.lblFullName.Text = "الاسم الكامل *";
            this.lblFullName.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtFullName.Font = new System.Drawing.Font("Tajawal", 10F);
            this.txtFullName.Location = new System.Drawing.Point(660, 72);
            this.txtFullName.Size = new System.Drawing.Size(230, 30);

            this.lblUsername.Font = new System.Drawing.Font("Tajawal", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblUsername.Location = new System.Drawing.Point(450, 48);
            this.lblUsername.Size = new System.Drawing.Size(190, 22);
            this.lblUsername.Text = "اسم المستخدم *";
            this.lblUsername.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtUsername.Font = new System.Drawing.Font("Tajawal", 10F);
            this.txtUsername.Location = new System.Drawing.Point(450, 72);
            this.txtUsername.Size = new System.Drawing.Size(190, 30);

            this.lblPassword.Font = new System.Drawing.Font("Tajawal", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPassword.Location = new System.Drawing.Point(240, 48);
            this.lblPassword.Size = new System.Drawing.Size(190, 22);
            this.lblPassword.Text = "كلمة المرور *";
            this.lblPassword.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtPassword.Font = new System.Drawing.Font("Tajawal", 10F);
            this.txtPassword.Location = new System.Drawing.Point(240, 72);
            this.txtPassword.Size = new System.Drawing.Size(190, 30);
            this.txtPassword.UseSystemPasswordChar = true;

            this.lblRole.Font = new System.Drawing.Font("Tajawal", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblRole.Location = new System.Drawing.Point(16, 48);
            this.lblRole.Size = new System.Drawing.Size(204, 22);
            this.lblRole.Text = "الدور الوظيفي *";
            this.lblRole.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRole.Font = new System.Drawing.Font("Tajawal", 10F);
            this.cmbRole.Items.AddRange(new object[] { "طبيب", "استقبال", "مدير" });
            this.cmbRole.Location = new System.Drawing.Point(16, 72);
            this.cmbRole.Size = new System.Drawing.Size(204, 30);
            // 
            // Row 2
            // 
            this.lblJobTitle.Font = new System.Drawing.Font("Tajawal", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblJobTitle.Location = new System.Drawing.Point(660, 114);
            this.lblJobTitle.Size = new System.Drawing.Size(230, 22);
            this.lblJobTitle.Text = "المسمى الوظيفي";
            this.lblJobTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtJobTitle.Font = new System.Drawing.Font("Tajawal", 10F);
            this.txtJobTitle.Location = new System.Drawing.Point(660, 138);
            this.txtJobTitle.Size = new System.Drawing.Size(230, 30);

            this.lblClinic.Font = new System.Drawing.Font("Tajawal", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblClinic.Location = new System.Drawing.Point(450, 114);
            this.lblClinic.Size = new System.Drawing.Size(190, 22);
            this.lblClinic.Text = "العيادة (للأطباء)";
            this.lblClinic.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.cmbClinic.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbClinic.Font = new System.Drawing.Font("Tajawal", 10F);
            this.cmbClinic.Location = new System.Drawing.Point(450, 138);
            this.cmbClinic.Size = new System.Drawing.Size(190, 30);

            this.lblPhone.Font = new System.Drawing.Font("Tajawal", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPhone.Location = new System.Drawing.Point(240, 114);
            this.lblPhone.Size = new System.Drawing.Size(190, 22);
            this.lblPhone.Text = "رقم الهاتف";
            this.lblPhone.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtPhone.Font = new System.Drawing.Font("Tajawal", 10F);
            this.txtPhone.Location = new System.Drawing.Point(240, 138);
            this.txtPhone.Size = new System.Drawing.Size(190, 30);

            this.lblEmail.Font = new System.Drawing.Font("Tajawal", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblEmail.Location = new System.Drawing.Point(16, 114);
            this.lblEmail.Size = new System.Drawing.Size(204, 22);
            this.lblEmail.Text = "البريد الإلكتروني";
            this.lblEmail.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtEmail.Font = new System.Drawing.Font("Tajawal", 10F);
            this.txtEmail.Location = new System.Drawing.Point(16, 138);
            this.txtEmail.Size = new System.Drawing.Size(204, 30);

            this.btnAdd.Location = new System.Drawing.Point(16, 168);
            this.btnAdd.Size = new System.Drawing.Size(204, 30);
            this.btnAdd.Text = "+ إضافة الموظف";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // pnlTableCard
            // 
            this.pnlTableCard.BackColor = System.Drawing.Color.White;
            this.pnlTableCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTableCard.Controls.Add(this.dgvEmployees);
            this.pnlTableCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTableCard.Location = new System.Drawing.Point(0, 206);
            this.pnlTableCard.Padding = new System.Windows.Forms.Padding(16);
            this.pnlTableCard.Size = new System.Drawing.Size(908, 418);
            this.dgvEmployees.Dock = System.Windows.Forms.DockStyle.Fill;
            // 
            // EmployeesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 247, 251);
            this.ClientSize = new System.Drawing.Size(908, 624);
            this.Controls.Add(this.pnlTableCard);
            this.Controls.Add(this.pnlFormCard);
            this.Font = new System.Drawing.Font("Tajawal", 9.5F);
            this.Name = "EmployeesForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Load += new System.EventHandler(this.EmployeesForm_Load);
            this.pnlFormCard.ResumeLayout(false);
            this.pnlFormCard.PerformLayout();
            this.pnlTableCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmployees)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
