namespace clincc.Forms.Doctor
{
    partial class DetailsDate
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Panel pnlPatientHeader;
        private System.Windows.Forms.Label details_name;
        private System.Windows.Forms.Label details_meta;
        private System.Windows.Forms.GroupBox grpPatient;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.Label details_phonNum;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label details_email;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.Label details_address;
        private System.Windows.Forms.Label lblBirth;
        private System.Windows.Forms.Label details_birth;
        private System.Windows.Forms.GroupBox grpAppointment;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Label details_date_datee;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.Label details_date_time;
        private System.Windows.Forms.Label lblVisitType;
        private System.Windows.Forms.Label details_visit_type;
        private System.Windows.Forms.Label lblReason;
        private System.Windows.Forms.Label details_visit_reson;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.Label details_date_note;
        private System.Windows.Forms.Button btnDiagnosis;
        private System.Windows.Forms.Button btnLab;
        private System.Windows.Forms.Button btnBack;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlMain = new System.Windows.Forms.Panel();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnLab = new System.Windows.Forms.Button();
            this.btnDiagnosis = new System.Windows.Forms.Button();
            this.grpAppointment = new System.Windows.Forms.GroupBox();
            this.details_date_note = new System.Windows.Forms.Label();
            this.lblNotes = new System.Windows.Forms.Label();
            this.details_visit_reson = new System.Windows.Forms.Label();
            this.lblReason = new System.Windows.Forms.Label();
            this.details_visit_type = new System.Windows.Forms.Label();
            this.lblVisitType = new System.Windows.Forms.Label();
            this.details_date_time = new System.Windows.Forms.Label();
            this.lblTime = new System.Windows.Forms.Label();
            this.details_date_datee = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.grpPatient = new System.Windows.Forms.GroupBox();
            this.details_birth = new System.Windows.Forms.Label();
            this.lblBirth = new System.Windows.Forms.Label();
            this.details_address = new System.Windows.Forms.Label();
            this.lblAddress = new System.Windows.Forms.Label();
            this.details_email = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.details_phonNum = new System.Windows.Forms.Label();
            this.lblPhone = new System.Windows.Forms.Label();
            this.pnlPatientHeader = new System.Windows.Forms.Panel();
            this.details_meta = new System.Windows.Forms.Label();
            this.details_name = new System.Windows.Forms.Label();

            this.pnlMain.SuspendLayout();
            this.grpAppointment.SuspendLayout();
            this.grpPatient.SuspendLayout();
            this.pnlPatientHeader.SuspendLayout();
            this.SuspendLayout();

            // pnlMain (بدون حدود سوداء، متصل مباشرةً مع السايد منيو والترويسة)
            this.pnlMain.BackColor = System.Drawing.Color.White;
            this.pnlMain.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.pnlMain.Controls.Add(this.btnBack);
            this.pnlMain.Controls.Add(this.btnLab);
            this.pnlMain.Controls.Add(this.btnDiagnosis);
            this.pnlMain.Controls.Add(this.grpAppointment);
            this.pnlMain.Controls.Add(this.grpPatient);
            this.pnlMain.Controls.Add(this.pnlPatientHeader);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Size = new System.Drawing.Size(908, 624);

