namespace clincc.Forms.Reception
{
    partial class ReceptionHomeForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlCards;
        private System.Windows.Forms.Panel cardTotal;
        private System.Windows.Forms.Label lblTotalValue;
        private System.Windows.Forms.Label lblTotalTitle;
        private System.Windows.Forms.Panel cardWaiting;
        private System.Windows.Forms.Label lblWaitingValue;
        private System.Windows.Forms.Label lblWaitingTitle;
        private System.Windows.Forms.Panel cardDone;
        private System.Windows.Forms.Label lblDoneValue;
        private System.Windows.Forms.Label lblDoneTitle;
        private System.Windows.Forms.Panel cardPatients;
        private System.Windows.Forms.Label lblPatientsValue;
        private System.Windows.Forms.Label lblPatientsTitle;
        private System.Windows.Forms.Panel pnlTableCard;
        private System.Windows.Forms.Label lblTableTitle;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnNewAppointment;
        private System.Windows.Forms.DataGridView dgvToday;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlCards = new System.Windows.Forms.Panel();
            this.cardPatients = new System.Windows.Forms.Panel();
            this.lblPatientsValue = new System.Windows.Forms.Label();
            this.lblPatientsTitle = new System.Windows.Forms.Label();
            this.cardDone = new System.Windows.Forms.Panel();
            this.lblDoneValue = new System.Windows.Forms.Label();
            this.lblDoneTitle = new System.Windows.Forms.Label();
            this.cardWaiting = new System.Windows.Forms.Panel();
            this.lblWaitingValue = new System.Windows.Forms.Label();
            this.lblWaitingTitle = new System.Windows.Forms.Label();
            this.cardTotal = new System.Windows.Forms.Panel();
            this.lblTotalValue = new System.Windows.Forms.Label();
            this.lblTotalTitle = new System.Windows.Forms.Label();
            this.pnlTableCard = new System.Windows.Forms.Panel();
            this.btnNewAppointment = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblTableTitle = new System.Windows.Forms.Label();
            this.dgvToday = new System.Windows.Forms.DataGridView();
            this.pnlCards.SuspendLayout();
            this.cardPatients.SuspendLayout();
            this.cardDone.SuspendLayout();
            this.cardWaiting.SuspendLayout();
            this.cardTotal.SuspendLayout();
            this.pnlTableCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvToday)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlCards (توزيع 4 بطاقات إحصائية بالتساوي على كامل العرض)
            var tlpCards = new System.Windows.Forms.TableLayoutPanel();
            tlpCards.ColumnCount = 4;
            tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            tlpCards.RowCount = 1;
            tlpCards.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tlpCards.Dock = System.Windows.Forms.DockStyle.Fill;
            tlpCards.Padding = new System.Windows.Forms.Padding(8, 10, 8, 10);
            this.cardTotal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardTotal.Margin = new System.Windows.Forms.Padding(6);
            this.cardWaiting.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardWaiting.Margin = new System.Windows.Forms.Padding(6);
            this.cardDone.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardDone.Margin = new System.Windows.Forms.Padding(6);
            this.cardPatients.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardPatients.Margin = new System.Windows.Forms.Padding(6);
            tlpCards.Controls.Add(this.cardPatients, 0, 0);
            tlpCards.Controls.Add(this.cardDone, 1, 0);
            tlpCards.Controls.Add(this.cardWaiting, 2, 0);
            tlpCards.Controls.Add(this.cardTotal, 3, 0);
            this.pnlCards.Controls.Add(tlpCards);
            this.pnlCards.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCards.Location = new System.Drawing.Point(0, 0);
            this.pnlCards.Name = "pnlCards";
            this.pnlCards.Size = new System.Drawing.Size(908, 128);
            this.pnlCards.TabIndex = 0;
            // 
            // cardTotal
            // 
            this.cardTotal.BackColor = System.Drawing.Color.White;
            this.cardTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardTotal.Controls.Add(this.lblTotalValue);
            this.cardTotal.Controls.Add(this.lblTotalTitle);
            this.cardTotal.Location = new System.Drawing.Point(690, 12);
            this.cardTotal.Name = "cardTotal";
            this.cardTotal.Size = new System.Drawing.Size(210, 100);
            this.cardTotal.TabIndex = 0;
            // 
            // lblTotalTitle
            // 
            this.lblTotalTitle.Font = new System.Drawing.Font("Tajawal", 10F, System.Drawing.FontStyle.Bold);
            this.lblTotalTitle.ForeColor = System.Drawing.Color.FromArgb(96, 125, 139);
            this.lblTotalTitle.Location = new System.Drawing.Point(10, 14);
            this.lblTotalTitle.Name = "lblTotalTitle";
            this.lblTotalTitle.Size = new System.Drawing.Size(190, 26);
            this.lblTotalTitle.Text = "مواعيد اليوم";
            this.lblTotalTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTotalValue
            // 
            this.lblTotalValue.Font = new System.Drawing.Font("Tajawal", 22F, System.Drawing.FontStyle.Bold);
            this.lblTotalValue.ForeColor = System.Drawing.Color.FromArgb(25, 118, 210);
            this.lblTotalValue.Location = new System.Drawing.Point(10, 44);
            this.lblTotalValue.Name = "lblTotalValue";
            this.lblTotalValue.Size = new System.Drawing.Size(190, 44);
            this.lblTotalValue.Text = "0";
            this.lblTotalValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cardWaiting
            // 
            this.cardWaiting.BackColor = System.Drawing.Color.White;
            this.cardWaiting.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardWaiting.Controls.Add(this.lblWaitingValue);
            this.cardWaiting.Controls.Add(this.lblWaitingTitle);
            this.cardWaiting.Location = new System.Drawing.Point(464, 12);
            this.cardWaiting.Name = "cardWaiting";
            this.cardWaiting.Size = new System.Drawing.Size(210, 100);
            this.cardWaiting.TabIndex = 1;
            // 
            // lblWaitingTitle
            // 
            this.lblWaitingTitle.Font = new System.Drawing.Font("Tajawal", 10F, System.Drawing.FontStyle.Bold);
            this.lblWaitingTitle.ForeColor = System.Drawing.Color.FromArgb(96, 125, 139);
            this.lblWaitingTitle.Location = new System.Drawing.Point(10, 14);
            this.lblWaitingTitle.Name = "lblWaitingTitle";
            this.lblWaitingTitle.Size = new System.Drawing.Size(190, 26);
            this.lblWaitingTitle.Text = "بانتظار الدخول";
            this.lblWaitingTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblWaitingValue
            // 
            this.lblWaitingValue.Font = new System.Drawing.Font("Tajawal", 22F, System.Drawing.FontStyle.Bold);
            this.lblWaitingValue.ForeColor = System.Drawing.Color.FromArgb(237, 108, 2);
            this.lblWaitingValue.Location = new System.Drawing.Point(10, 44);
            this.lblWaitingValue.Name = "lblWaitingValue";
            this.lblWaitingValue.Size = new System.Drawing.Size(190, 44);
            this.lblWaitingValue.Text = "0";
            this.lblWaitingValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cardDone
            // 
            this.cardDone.BackColor = System.Drawing.Color.White;
            this.cardDone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardDone.Controls.Add(this.lblDoneValue);
            this.cardDone.Controls.Add(this.lblDoneTitle);
            this.cardDone.Location = new System.Drawing.Point(238, 12);
            this.cardDone.Name = "cardDone";
            this.cardDone.Size = new System.Drawing.Size(210, 100);
            this.cardDone.TabIndex = 2;
            // 
            // lblDoneTitle
            // 
            this.lblDoneTitle.Font = new System.Drawing.Font("Tajawal", 10F, System.Drawing.FontStyle.Bold);
            this.lblDoneTitle.ForeColor = System.Drawing.Color.FromArgb(96, 125, 139);
            this.lblDoneTitle.Location = new System.Drawing.Point(10, 14);
            this.lblDoneTitle.Name = "lblDoneTitle";
            this.lblDoneTitle.Size = new System.Drawing.Size(190, 26);
            this.lblDoneTitle.Text = "مواعيد مكتملة اليوم";
            this.lblDoneTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblDoneValue
            // 
            this.lblDoneValue.Font = new System.Drawing.Font("Tajawal", 22F, System.Drawing.FontStyle.Bold);
            this.lblDoneValue.ForeColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.lblDoneValue.Location = new System.Drawing.Point(10, 44);
            this.lblDoneValue.Name = "lblDoneValue";
            this.lblDoneValue.Size = new System.Drawing.Size(190, 44);
            this.lblDoneValue.Text = "0";
            this.lblDoneValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cardPatients
            // 
            this.cardPatients.BackColor = System.Drawing.Color.White;
            this.cardPatients.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardPatients.Controls.Add(this.lblPatientsValue);
            this.cardPatients.Controls.Add(this.lblPatientsTitle);
            this.cardPatients.Location = new System.Drawing.Point(12, 12);
            this.cardPatients.Name = "cardPatients";
            this.cardPatients.Size = new System.Drawing.Size(210, 100);
            this.cardPatients.TabIndex = 3;
            // 
            // lblPatientsTitle
            // 
            this.lblPatientsTitle.Font = new System.Drawing.Font("Tajawal", 10F, System.Drawing.FontStyle.Bold);
            this.lblPatientsTitle.ForeColor = System.Drawing.Color.FromArgb(96, 125, 139);
            this.lblPatientsTitle.Location = new System.Drawing.Point(10, 14);
            this.lblPatientsTitle.Name = "lblPatientsTitle";
            this.lblPatientsTitle.Size = new System.Drawing.Size(190, 26);
            this.lblPatientsTitle.Text = "إجمالي المرضى المسجلين";
            this.lblPatientsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblPatientsValue
            // 
            this.lblPatientsValue.Font = new System.Drawing.Font("Tajawal", 22F, System.Drawing.FontStyle.Bold);
            this.lblPatientsValue.ForeColor = System.Drawing.Color.FromArgb(13, 71, 161);
            this.lblPatientsValue.Location = new System.Drawing.Point(10, 44);
            this.lblPatientsValue.Name = "lblPatientsValue";
            this.lblPatientsValue.Size = new System.Drawing.Size(190, 44);
            this.lblPatientsValue.Text = "0";
            this.lblPatientsValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlTableCard
            // 
            this.pnlTableCard.BackColor = System.Drawing.Color.White;
            this.pnlTableCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTableCard.Controls.Add(this.dgvToday);
            this.pnlTableCard.Controls.Add(this.btnRefresh);
            this.pnlTableCard.Controls.Add(this.btnNewAppointment);
            this.pnlTableCard.Controls.Add(this.lblTableTitle);
            this.pnlTableCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTableCard.Location = new System.Drawing.Point(0, 128);
            this.pnlTableCard.Name = "pnlTableCard";
            this.pnlTableCard.Padding = new System.Windows.Forms.Padding(16);
            this.pnlTableCard.Size = new System.Drawing.Size(908, 496);
            this.pnlTableCard.TabIndex = 1;
            // 
            // lblTableTitle
            // 
            this.lblTableTitle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTableTitle.Font = new System.Drawing.Font("Tajawal", 12.5F, System.Drawing.FontStyle.Bold);
            this.lblTableTitle.ForeColor = System.Drawing.Color.FromArgb(38, 50, 56);
            this.lblTableTitle.Location = new System.Drawing.Point(620, 14);
            this.lblTableTitle.Name = "lblTableTitle";
            this.lblTableTitle.Size = new System.Drawing.Size(270, 32);
            this.lblTableTitle.Text = "جدول مواعيد اليوم";
            this.lblTableTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnNewAppointment
            // 
            this.btnNewAppointment.Location = new System.Drawing.Point(16, 12);
            this.btnNewAppointment.Name = "btnNewAppointment";
            this.btnNewAppointment.Size = new System.Drawing.Size(150, 36);
            this.btnNewAppointment.TabIndex = 1;
            this.btnNewAppointment.Text = "+ حجز موعد جديد";
            this.btnNewAppointment.Click += new System.EventHandler(this.btnNewAppointment_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(176, 12);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(100, 36);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Text = "تحديث";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // dgvToday
            // 
            this.dgvToday.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvToday.Location = new System.Drawing.Point(16, 60);
            this.dgvToday.Name = "dgvToday";
            this.dgvToday.Size = new System.Drawing.Size(874, 418);
            this.dgvToday.TabIndex = 3;
            // 
            // ReceptionHomeForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 247, 251);
            this.ClientSize = new System.Drawing.Size(908, 624);
            this.Controls.Add(this.pnlTableCard);
            this.Controls.Add(this.pnlCards);
            this.Font = new System.Drawing.Font("Tajawal", 9.5F);
            this.Name = "ReceptionHomeForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Load += new System.EventHandler(this.ReceptionHomeForm_Load);
            this.pnlCards.ResumeLayout(false);
            this.cardPatients.ResumeLayout(false);
            this.cardDone.ResumeLayout(false);
            this.cardWaiting.ResumeLayout(false);
            this.cardTotal.ResumeLayout(false);
            this.pnlTableCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvToday)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
