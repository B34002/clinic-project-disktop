namespace clincc.Forms.Doctor
{
    partial class Lab
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lab_pat_name;
        private System.Windows.Forms.Label lab_pat_meta;
        private System.Windows.Forms.Label lblTestSelect;
        private System.Windows.Forms.ComboBox comboBox_chack_name;
        private System.Windows.Forms.Button btnAddTest;
        private System.Windows.Forms.DataGridView lab_dataGridView;
        private System.Windows.Forms.Button btnRemoveTest;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Button btnSend;
        private System.Windows.Forms.Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lab_pat_meta = new System.Windows.Forms.Label();
            this.lab_pat_name = new System.Windows.Forms.Label();
            this.lblTestSelect = new System.Windows.Forms.Label();
            this.comboBox_chack_name = new System.Windows.Forms.ComboBox();
            this.btnAddTest = new System.Windows.Forms.Button();
            this.lab_dataGridView = new System.Windows.Forms.DataGridView();
            this.btnRemoveTest = new System.Windows.Forms.Button();
            this.lblNotes = new System.Windows.Forms.Label();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.btnSend = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lab_dataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(13, 71, 161);
            this.pnlHeader.Controls.Add(this.lab_pat_meta);
            this.pnlHeader.Controls.Add(this.lab_pat_name);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Size = new System.Drawing.Size(700, 78);
            this.lab_pat_name.Font = new System.Drawing.Font("Tajawal", 14F, System.Drawing.FontStyle.Bold);
            this.lab_pat_name.ForeColor = System.Drawing.Color.White;
            this.lab_pat_name.Location = new System.Drawing.Point(20, 12);
            this.lab_pat_name.Size = new System.Drawing.Size(660, 30);
            this.lab_pat_name.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lab_pat_meta.Font = new System.Drawing.Font("Tajawal", 9.5F);
            this.lab_pat_meta.ForeColor = System.Drawing.Color.FromArgb(187, 222, 251);
            this.lab_pat_meta.Location = new System.Drawing.Point(20, 44);
            this.lab_pat_meta.Size = new System.Drawing.Size(660, 24);
            this.lab_pat_meta.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // Select Test (إضافة الفحص تلقائياً فور اختياره من الكومبوبكس بدون زر إضافة)
            this.lblTestSelect.Font = new System.Drawing.Font("Tajawal", 10F, System.Drawing.FontStyle.Bold);
            this.lblTestSelect.Location = new System.Drawing.Point(24, 96);
            this.lblTestSelect.Size = new System.Drawing.Size(650, 24);
            this.lblTestSelect.Text = "اختر الفحص العلمي من القائمة ليُضاف مباشرةً إلى الطلب:";
            this.lblTestSelect.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.comboBox_chack_name.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_chack_name.Font = new System.Drawing.Font("Tajawal", 10F);
            this.comboBox_chack_name.Location = new System.Drawing.Point(24, 124);
            this.comboBox_chack_name.Size = new System.Drawing.Size(650, 30);
            this.comboBox_chack_name.SelectionChangeCommitted += new System.EventHandler(this.comboBox_chack_name_SelectionChangeCommitted);
            this.btnAddTest.Visible = false;
            // 
            // Grid
            // 
            this.lab_dataGridView.Location = new System.Drawing.Point(24, 170);
            this.lab_dataGridView.Size = new System.Drawing.Size(650, 236);
            this.lab_dataGridView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.lab_dataGridView_CellContentClick);
            // 
            // Remove (hidden - replaced by per-row delete button inside DataGridView)
            // 
            this.btnRemoveTest.Visible = false;
            // 
            // Notes
            // 
            this.lblNotes.Font = new System.Drawing.Font("Tajawal", 10F, System.Drawing.FontStyle.Bold);
            this.lblNotes.Location = new System.Drawing.Point(24, 430);
            this.lblNotes.Size = new System.Drawing.Size(650, 24);
            this.lblNotes.Text = "ملاحظات موجهة للمختبر الخارجي:";
            this.lblNotes.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtNotes.Font = new System.Drawing.Font("Tajawal", 10F);
            this.txtNotes.Location = new System.Drawing.Point(24, 456);
            this.txtNotes.Size = new System.Drawing.Size(650, 30);
            // 
            // Buttons
            // 
            this.btnSend.Location = new System.Drawing.Point(454, 502);
            this.btnSend.Size = new System.Drawing.Size(220, 42);
            this.btnSend.Text = "إرسال الطلب للمختبر (JSON)";
            this.btnSend.Click += new System.EventHandler(this.btnSend_Click);
            this.btnCancel.Location = new System.Drawing.Point(300, 502);
            this.btnCancel.Size = new System.Drawing.Size(140, 42);
            this.btnCancel.Text = "إغلاق";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // Lab
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 247, 251);
            this.ClientSize = new System.Drawing.Size(700, 566);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSend);
            this.Controls.Add(this.txtNotes);
            this.Controls.Add(this.lblNotes);
            this.Controls.Add(this.btnRemoveTest);
            this.Controls.Add(this.lab_dataGridView);
            this.Controls.Add(this.btnAddTest);
            this.Controls.Add(this.comboBox_chack_name);
            this.Controls.Add(this.lblTestSelect);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Tajawal", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Lab";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "طلب فحوصات مخبرية";
            this.Load += new System.EventHandler(this.Lab_Load);
            this.pnlHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.lab_dataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
