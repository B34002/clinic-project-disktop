namespace clincc.Forms.Reception
{
    partial class AddAppointmentForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.RadioButton rdoExisting;
        private System.Windows.Forms.RadioButton rdoNew;
        private System.Windows.Forms.Panel pnlExisting;
        private System.Windows.Forms.Label lblPatientSelect;
        private System.Windows.Forms.ComboBox cmbPatient;
        private System.Windows.Forms.Panel pnlNewPatient;
        private System.Windows.Forms.Label lblPatName;
        private System.Windows.Forms.TextBox txtPatName;
        private System.Windows.Forms.Label lblPatPhone;
        private System.Windows.Forms.TextBox txtPatPhone;
        private System.Windows.Forms.Label lblPatGender;
        private System.Windows.Forms.ComboBox cmbPatGender;
        private System.Windows.Forms.Label lblPatBirth;
        private System.Windows.Forms.DateTimePicker dtpPatBirth;
        private System.Windows.Forms.Label lblPatAddress;
        private System.Windows.Forms.TextBox txtPatAddress;
        private System.Windows.Forms.Label lblClinic;
        private System.Windows.Forms.ComboBox cmbClinic;
        private System.Windows.Forms.Label lblDoctor;
        private System.Windows.Forms.ComboBox cmbDoctor;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.ComboBox cmbTime;
        private System.Windows.Forms.Label lblVisitType;
        private System.Windows.Forms.ComboBox cmbVisitType;
        private System.Windows.Forms.Label lblReason;
        private System.Windows.Forms.TextBox txtReason;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClear;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlCard = new System.Windows.Forms.Panel();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.lblNotes = new System.Windows.Forms.Label();
            this.txtReason = new System.Windows.Forms.TextBox();
            this.lblReason = new System.Windows.Forms.Label();
            this.cmbVisitType = new System.Windows.Forms.ComboBox();
            this.lblVisitType = new System.Windows.Forms.Label();
            this.cmbTime = new System.Windows.Forms.ComboBox();
            this.lblTime = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.lblDate = new System.Windows.Forms.Label();
            this.cmbDoctor = new System.Windows.Forms.ComboBox();
            this.lblDoctor = new System.Windows.Forms.Label();
            this.cmbClinic = new System.Windows.Forms.ComboBox();
            this.lblClinic = new System.Windows.Forms.Label();
            this.pnlNewPatient = new System.Windows.Forms.Panel();
            this.txtPatAddress = new System.Windows.Forms.TextBox();
            this.lblPatAddress = new System.Windows.Forms.Label();
            this.dtpPatBirth = new System.Windows.Forms.DateTimePicker();
            this.lblPatBirth = new System.Windows.Forms.Label();
            this.cmbPatGender = new System.Windows.Forms.ComboBox();
            this.lblPatGender = new System.Windows.Forms.Label();
            this.txtPatPhone = new System.Windows.Forms.TextBox();
            this.lblPatPhone = new System.Windows.Forms.Label();
            this.txtPatName = new System.Windows.Forms.TextBox();
            this.lblPatName = new System.Windows.Forms.Label();
            this.pnlExisting = new System.Windows.Forms.Panel();
            this.cmbPatient = new System.Windows.Forms.ComboBox();
            this.lblPatientSelect = new System.Windows.Forms.Label();
            this.rdoNew = new System.Windows.Forms.RadioButton();
            this.rdoExisting = new System.Windows.Forms.RadioButton();
            this.lblHeader = new System.Windows.Forms.Label();
            this.pnlCard.SuspendLayout();
            this.pnlNewPatient.SuspendLayout();
            this.pnlExisting.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlCard
            // 
            this.pnlCard.BackColor = System.Drawing.Color.White;
            this.pnlCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCard.Controls.Add(this.btnClear);
            this.pnlCard.Controls.Add(this.btnSave);
            this.pnlCard.Controls.Add(this.txtNotes);
            this.pnlCard.Controls.Add(this.lblNotes);
            this.pnlCard.Controls.Add(this.txtReason);
            this.pnlCard.Controls.Add(this.lblReason);
            this.pnlCard.Controls.Add(this.cmbVisitType);
            this.pnlCard.Controls.Add(this.lblVisitType);
            this.pnlCard.Controls.Add(this.cmbTime);
            this.pnlCard.Controls.Add(this.lblTime);
            this.pnlCard.Controls.Add(this.dtpDate);
            this.pnlCard.Controls.Add(this.lblDate);
            this.pnlCard.Controls.Add(this.cmbDoctor);
            this.pnlCard.Controls.Add(this.lblDoctor);
            this.pnlCard.Controls.Add(this.cmbClinic);
            this.pnlCard.Controls.Add(this.lblClinic);
            this.pnlCard.Controls.Add(this.pnlNewPatient);
            this.pnlCard.Controls.Add(this.pnlExisting);
            this.pnlCard.Controls.Add(this.rdoNew);
            this.pnlCard.Controls.Add(this.rdoExisting);
            this.pnlCard.Controls.Add(this.lblHeader);
            this.pnlCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCard.Location = new System.Drawing.Point(0, 0);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Padding = new System.Windows.Forms.Padding(20);
            this.pnlCard.Size = new System.Drawing.Size(908, 624);
            this.pnlCard.TabIndex = 0;
            // 
            // lblHeader
            // 
            this.lblHeader.Font = new System.Drawing.Font("Tajawal", 13F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.FromArgb(38, 50, 56);
            this.lblHeader.Location = new System.Drawing.Point(24, 18);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(850, 32);
            this.lblHeader.Text = "حجز موعد جديد لمريض";
            this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // rdoExisting
            // 
            this.rdoExisting.Checked = true;
            this.rdoExisting.Font = new System.Drawing.Font("Tajawal", 10F, System.Drawing.FontStyle.Bold);
            this.rdoExisting.ForeColor = System.Drawing.Color.FromArgb(25, 118, 210);
            this.rdoExisting.Location = new System.Drawing.Point(710, 62);
            this.rdoExisting.Name = "rdoExisting";
            this.rdoExisting.Size = new System.Drawing.Size(160, 28);
            this.rdoExisting.TabStop = true;
            this.rdoExisting.Text = "مريض مسجل مسبقاً";
            this.rdoExisting.CheckedChanged += new System.EventHandler(this.PatientMode_CheckedChanged);
            // 
            // rdoNew
            // 
            this.rdoNew.Font = new System.Drawing.Font("Tajawal", 10F, System.Drawing.FontStyle.Bold);
            this.rdoNew.ForeColor = System.Drawing.Color.FromArgb(25, 118, 210);
            this.rdoNew.Location = new System.Drawing.Point(530, 62);
            this.rdoNew.Name = "rdoNew";
            this.rdoNew.Size = new System.Drawing.Size(160, 28);
            this.rdoNew.Text = "تسجيل مريض جديد";
            this.rdoNew.CheckedChanged += new System.EventHandler(this.PatientMode_CheckedChanged);
            // 
            // pnlExisting
            // 
            this.pnlExisting.BackColor = System.Drawing.Color.FromArgb(244, 247, 251);
            this.pnlExisting.Controls.Add(this.cmbPatient);
            this.pnlExisting.Controls.Add(this.lblPatientSelect);
            this.pnlExisting.Location = new System.Drawing.Point(24, 98);
            this.pnlExisting.Name = "pnlExisting";
            this.pnlExisting.Size = new System.Drawing.Size(850, 74);
            // 
            // lblPatientSelect
            // 
            this.lblPatientSelect.Font = new System.Drawing.Font("Tajawal", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPatientSelect.Location = new System.Drawing.Point(450, 8);
            this.lblPatientSelect.Size = new System.Drawing.Size(380, 22);
            this.lblPatientSelect.Text = "اختر المريض:";
            this.lblPatientSelect.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmbPatient
            // 
            this.cmbPatient.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPatient.Font = new System.Drawing.Font("Tajawal", 10F);
            this.cmbPatient.Location = new System.Drawing.Point(430, 34);
            this.cmbPatient.Size = new System.Drawing.Size(400, 30);
            // 
            // pnlNewPatient
            // 
            this.pnlNewPatient.BackColor = System.Drawing.Color.FromArgb(244, 247, 251);
            this.pnlNewPatient.Controls.Add(this.txtPatAddress);
            this.pnlNewPatient.Controls.Add(this.lblPatAddress);
            this.pnlNewPatient.Controls.Add(this.dtpPatBirth);
            this.pnlNewPatient.Controls.Add(this.lblPatBirth);
            this.pnlNewPatient.Controls.Add(this.cmbPatGender);
            this.pnlNewPatient.Controls.Add(this.lblPatGender);
            this.pnlNewPatient.Controls.Add(this.txtPatPhone);
            this.pnlNewPatient.Controls.Add(this.lblPatPhone);
            this.pnlNewPatient.Controls.Add(this.txtPatName);
            this.pnlNewPatient.Controls.Add(this.lblPatName);
            this.pnlNewPatient.Location = new System.Drawing.Point(24, 98);
            this.pnlNewPatient.Name = "pnlNewPatient";
            this.pnlNewPatient.Size = new System.Drawing.Size(850, 146);
            this.pnlNewPatient.Visible = false;
            // 
            // lblPatName
            // 
            this.lblPatName.Font = new System.Drawing.Font("Tajawal", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPatName.Location = new System.Drawing.Point(560, 10);
            this.lblPatName.Size = new System.Drawing.Size(270, 22);
            this.lblPatName.Text = "اسم المريض الكامل *";
            this.lblPatName.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtPatName
            // 
            this.txtPatName.Font = new System.Drawing.Font("Tajawal", 10F);
            this.txtPatName.Location = new System.Drawing.Point(560, 34);
            this.txtPatName.Size = new System.Drawing.Size(270, 30);
            // 
            // lblPatPhone
            // 
            this.lblPatPhone.Font = new System.Drawing.Font("Tajawal", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPatPhone.Location = new System.Drawing.Point(290, 10);
            this.lblPatPhone.Size = new System.Drawing.Size(240, 22);
            this.lblPatPhone.Text = "رقم الهاتف *";
            this.lblPatPhone.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtPatPhone
            // 
            this.txtPatPhone.Font = new System.Drawing.Font("Tajawal", 10F);
            this.txtPatPhone.Location = new System.Drawing.Point(290, 34);
            this.txtPatPhone.Size = new System.Drawing.Size(240, 30);
            // 
            // lblPatGender
            // 
            this.lblPatGender.Font = new System.Drawing.Font("Tajawal", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPatGender.Location = new System.Drawing.Point(24, 10);
            this.lblPatGender.Size = new System.Drawing.Size(240, 22);
            this.lblPatGender.Text = "الجنس";
            this.lblPatGender.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmbPatGender
            // 
            this.cmbPatGender.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPatGender.Font = new System.Drawing.Font("Tajawal", 10F);
            this.cmbPatGender.Items.AddRange(new object[] { "ذكر", "أنثى" });
            this.cmbPatGender.Location = new System.Drawing.Point(24, 34);
            this.cmbPatGender.Size = new System.Drawing.Size(240, 30);
            // 
            // lblPatBirth
            // 
            this.lblPatBirth.Font = new System.Drawing.Font("Tajawal", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPatBirth.Location = new System.Drawing.Point(560, 74);
            this.lblPatBirth.Size = new System.Drawing.Size(270, 22);
            this.lblPatBirth.Text = "تاريخ الميلاد";
            this.lblPatBirth.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // dtpPatBirth
            // 
            this.dtpPatBirth.Font = new System.Drawing.Font("Tajawal", 10F);
            this.dtpPatBirth.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpPatBirth.Location = new System.Drawing.Point(560, 98);
            this.dtpPatBirth.Size = new System.Drawing.Size(270, 30);
            // 
            // lblPatAddress
            // 
            this.lblPatAddress.Font = new System.Drawing.Font("Tajawal", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPatAddress.Location = new System.Drawing.Point(24, 74);
            this.lblPatAddress.Size = new System.Drawing.Size(506, 22);
            this.lblPatAddress.Text = "العنوان";
            this.lblPatAddress.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtPatAddress
            // 
            this.txtPatAddress.Font = new System.Drawing.Font("Tajawal", 10F);
            this.txtPatAddress.Location = new System.Drawing.Point(24, 98);
            this.txtPatAddress.Size = new System.Drawing.Size(506, 30);
            // 
            // Appointment Details Row 1
            // 
            this.lblClinic.Font = new System.Drawing.Font("Tajawal", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblClinic.Location = new System.Drawing.Point(584, 264);
            this.lblClinic.Size = new System.Drawing.Size(290, 22);
            this.lblClinic.Text = "العيادة *";
            this.lblClinic.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            this.cmbClinic.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbClinic.Font = new System.Drawing.Font("Tajawal", 10F);
            this.cmbClinic.Location = new System.Drawing.Point(584, 290);
            this.cmbClinic.Size = new System.Drawing.Size(290, 30);
            this.cmbClinic.SelectedIndexChanged += new System.EventHandler(this.cmbClinic_SelectedIndexChanged);
            // 
            this.lblDoctor.Font = new System.Drawing.Font("Tajawal", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDoctor.Location = new System.Drawing.Point(260, 264);
            this.lblDoctor.Size = new System.Drawing.Size(290, 22);
            this.lblDoctor.Text = "الطبيب *";
            this.lblDoctor.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            this.cmbDoctor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDoctor.Font = new System.Drawing.Font("Tajawal", 10F);
            this.cmbDoctor.Location = new System.Drawing.Point(260, 290);
            this.cmbDoctor.Size = new System.Drawing.Size(290, 30);
            // 
            this.lblVisitType.Font = new System.Drawing.Font("Tajawal", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblVisitType.Location = new System.Drawing.Point(24, 264);
            this.lblVisitType.Size = new System.Drawing.Size(210, 22);
            this.lblVisitType.Text = "نوع الزيارة";
            this.lblVisitType.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            this.cmbVisitType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVisitType.Font = new System.Drawing.Font("Tajawal", 10F);
            this.cmbVisitType.Items.AddRange(new object[] { "كشف عام", "متابعة", "استشارة", "طارئ" });
            this.cmbVisitType.Location = new System.Drawing.Point(24, 290);
            this.cmbVisitType.Size = new System.Drawing.Size(210, 30);
            // 
            // Row 2
            // 
            this.lblDate.Font = new System.Drawing.Font("Tajawal", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDate.Location = new System.Drawing.Point(584, 336);
            this.lblDate.Size = new System.Drawing.Size(290, 22);
            this.lblDate.Text = "تاريخ الموعد *";
            this.lblDate.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            this.dtpDate.Font = new System.Drawing.Font("Tajawal", 10F);
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDate.Location = new System.Drawing.Point(584, 362);
            this.dtpDate.Size = new System.Drawing.Size(290, 30);
            // 
            this.lblTime.Font = new System.Drawing.Font("Tajawal", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTime.Location = new System.Drawing.Point(260, 336);
            this.lblTime.Size = new System.Drawing.Size(290, 22);
            this.lblTime.Text = "وقت الموعد *";
            this.lblTime.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            this.cmbTime.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTime.Font = new System.Drawing.Font("Tajawal", 10F);
            this.cmbTime.Items.AddRange(new object[] { "08:00", "08:30", "09:00", "09:30", "10:00", "10:30", "11:00", "11:30", "12:00", "16:00", "16:30", "17:00", "17:30", "18:00", "18:30", "19:00", "19:30", "20:00" });
            this.cmbTime.Location = new System.Drawing.Point(260, 362);
            this.cmbTime.Size = new System.Drawing.Size(290, 30);
            // 
            // Row 3
            // 
            this.lblReason.Font = new System.Drawing.Font("Tajawal", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblReason.Location = new System.Drawing.Point(460, 412);
            this.lblReason.Size = new System.Drawing.Size(414, 22);
            this.lblReason.Text = "سبب الزيارة";
            this.lblReason.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            this.txtReason.Font = new System.Drawing.Font("Tajawal", 10F);
            this.txtReason.Location = new System.Drawing.Point(460, 438);
            this.txtReason.Size = new System.Drawing.Size(414, 30);
            // 
            this.lblNotes.Font = new System.Drawing.Font("Tajawal", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblNotes.Location = new System.Drawing.Point(24, 412);
            this.lblNotes.Size = new System.Drawing.Size(410, 22);
            this.lblNotes.Text = "ملاحظات إضافية";
            this.lblNotes.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            this.txtNotes.Font = new System.Drawing.Font("Tajawal", 10F);
            this.txtNotes.Location = new System.Drawing.Point(24, 438);
            this.txtNotes.Size = new System.Drawing.Size(410, 30);
            // 
            // Buttons
            // 
            this.btnSave.Location = new System.Drawing.Point(694, 500);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(180, 44);
            this.btnSave.Text = "حفظ الموعد";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            this.btnClear.Location = new System.Drawing.Point(534, 500);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(140, 44);
            this.btnClear.Text = "تفريغ الحقول";
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // AddAppointmentForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 247, 251);
            this.ClientSize = new System.Drawing.Size(908, 624);
            this.Controls.Add(this.pnlCard);
            this.Font = new System.Drawing.Font("Tajawal", 9.5F);
            this.Name = "AddAppointmentForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Load += new System.EventHandler(this.AddAppointmentForm_Load);
            this.pnlCard.ResumeLayout(false);
            this.pnlCard.PerformLayout();
            this.pnlNewPatient.ResumeLayout(false);
            this.pnlNewPatient.PerformLayout();
            this.pnlExisting.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
