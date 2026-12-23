namespace clincc.Forms.Doctor
{
    partial class LabReportsForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Button btnFilter;
        private System.Windows.Forms.Button btnSync;
        private System.Windows.Forms.Label lblFolderHint;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Panel pnlRequests;
        private System.Windows.Forms.Label lblReqTitle;
        private System.Windows.Forms.DataGridView dgvRequests;
        private System.Windows.Forms.Panel pnlResults;
        private System.Windows.Forms.Label lblResTitle;
        private System.Windows.Forms.DataGridView dgvItems;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblFolderHint = new System.Windows.Forms.Label();
            this.btnSync = new System.Windows.Forms.Button();
            this.btnFilter = new System.Windows.Forms.Button();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.pnlRequests = new System.Windows.Forms.Panel();
            this.dgvRequests = new System.Windows.Forms.DataGridView();
            this.lblReqTitle = new System.Windows.Forms.Label();
            this.pnlResults = new System.Windows.Forms.Panel();
            this.dgvItems = new System.Windows.Forms.DataGridView();
            this.lblResTitle = new System.Windows.Forms.Label();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.pnlRequests.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRequests)).BeginInit();
            this.pnlResults.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.White;
            this.pnlTop.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTop.Controls.Add(this.lblFolderHint);
            this.pnlTop.Controls.Add(this.btnSync);
            this.pnlTop.Controls.Add(this.btnFilter);
            this.pnlTop.Controls.Add(this.cmbStatus);
            this.pnlTop.Controls.Add(this.lblStatus);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Size = new System.Drawing.Size(908, 86);
            this.lblStatus.Font = new System.Drawing.Font("Tajawal", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblStatus.Location = new System.Drawing.Point(805, 16);
            this.lblStatus.Size = new System.Drawing.Size(80, 26);
            this.lblStatus.Text = "الحالة:";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.Font = new System.Drawing.Font("Tajawal", 10F);
            this.cmbStatus.Items.AddRange(new object[] { "الكل", "مرسل للمختبر", "مكتمل" });
            this.cmbStatus.Location = new System.Drawing.Point(630, 14);
            this.cmbStatus.Size = new System.Drawing.Size(165, 30);
            this.cmbStatus.SelectedIndexChanged += new System.EventHandler(this.btnFilter_Click);
            this.cmbStatus.SelectionChangeCommitted += new System.EventHandler(this.btnFilter_Click);
            this.btnFilter.Visible = false;
            this.btnSync.Location = new System.Drawing.Point(16, 12);
            this.btnSync.Size = new System.Drawing.Size(250, 36);
            this.btnSync.Text = "مزامنة واستيراد النتائج من المختبر";
            this.btnSync.Click += new System.EventHandler(this.btnSync_Click);
            this.lblFolderHint.Font = new System.Drawing.Font("Tajawal", 8.5F);
            this.lblFolderHint.ForeColor = System.Drawing.Color.FromArgb(96, 125, 139);
            this.lblFolderHint.Location = new System.Drawing.Point(16, 52);
            this.lblFolderHint.Size = new System.Drawing.Size(870, 24);
            this.lblFolderHint.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 86);
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.splitContainer1.Size = new System.Drawing.Size(908, 538);
            this.splitContainer1.SplitterDistance = 260;
            // 
            // Panel 1 - Requests
            // 
            this.splitContainer1.Panel1.Controls.Add(this.pnlRequests);
            this.pnlRequests.BackColor = System.Drawing.Color.White;
            this.pnlRequests.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlRequests.Controls.Add(this.dgvRequests);
            this.pnlRequests.Controls.Add(this.lblReqTitle);
            this.pnlRequests.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRequests.Padding = new System.Windows.Forms.Padding(12);
            this.lblReqTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblReqTitle.Font = new System.Drawing.Font("Tajawal", 11F, System.Drawing.FontStyle.Bold);
            this.lblReqTitle.ForeColor = System.Drawing.Color.FromArgb(38, 50, 56);
            this.lblReqTitle.Size = new System.Drawing.Size(882, 28);
            this.lblReqTitle.Text = "طلبات الفحوصات المرسلة للمختبر";
            this.lblReqTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.dgvRequests.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRequests.SelectionChanged += new System.EventHandler(this.dgvRequests_SelectionChanged);
            // 
            // Panel 2 - Items
            // 
            this.splitContainer1.Panel2.Controls.Add(this.pnlResults);
            this.pnlResults.BackColor = System.Drawing.Color.White;
            this.pnlResults.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlResults.Controls.Add(this.dgvItems);
            this.pnlResults.Controls.Add(this.lblResTitle);
            this.pnlResults.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlResults.Padding = new System.Windows.Forms.Padding(12);
            this.lblResTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblResTitle.Font = new System.Drawing.Font("Tajawal", 11F, System.Drawing.FontStyle.Bold);
            this.lblResTitle.ForeColor = System.Drawing.Color.FromArgb(38, 50, 56);
            this.lblResTitle.Size = new System.Drawing.Size(882, 28);
            this.lblResTitle.Text = "تفاصيل ونتائج الفحص المحدد";
            this.lblResTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.dgvItems.Dock = System.Windows.Forms.DockStyle.Fill;
            // 
            // LabReportsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 247, 251);
            this.ClientSize = new System.Drawing.Size(908, 624);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.pnlTop);
            this.Font = new System.Drawing.Font("Tajawal", 9.5F);
            this.Name = "LabReportsForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Load += new System.EventHandler(this.LabReportsForm_Load);
            this.pnlTop.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.pnlRequests.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRequests)).EndInit();
            this.pnlResults.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
