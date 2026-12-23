namespace clincc.Forms.Manager
{
    partial class LeaveRequestForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlFormCard;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblEmployee;
        private System.Windows.Forms.ComboBox cmbEmployee;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.ComboBox cmbType;
        private System.Windows.Forms.Label lblStart;
        private System.Windows.Forms.DateTimePicker dtpStart;
        private System.Windows.Forms.Label lblEnd;
        private System.Windows.Forms.DateTimePicker dtpEnd;
        private System.Windows.Forms.Label lblReason;
        private System.Windows.Forms.TextBox txtReason;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Panel pnlTableCard;
        private System.Windows.Forms.DataGridView dgvLeaves;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlFormCard = new System.Windows.Forms.Panel();
            this.btnSave = new System.Windows.Forms.Button();
            this.txtReason = new System.Windows.Forms.TextBox();
            this.lblReason = new System.Windows.Forms.Label();
            this.dtpEnd = new System.Windows.Forms.DateTimePicker();
            this.lblEnd = new System.Windows.Forms.Label();
            this.dtpStart = new System.Windows.Forms.DateTimePicker();
            this.lblStart = new System.Windows.Forms.Label();
            this.cmbType = new System.Windows.Forms.ComboBox();
            this.lblType = new System.Windows.Forms.Label();
            this.cmbEmployee = new System.Windows.Forms.ComboBox();
            this.lblEmployee = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlTableCard = new System.Windows.Forms.Panel();
            this.dgvLeaves = new System.Windows.Forms.DataGridView();
            this.pnlFormCard.SuspendLayout();
            this.pnlTableCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLeaves)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlFormCard
            // 
            this.pnlFormCard.BackColor = System.Drawing.Color.White;
            this.pnlFormCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlFormCard.Controls.Add(this.btnSave);
            this.pnlFormCard.Controls.Add(this.txtReason);
            this.pnlFormCard.Controls.Add(this.lblReason);
            this.pnlFormCard.Controls.Add(this.dtpEnd);
            this.pnlFormCard.Controls.Add(this.lblEnd);
            this.pnlFormCard.Controls.Add(this.dtpStart);
            this.pnlFormCard.Controls.Add(this.lblStart);
            this.pnlFormCard.Controls.Add(this.cmbType);
            this.pnlFormCard.Controls.Add(this.lblType);
            this.pnlFormCard.Controls.Add(this.cmbEmployee);
            this.pnlFormCard.Controls.Add(this.lblEmployee);
            this.pnlFormCard.Controls.Add(this.lblTitle);
            this.pnlFormCard.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFormCard.Size = new System.Drawing.Size(908, 196);
            // 
            // Title
            // 
            this.lblTitle.Font = new System.Drawing.Font("Tajawal", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(38, 50, 56);
            this.lblTitle.Location = new System.Drawing.Point(620, 12);
            this.lblTitle.Size = new System.Drawing.Size(270, 28);
            this.lblTitle.Text = "تسجيل طلب إجازة";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // Row 1
            // 
            this.lblEmployee.Font = new System.Drawing.Font("Tajawal", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblEmployee.Location = new System.Drawing.Point(600, 48);
            this.lblEmployee.Size = new System.Drawing.Size(290, 22);
            this.lblEmployee.Text = "الموظف *";
            this.lblEmployee.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.cmbEmployee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEmployee.Font = new System.Drawing.Font("Tajawal", 10F);
            this.cmbEmployee.Location = new System.Drawing.Point(600, 72);
            this.cmbEmployee.Size = new System.Drawing.Size(290, 30);

            this.lblType.Font = new System.Drawing.Font("Tajawal", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblType.Location = new System.Drawing.Point(400, 48);
            this.lblType.Size = new System.Drawing.Size(180, 22);
            this.lblType.Text = "نوع الإجازة *";
            this.lblType.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbType.Font = new System.Drawing.Font("Tajawal", 10F);
            this.cmbType.Items.AddRange(new object[] { "سنوية", "مرضية", "اضطرارية" });
            this.cmbType.Location = new System.Drawing.Point(400, 72);
            this.cmbType.Size = new System.Drawing.Size(180, 30);

            this.lblStart.Font = new System.Drawing.Font("Tajawal", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblStart.Location = new System.Drawing.Point(210, 48);
            this.lblStart.Size = new System.Drawing.Size(170, 22);
            this.lblStart.Text = "من تاريخ";
            this.lblStart.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.dtpStart.Font = new System.Drawing.Font("Tajawal", 10F);
            this.dtpStart.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpStart.Location = new System.Drawing.Point(210, 72);
            this.dtpStart.Size = new System.Drawing.Size(170, 30);

            this.lblEnd.Font = new System.Drawing.Font("Tajawal", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblEnd.Location = new System.Drawing.Point(16, 48);
            this.lblEnd.Size = new System.Drawing.Size(174, 22);
            this.lblEnd.Text = "إلى تاريخ";
            this.lblEnd.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.dtpEnd.Font = new System.Drawing.Font("Tajawal", 10F);
            this.dtpEnd.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpEnd.Location = new System.Drawing.Point(16, 72);
            this.dtpEnd.Size = new System.Drawing.Size(174, 30);
            // 
            // Row 2
            // 
            this.lblReason.Font = new System.Drawing.Font("Tajawal", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblReason.Location = new System.Drawing.Point(210, 114);
            this.lblReason.Size = new System.Drawing.Size(680, 22);
            this.lblReason.Text = "سبب الإجازة / ملاحظات";
            this.lblReason.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtReason.Font = new System.Drawing.Font("Tajawal", 10F);
            this.txtReason.Location = new System.Drawing.Point(210, 138);
            this.txtReason.Size = new System.Drawing.Size(680, 30);

            this.btnSave.Location = new System.Drawing.Point(16, 134);
            this.btnSave.Size = new System.Drawing.Size(174, 36);
            this.btnSave.Text = "حفظ طلب الإجازة";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // pnlTableCard
            // 
            this.pnlTableCard.BackColor = System.Drawing.Color.White;
            this.pnlTableCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTableCard.Controls.Add(this.dgvLeaves);
            this.pnlTableCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTableCard.Location = new System.Drawing.Point(0, 196);
            this.pnlTableCard.Padding = new System.Windows.Forms.Padding(16);
            this.pnlTableCard.Size = new System.Drawing.Size(908, 428);
            this.dgvLeaves.Dock = System.Windows.Forms.DockStyle.Fill;
            // 
            // LeaveRequestForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 247, 251);
            this.ClientSize = new System.Drawing.Size(908, 624);
            this.Controls.Add(this.pnlTableCard);
            this.Controls.Add(this.pnlFormCard);
            this.Font = new System.Drawing.Font("Tajawal", 9.5F);
            this.Name = "LeaveRequestForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Load += new System.EventHandler(this.LeaveRequestForm_Load);
            this.pnlFormCard.ResumeLayout(false);
            this.pnlFormCard.PerformLayout();
            this.pnlTableCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLeaves)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