            // pnlPatientHeader (شريط اسم المريض وعمره أسفل عنوان الواجهة مباشرةً)
            this.pnlPatientHeader.BackColor = System.Drawing.Color.FromArgb(234, 242, 255);
            this.pnlPatientHeader.Controls.Add(this.details_meta);
            this.pnlPatientHeader.Controls.Add(this.details_name);
            this.pnlPatientHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlPatientHeader.Height = 76;
            this.details_name.Dock = System.Windows.Forms.DockStyle.Top;
            this.details_name.Height = 40;
            this.details_name.Font = new System.Drawing.Font("Tajawal", 14.5F, System.Drawing.FontStyle.Bold);
            this.details_name.ForeColor = System.Drawing.Color.FromArgb(30, 58, 138);
            this.details_name.Padding = new System.Windows.Forms.Padding(16, 4, 20, 0);
            this.details_name.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.details_meta.Dock = System.Windows.Forms.DockStyle.Fill;
            this.details_meta.Font = new System.Drawing.Font("Tajawal", 10F);
            this.details_meta.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.details_meta.Padding = new System.Windows.Forms.Padding(16, 0, 20, 4);
            this.details_meta.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // grpPatient — كل قيمة ملاصقة لعنوانها مباشرةً لسهولة القراءة
            this.grpPatient.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpPatient.Font = new System.Drawing.Font("Tajawal", 11F, System.Drawing.FontStyle.Bold);
            this.grpPatient.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.grpPatient.Location = new System.Drawing.Point(20, 108);
            this.grpPatient.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.grpPatient.Size = new System.Drawing.Size(868, 150);
            this.grpPatient.Text = "بيانات المريض";
            this.grpPatient.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblPhone, this.details_phonNum, this.lblEmail, this.details_email,
                this.lblBirth, this.details_birth, this.lblAddress, this.details_address
            });

            this.lblPhone.Font = new System.Drawing.Font("Tajawal", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPhone.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblPhone.Location = new System.Drawing.Point(746, 38);
            this.lblPhone.Size = new System.Drawing.Size(92, 26);
            this.lblPhone.Text = "رقم الهاتف:";
            this.details_phonNum.Font = new System.Drawing.Font("Tajawal", 10F, System.Drawing.FontStyle.Bold);
            this.details_phonNum.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.details_phonNum.Location = new System.Drawing.Point(456, 38);
            this.details_phonNum.Size = new System.Drawing.Size(284, 26);

            this.lblEmail.Font = new System.Drawing.Font("Tajawal", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblEmail.Location = new System.Drawing.Point(320, 38);
            this.lblEmail.Size = new System.Drawing.Size(118, 26);
            this.lblEmail.Text = "البريد الإلكتروني:";
            this.details_email.Font = new System.Drawing.Font("Tajawal", 10F, System.Drawing.FontStyle.Bold);
            this.details_email.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.details_email.Location = new System.Drawing.Point(20, 38);
            this.details_email.Size = new System.Drawing.Size(294, 26);

            this.lblBirth.Font = new System.Drawing.Font("Tajawal", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblBirth.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblBirth.Location = new System.Drawing.Point(746, 84);
            this.lblBirth.Size = new System.Drawing.Size(92, 26);
            this.lblBirth.Text = "تاريخ الميلاد:";
            this.details_birth.Font = new System.Drawing.Font("Tajawal", 10F, System.Drawing.FontStyle.Bold);
            this.details_birth.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.details_birth.Location = new System.Drawing.Point(456, 84);
            this.details_birth.Size = new System.Drawing.Size(284, 26);

            this.lblAddress.Font = new System.Drawing.Font("Tajawal", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblAddress.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblAddress.Location = new System.Drawing.Point(320, 84);
            this.lblAddress.Size = new System.Drawing.Size(118, 26);
            this.lblAddress.Text = "العنوان:";
            this.details_address.Font = new System.Drawing.Font("Tajawal", 10F, System.Drawing.FontStyle.Bold);
            this.details_address.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.details_address.Location = new System.Drawing.Point(20, 84);
            this.details_address.Size = new System.Drawing.Size(294, 26);

            // grpAppointment — كل قيمة ملاصقة لعنوانها مباشرةً
            this.grpAppointment.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpAppointment.Font = new System.Drawing.Font("Tajawal", 11F, System.Drawing.FontStyle.Bold);
            this.grpAppointment.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.grpAppointment.Location = new System.Drawing.Point(20, 276);
            this.grpAppointment.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.grpAppointment.Size = new System.Drawing.Size(868, 210);
            this.grpAppointment.Text = "تفاصيل الموعد";
            this.grpAppointment.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblDate, this.details_date_datee, this.lblTime, this.details_date_time,
                this.lblVisitType, this.details_visit_type, this.lblReason, this.details_visit_reson,
                this.lblNotes, this.details_date_note
            });

            this.lblDate.Font = new System.Drawing.Font("Tajawal", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDate.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblDate.Location = new System.Drawing.Point(746, 38);
            this.lblDate.Size = new System.Drawing.Size(92, 26);
            this.lblDate.Text = "التاريخ:";
            this.details_date_datee.Font = new System.Drawing.Font("Tajawal", 10F, System.Drawing.FontStyle.Bold);
            this.details_date_datee.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.details_date_datee.Location = new System.Drawing.Point(456, 38);
            this.details_date_datee.Size = new System.Drawing.Size(284, 26);

            this.lblTime.Font = new System.Drawing.Font("Tajawal", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTime.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblTime.Location = new System.Drawing.Point(320, 38);
            this.lblTime.Size = new System.Drawing.Size(118, 26);
            this.lblTime.Text = "الوقت:";
            this.details_date_time.Font = new System.Drawing.Font("Tajawal", 10F, System.Drawing.FontStyle.Bold);
            this.details_date_time.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.details_date_time.Location = new System.Drawing.Point(20, 38);
            this.details_date_time.Size = new System.Drawing.Size(294, 26);

            this.lblVisitType.Font = new System.Drawing.Font("Tajawal", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblVisitType.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblVisitType.Location = new System.Drawing.Point(746, 84);
            this.lblVisitType.Size = new System.Drawing.Size(92, 26);
            this.lblVisitType.Text = "نوع الزيارة:";
            this.details_visit_type.Font = new System.Drawing.Font("Tajawal", 10F, System.Drawing.FontStyle.Bold);
            this.details_visit_type.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.details_visit_type.Location = new System.Drawing.Point(456, 84);
            this.details_visit_type.Size = new System.Drawing.Size(284, 26);

            this.lblReason.Font = new System.Drawing.Font("Tajawal", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblReason.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblReason.Location = new System.Drawing.Point(320, 84);
            this.lblReason.Size = new System.Drawing.Size(118, 26);
            this.lblReason.Text = "سبب الزيارة:";
            this.details_visit_reson.Font = new System.Drawing.Font("Tajawal", 10F, System.Drawing.FontStyle.Bold);
            this.details_visit_reson.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.details_visit_reson.Location = new System.Drawing.Point(20, 84);
            this.details_visit_reson.Size = new System.Drawing.Size(294, 26);

            this.lblNotes.Font = new System.Drawing.Font("Tajawal", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblNotes.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNotes.Location = new System.Drawing.Point(746, 130);
            this.lblNotes.Size = new System.Drawing.Size(92, 26);
            this.lblNotes.Text = "ملاحظات:";
            this.details_date_note.Font = new System.Drawing.Font("Tajawal", 10F, System.Drawing.FontStyle.Bold);
            this.details_date_note.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.details_date_note.Location = new System.Drawing.Point(20, 130);
            this.details_date_note.Size = new System.Drawing.Size(720, 26);

            // Buttons
            this.btnDiagnosis.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDiagnosis.Location = new System.Drawing.Point(688, 554);
            this.btnDiagnosis.Size = new System.Drawing.Size(200, 44);
            this.btnDiagnosis.Text = "إدخال التشخيص الطبي";
            this.btnDiagnosis.Click += new System.EventHandler(this.btnDiagnosis_Click);

            this.btnLab.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLab.Location = new System.Drawing.Point(468, 554);
            this.btnLab.Size = new System.Drawing.Size(200, 44);
            this.btnLab.Text = "طلب فحوصات مخبرية";
            this.btnLab.Click += new System.EventHandler(this.btnLab_Click);

            this.btnBack.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnBack.Location = new System.Drawing.Point(24, 554);
            this.btnBack.Size = new System.Drawing.Size(150, 44);
            this.btnBack.Text = "عودة للمواعيد";
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 248, 253);
            this.ClientSize = new System.Drawing.Size(908, 624);
            this.Controls.Add(this.pnlMain);
            this.Font = new System.Drawing.Font("Tajawal", 9.5F);
            this.Name = "DetailsDate";
            this.pnlMain.ResumeLayout(false);
            this.grpAppointment.ResumeLayout(false);
            this.grpPatient.ResumeLayout(false);
            this.pnlPatientHeader.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
