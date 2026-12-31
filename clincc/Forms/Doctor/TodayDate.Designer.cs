namespace clincc.Forms.Doctor
{
    partial class TodayDate
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlFilter;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.CheckBox chkDate;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnDetails;
        private System.Windows.Forms.Panel pnlTableCard;
        private System.Windows.Forms.DataGridView toDayDate_dataGridView;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlFilter = new System.Windows.Forms.Panel();
            this.btnDetails = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.chkDate = new System.Windows.Forms.CheckBox();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.pnlTableCard = new System.Windows.Forms.Panel();
            this.toDayDate_dataGridView = new System.Windows.Forms.DataGridView();
            this.pnlFilter.SuspendLayout();
            this.pnlTableCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.toDayDate_dataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlFilter
            // 
            this.pnlFilter.BackColor = System.Drawing.Color.White;
            this.pnlFilter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlFilter.Controls.Add(this.btnDetails);
            this.pnlFilter.Controls.Add(this.btnRefresh);
            this.pnlFilter.Controls.Add(this.cmbStatus);
            this.pnlFilter.Controls.Add(this.lblStatus);
            this.pnlFilter.Controls.Add(this.dtpDate);
            this.pnlFilter.Controls.Add(this.chkDate);
            this.pnlFilter.Controls.Add(this.txtSearch);
            this.pnlFilter.Controls.Add(this.lblSearch);
            this.pnlFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilter.Size = new System.Drawing.Size(908, 92);
            // 
            // Refresh button (الطرف الأيسر)
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.btnRefresh.Location = new System.Drawing.Point(20, 36);
            this.btnRefresh.Size = new System.Drawing.Size(118, 36);
            this.btnRefresh.Text = "تحديث";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // Status (يسار الفلاتر)
            this.lblStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStatus.Font = new System.Drawing.Font("Tajawal", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblStatus.Location = new System.Drawing.Point(328, 14);
            this.lblStatus.Size = new System.Drawing.Size(140, 22);
            this.lblStatus.Text = "الحالة";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.cmbStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.Font = new System.Drawing.Font("Tajawal", 10F);
            this.cmbStatus.Items.AddRange(new object[] { "الكل", "منتظر", "قيد الفحص", "مكتمل", "ملغي" });
            this.cmbStatus.Location = new System.Drawing.Point(328, 40);
            this.cmbStatus.Size = new System.Drawing.Size(140, 30);
            this.cmbStatus.SelectedIndexChanged += new System.EventHandler(this.FilterControl_Changed);
            this.cmbStatus.SelectionChangeCommitted += new System.EventHandler(this.FilterControl_Changed);
            // Date (الوسط)
            this.chkDate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chkDate.Checked = true;
            this.chkDate.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkDate.Font = new System.Drawing.Font("Tajawal", 9.5F, System.Drawing.FontStyle.Bold);
            this.chkDate.Location = new System.Drawing.Point(488, 14);
            this.chkDate.Size = new System.Drawing.Size(160, 24);
            this.chkDate.Text = "تصفية بالتاريخ";
            this.chkDate.CheckedChanged += new System.EventHandler(this.FilterControl_Changed);
            this.dtpDate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpDate.Font = new System.Drawing.Font("Tajawal", 10F);
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDate.Location = new System.Drawing.Point(488, 40);
            this.dtpDate.Size = new System.Drawing.Size(160, 30);
            this.dtpDate.ValueChanged += new System.EventHandler(this.FilterControl_Changed);
            // Search (أقصى اليمين)
            this.lblSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSearch.Font = new System.Drawing.Font("Tajawal", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSearch.Location = new System.Drawing.Point(668, 14);
            this.lblSearch.Size = new System.Drawing.Size(220, 22);
            this.lblSearch.Text = "بحث باسم المريض أو الهاتف";
            this.lblSearch.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearch.Font = new System.Drawing.Font("Tajawal", 10F);
            this.txtSearch.Location = new System.Drawing.Point(668, 40);
            this.txtSearch.Size = new System.Drawing.Size(220, 30);
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // إخفاء زر عرض التفاصيل العلوي (الزر موجود داخل كل صف)
            this.btnDetails.Visible = false;
            // 
            // pnlTableCard
            // 
            this.pnlTableCard.BackColor = System.Drawing.Color.White;
            this.pnlTableCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTableCard.Controls.Add(this.toDayDate_dataGridView);
            this.pnlTableCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTableCard.Location = new System.Drawing.Point(0, 92);
            this.pnlTableCard.Padding = new System.Windows.Forms.Padding(16);
            this.pnlTableCard.Size = new System.Drawing.Size(908, 532);
            this.toDayDate_dataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.toDayDate_dataGridView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.toDayDate_dataGridView_CellContentClick);
            // 
            // TodayDate
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 247, 251);
            this.ClientSize = new System.Drawing.Size(908, 624);
            this.Controls.Add(this.pnlTableCard);
            this.Controls.Add(this.pnlFilter);
            this.Font = new System.Drawing.Font("Tajawal", 9.5F);
            this.Name = "TodayDate";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Load += new System.EventHandler(this.TodayDate_Load);
            this.pnlFilter.ResumeLayout(false);
            this.pnlFilter.PerformLayout();
            this.pnlTableCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.toDayDate_dataGridView)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
