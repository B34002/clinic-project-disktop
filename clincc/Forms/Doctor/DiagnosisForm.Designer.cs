namespace clincc.Forms.Doctor
{
    partial class DiagnosisForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label diagnosis_name;
        private System.Windows.Forms.Label diagnosis_meta;
        private System.Windows.Forms.TableLayoutPanel tlpInputs;
        private System.Windows.Forms.Panel pnlSymptoms;
        private System.Windows.Forms.Label lblSymptoms;
        private System.Windows.Forms.TextBox txtSymptoms;
        private System.Windows.Forms.Panel pnlDiagnosis;
        private System.Windows.Forms.Label lblDiagnosis;
        private System.Windows.Forms.TextBox txtDiagnosis;
        private System.Windows.Forms.Panel pnlPrescription;
        private System.Windows.Forms.Label lblPrescription;
        private System.Windows.Forms.TextBox txtPrescription;
        private System.Windows.Forms.Panel pnlNotes;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.CheckBox chkComplete;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnLab;
        private System.Windows.Forms.Button btnBack;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlCard = new System.Windows.Forms.Panel();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.diagnosis_meta = new System.Windows.Forms.Label();
            this.diagnosis_name = new System.Windows.Forms.Label();
            this.tlpInputs = new System.Windows.Forms.TableLayoutPanel();
            this.pnlSymptoms = new System.Windows.Forms.Panel();
            this.lblSymptoms = new System.Windows.Forms.Label();
            this.txtSymptoms = new System.Windows.Forms.TextBox();
            this.pnlDiagnosis = new System.Windows.Forms.Panel();
            this.lblDiagnosis = new System.Windows.Forms.Label();
            this.txtDiagnosis = new System.Windows.Forms.TextBox();
            this.pnlPrescription = new System.Windows.Forms.Panel();
            this.lblPrescription = new System.Windows.Forms.Label();
            this.txtPrescription = new System.Windows.Forms.TextBox();
            this.pnlNotes = new System.Windows.Forms.Panel();
            this.lblNotes = new System.Windows.Forms.Label();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.chkComplete = new System.Windows.Forms.CheckBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnLab = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();

            this.pnlCard.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.tlpInputs.SuspendLayout();
            this.pnlSymptoms.SuspendLayout();
            this.pnlDiagnosis.SuspendLayout();
            this.pnlPrescription.SuspendLayout();
            this.pnlNotes.SuspendLayout();
            this.SuspendLayout();

            // pnlCard (بدون حدود سوداء، متصل مباشرةً مع السايد منيو والترويسة)
            this.pnlCard.BackColor = System.Drawing.Color.White;
            this.pnlCard.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.pnlCard.Controls.Add(this.btnBack);
            this.pnlCard.Controls.Add(this.btnLab);
            this.pnlCard.Controls.Add(this.btnSave);
            this.pnlCard.Controls.Add(this.chkComplete);
            this.pnlCard.Controls.Add(this.tlpInputs);
            this.pnlCard.Controls.Add(this.pnlHeader);
            this.pnlCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCard.Size = new System.Drawing.Size(908, 624);

            // pnlHeader (شريط اسم المريض وعمره أسفل عنوان الواجهة مباشرةً)
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(234, 242, 255);
            this.pnlHeader.Controls.Add(this.diagnosis_meta);
            this.pnlHeader.Controls.Add(this.diagnosis_name);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Height = 72;

            this.diagnosis_name.Dock = System.Windows.Forms.DockStyle.Top;
            this.diagnosis_name.Height = 38;
            this.diagnosis_name.Font = new System.Drawing.Font("Tajawal", 14.5F, System.Drawing.FontStyle.Bold);
            this.diagnosis_name.ForeColor = System.Drawing.Color.FromArgb(30, 58, 138);
            this.diagnosis_name.Padding = new System.Windows.Forms.Padding(16, 4, 20, 0);
            this.diagnosis_name.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.diagnosis_meta.Dock = System.Windows.Forms.DockStyle.Fill;
            this.diagnosis_meta.Font = new System.Drawing.Font("Tajawal", 10F);
            this.diagnosis_meta.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.diagnosis_meta.Padding = new System.Windows.Forms.Padding(16, 0, 20, 4);
            this.diagnosis_meta.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // 2x2 balanced square-ish grid (ملء المساحة الفارغة بالكامل)
            this.tlpInputs.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.tlpInputs.ColumnCount = 2;
            this.tlpInputs.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpInputs.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpInputs.RowCount = 2;
            this.tlpInputs.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpInputs.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpInputs.Location = new System.Drawing.Point(16, 86);
            this.tlpInputs.Size = new System.Drawing.Size(876, 420);

            this.tlpInputs.Controls.Add(this.pnlDiagnosis, 0, 0);
            this.tlpInputs.Controls.Add(this.pnlSymptoms, 1, 0);
            this.tlpInputs.Controls.Add(this.pnlNotes, 0, 1);
            this.tlpInputs.Controls.Add(this.pnlPrescription, 1, 1);

            // Symptoms (Row 0, Col 1 - right)
            this.pnlSymptoms.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSymptoms.Padding = new System.Windows.Forms.Padding(10);
            this.lblSymptoms.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSymptoms.Font = new System.Drawing.Font("Tajawal", 10F, System.Drawing.FontStyle.Bold);
            this.lblSymptoms.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblSymptoms.Height = 28;
            this.lblSymptoms.Text = "الأعراض والشكوى الرئيسية";
            this.lblSymptoms.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtSymptoms.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSymptoms.Multiline = true;
            this.txtSymptoms.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.pnlSymptoms.Controls.Add(this.txtSymptoms);
            this.pnlSymptoms.Controls.Add(this.lblSymptoms);

            // Diagnosis (Row 0, Col 0 - left)
            this.pnlDiagnosis.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDiagnosis.Padding = new System.Windows.Forms.Padding(10);
            this.lblDiagnosis.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDiagnosis.Font = new System.Drawing.Font("Tajawal", 10F, System.Drawing.FontStyle.Bold);
            this.lblDiagnosis.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.lblDiagnosis.Height = 28;
            this.lblDiagnosis.Text = "التشخيص الطبي *";
            this.lblDiagnosis.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtDiagnosis.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtDiagnosis.Multiline = true;
            this.txtDiagnosis.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.pnlDiagnosis.Controls.Add(this.txtDiagnosis);
            this.pnlDiagnosis.Controls.Add(this.lblDiagnosis);

            // Prescription (Row 1, Col 1 - right)
            this.pnlPrescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPrescription.Padding = new System.Windows.Forms.Padding(10);
            this.lblPrescription.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblPrescription.Font = new System.Drawing.Font("Tajawal", 10F, System.Drawing.FontStyle.Bold);
            this.lblPrescription.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblPrescription.Height = 28;
            this.lblPrescription.Text = "الوصفة الطبية والعلاج";
            this.lblPrescription.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtPrescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtPrescription.Multiline = true;
            this.txtPrescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.pnlPrescription.Controls.Add(this.txtPrescription);
            this.pnlPrescription.Controls.Add(this.lblPrescription);

            // Notes (Row 1, Col 0 - left)
            this.pnlNotes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlNotes.Padding = new System.Windows.Forms.Padding(10);
            this.lblNotes.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblNotes.Font = new System.Drawing.Font("Tajawal", 10F, System.Drawing.FontStyle.Bold);
            this.lblNotes.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblNotes.Height = 28;
            this.lblNotes.Text = "ملاحظات الطبيب";
            this.lblNotes.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.txtNotes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtNotes.Multiline = true;
            this.txtNotes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.pnlNotes.Controls.Add(this.txtNotes);
            this.pnlNotes.Controls.Add(this.lblNotes);

            // CheckBox
            this.chkComplete.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.chkComplete.Checked = true;
            this.chkComplete.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkComplete.Font = new System.Drawing.Font("Tajawal", 9.5F, System.Drawing.FontStyle.Bold);
            this.chkComplete.ForeColor = System.Drawing.Color.FromArgb(16, 185, 129);
            this.chkComplete.Location = new System.Drawing.Point(626, 516);
            this.chkComplete.Size = new System.Drawing.Size(260, 26);
            this.chkComplete.Text = "تحديث حالة الموعد إلى (مكتمل)";

            // Buttons
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.Location = new System.Drawing.Point(706, 554);
            this.btnSave.Size = new System.Drawing.Size(180, 42);
            this.btnSave.Text = "حفظ التشخيص";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            this.btnLab.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLab.Location = new System.Drawing.Point(506, 554);
            this.btnLab.Size = new System.Drawing.Size(180, 42);
            this.btnLab.Text = "طلب فحوصات مخبرية";
            this.btnLab.Click += new System.EventHandler(this.btnLab_Click);

            this.btnBack.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnBack.Location = new System.Drawing.Point(24, 554);
            this.btnBack.Size = new System.Drawing.Size(160, 42);
            this.btnBack.Text = "عودة لتفاصيل المريض";
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);

            // DiagnosisForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 248, 253);
            this.ClientSize = new System.Drawing.Size(908, 624);
            this.Controls.Add(this.pnlCard);
            this.Font = new System.Drawing.Font("Tajawal", 9.5F);
            this.Name = "DiagnosisForm";
            this.pnlCard.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.tlpInputs.ResumeLayout(false);
            this.pnlSymptoms.ResumeLayout(false);
            this.pnlSymptoms.PerformLayout();
            this.pnlDiagnosis.ResumeLayout(false);
            this.pnlDiagnosis.PerformLayout();
            this.pnlPrescription.ResumeLayout(false);
            this.pnlPrescription.PerformLayout();
            this.pnlNotes.ResumeLayout(false);
            this.pnlNotes.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
