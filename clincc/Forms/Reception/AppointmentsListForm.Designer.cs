namespace clincc.Forms.Reception
{
    partial class AppointmentsListForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlFilterCard;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.CheckBox chkUseDate;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label lblDoctor;
        private System.Windows.Forms.ComboBox cmbDoctor;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnCancelAppointment;
        private System.Windows.Forms.Panel pnlTableCard;
        private System.Windows.Forms.DataGridView dgvAppointments;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlFilterCard = new System.Windows.Forms.Panel();
            this.btnCancelAppointment = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cmbDoctor = new System.Windows.Forms.ComboBox();
            this.lblDoctor = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.chkUseDate = new System.Windows.Forms.CheckBox();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.pnlTableCard = new System.Windows.Forms.Panel();
            this.dgvAppointments = new System.Windows.Forms.DataGridView();
            this.pnlFilterCard.SuspendLayout();
            this.pnlTableCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointments)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlFilterCard
            // 
            this.pnlFilterCard.BackColor = System.Drawing.Color.White;
            this.pnlFilterCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlFilterCard.Controls.Add(this.btnCancelAppointment);
            this.pnlFilterCard.Controls.Add(this.btnSearch);
            this.pnlFilterCard.Controls.Add(this.cmbStatus);
            this.pnlFilterCard.Controls.Add(this.lblStatus);
            this.pnlFilterCard.Controls.Add(this.cmbDoctor);
            this.pnlFilterCard.Controls.Add(this.lblDoctor);
            this.pnlFilterCard.Controls.Add(this.dtpDate);
            this.pnlFilterCard.Controls.Add(this.chkUseDate);
            this.pnlFilterCard.Controls.Add(this.txtSearch);
            this.pnlFilterCard.Controls.Add(this.lblSearch);
            this.pnlFilterCard.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilterCard.Location = new System.Drawing.Point(0, 0);
            this.pnlFilterCard.Name = "pnlFilterCard";
            this.pnlFilterCard.Size = new System.Drawing.Size(908, 108);
            this.pnlFilterCard.TabIndex = 0;
            // 
            // lblSearch
            // 
            this.lblSearch.Font = new System.Drawing.Font("Tajawal", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSearch.Location = new System.Drawing.Point(680, 14);
            this.lblSearch.Size = new System.Drawing.Size(210, 22);
            this.lblSearch.Text = "بحث (مريض / هاتف / طبيب)";
            this.lblSearch.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Tajawal", 10F);
            this.txtSearch.Location = new System.Drawing.Point(680, 40);
            this.txtSearch.Size = new System.Drawing.Size(210, 30);
            this.txtSearch.TextChanged += new System.EventHandler(this.btnSearch_Click);
            // 
            // chkUseDate
            // 
            this.chkUseDate.Font = new System.Drawing.Font("Tajawal", 9.5F, System.Drawing.FontStyle.Bold);
            this.chkUseDate.Location = new System.Drawing.Point(510, 14);
            this.chkUseDate.Size = new System.Drawing.Size(150, 24);
            this.chkUseDate.Text = "تصفية بالتاريخ";
            this.chkUseDate.CheckedChanged += new System.EventHandler(this.btnSearch_Click);
            // 
            // dtpDate
            // 
            this.dtpDate.Font = new System.Drawing.Font("Tajawal", 10F);
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDate.Location = new System.Drawing.Point(510, 40);
            this.dtpDate.Size = new System.Drawing.Size(150, 30);
            this.dtpDate.ValueChanged += new System.EventHandler(this.btnSearch_Click);
            // 
            // lblDoctor
            // 
            this.lblDoctor.Font = new System.Drawing.Font("Tajawal", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDoctor.Location = new System.Drawing.Point(320, 14);
            this.lblDoctor.Size = new System.Drawing.Size(170, 22);
            this.lblDoctor.Text = "الطبيب";
            this.lblDoctor.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmbDoctor
            // 
            this.cmbDoctor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDoctor.Font = new System.Drawing.Font("Tajawal", 10F);
            this.cmbDoctor.Location = new System.Drawing.Point(320, 40);
            this.cmbDoctor.Size = new System.Drawing.Size(170, 30);
            this.cmbDoctor.SelectedIndexChanged += new System.EventHandler(this.btnSearch_Click);
            this.cmbDoctor.SelectionChangeCommitted += new System.EventHandler(this.btnSearch_Click);
            // 
            // lblStatus
            // 
            this.lblStatus.Font = new System.Drawing.Font("Tajawal", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblStatus.Location = new System.Drawing.Point(175, 14);
            this.lblStatus.Size = new System.Drawing.Size(128, 22);
            this.lblStatus.Text = "الحالة";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmbStatus
            // 
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.Font = new System.Drawing.Font("Tajawal", 10F);
            this.cmbStatus.Items.AddRange(new object[] { "الكل", "منتظر", "قيد الفحص", "مكتمل", "ملغي" });
            this.cmbStatus.Location = new System.Drawing.Point(175, 40);
            this.cmbStatus.Size = new System.Drawing.Size(128, 30);
            this.cmbStatus.SelectedIndexChanged += new System.EventHandler(this.btnSearch_Click);
            this.cmbStatus.SelectionChangeCommitted += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(16, 36);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(140, 36);
            this.btnSearch.Text = "بحث وتحديث";
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnCancelAppointment
            // 
            this.btnCancelAppointment.Location = new System.Drawing.Point(16, 74);
            this.btnCancelAppointment.Name = "btnCancelAppointment";
            this.btnCancelAppointment.Size = new System.Drawing.Size(140, 28);
            this.btnCancelAppointment.Text = "إلغاء الموعد المحدد";
            this.btnCancelAppointment.Click += new System.EventHandler(this.btnCancelAppointment_Click);
            // 
            // pnlTableCard
            // 
            this.pnlTableCard.BackColor = System.Drawing.Color.White;
            this.pnlTableCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTableCard.Controls.Add(this.dgvAppointments);
            this.pnlTableCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTableCard.Location = new System.Drawing.Point(0, 108);
            this.pnlTableCard.Padding = new System.Windows.Forms.Padding(16);
            this.pnlTableCard.Size = new System.Drawing.Size(908, 516);
            // 
            // dgvAppointments
            // 
            this.dgvAppointments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAppointments.Location = new System.Drawing.Point(16, 16);
            this.dgvAppointments.Size = new System.Drawing.Size(874, 482);
            // 
            // AppointmentsListForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 247, 251);
            this.ClientSize = new System.Drawing.Size(908, 624);
            this.Controls.Add(this.pnlTableCard);
            this.Controls.Add(this.pnlFilterCard);
            this.Font = new System.Drawing.Font("Tajawal", 9.5F);
            this.Name = "AppointmentsListForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Load += new System.EventHandler(this.AppointmentsListForm_Load);
            this.pnlFilterCard.ResumeLayout(false);
            this.pnlFilterCard.PerformLayout();
            this.pnlTableCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointments)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
