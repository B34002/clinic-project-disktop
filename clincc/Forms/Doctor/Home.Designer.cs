namespace clincc.Forms.Doctor
{
    partial class Home
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlCards;
        private System.Windows.Forms.Panel cardTotal;
        private System.Windows.Forms.Label lblTotalVal;
        private System.Windows.Forms.Label lblTotalTitle;
        private System.Windows.Forms.Panel cardWait;
        private System.Windows.Forms.Label lblWaitVal;
        private System.Windows.Forms.Label lblWaitTitle;
        private System.Windows.Forms.Panel cardDone;
        private System.Windows.Forms.Label lblDoneVal;
        private System.Windows.Forms.Label lblDoneTitle;
        private System.Windows.Forms.Panel cardPendingLab;
        private System.Windows.Forms.Label lblLabVal;
        private System.Windows.Forms.Label lblLabTitle;
        private System.Windows.Forms.Panel pnlTableCard;
        private System.Windows.Forms.Label lblTableTitle;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblStatusFilter;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Panel pnlToast;
        private System.Windows.Forms.Label lblToast;
        private System.Windows.Forms.Timer timerToast;
        private System.Windows.Forms.DataGridView home_dataGridView;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlCards = new System.Windows.Forms.Panel();
            this.cardPendingLab = new System.Windows.Forms.Panel();
            this.lblLabVal = new System.Windows.Forms.Label();
            this.lblLabTitle = new System.Windows.Forms.Label();
            this.cardDone = new System.Windows.Forms.Panel();
            this.lblDoneVal = new System.Windows.Forms.Label();
            this.lblDoneTitle = new System.Windows.Forms.Label();
            this.cardWait = new System.Windows.Forms.Panel();
            this.lblWaitVal = new System.Windows.Forms.Label();
            this.lblWaitTitle = new System.Windows.Forms.Label();
            this.cardTotal = new System.Windows.Forms.Panel();
            this.lblTotalVal = new System.Windows.Forms.Label();
            this.lblTotalTitle = new System.Windows.Forms.Label();
            this.pnlTableCard = new System.Windows.Forms.Panel();
            this.pnlToast = new System.Windows.Forms.Panel();
            this.lblToast = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.lblStatusFilter = new System.Windows.Forms.Label();
            this.lblTableTitle = new System.Windows.Forms.Label();
            this.home_dataGridView = new System.Windows.Forms.DataGridView();
            this.timerToast = new System.Windows.Forms.Timer(this.components);

            this.pnlCards.SuspendLayout();
            this.cardPendingLab.SuspendLayout();
            this.cardDone.SuspendLayout();
            this.cardWait.SuspendLayout();
            this.cardTotal.SuspendLayout();
            this.pnlTableCard.SuspendLayout();
            this.pnlToast.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.home_dataGridView)).BeginInit();
            this.SuspendLayout();

            // pnlCards (توزيع 4 بطاقات إحصائية بالتساوي على كامل العرض 25% لكل بطاقة)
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
            this.cardWait.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardWait.Margin = new System.Windows.Forms.Padding(6);
            this.cardDone.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardDone.Margin = new System.Windows.Forms.Padding(6);
            this.cardPendingLab.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardPendingLab.Margin = new System.Windows.Forms.Padding(6);
            tlpCards.Controls.Add(this.cardPendingLab, 0, 0);
            tlpCards.Controls.Add(this.cardDone, 1, 0);
            tlpCards.Controls.Add(this.cardWait, 2, 0);
            tlpCards.Controls.Add(this.cardTotal, 3, 0);
            this.pnlCards.Controls.Add(tlpCards);
            this.pnlCards.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCards.Size = new System.Drawing.Size(908, 122);

            // cardTotal
            this.cardTotal.BackColor = System.Drawing.Color.FromArgb(239, 246, 255);
            this.cardTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardTotal.Controls.Add(this.lblTotalVal);
            this.cardTotal.Controls.Add(this.lblTotalTitle);
            this.cardTotal.Location = new System.Drawing.Point(690, 12);
            this.cardTotal.Size = new System.Drawing.Size(210, 96);
            this.lblTotalTitle.Font = new System.Drawing.Font("Tajawal", 10F, System.Drawing.FontStyle.Bold);
            this.lblTotalTitle.ForeColor = System.Drawing.Color.FromArgb(30, 58, 138);
            this.lblTotalTitle.Location = new System.Drawing.Point(10, 12);
            this.lblTotalTitle.Size = new System.Drawing.Size(190, 26);
            this.lblTotalTitle.Text = "مواعيد اليوم";
            this.lblTotalTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblTotalVal.Font = new System.Drawing.Font("Tajawal", 22F, System.Drawing.FontStyle.Bold);
            this.lblTotalVal.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.lblTotalVal.Location = new System.Drawing.Point(10, 42);
            this.lblTotalVal.Size = new System.Drawing.Size(190, 44);
            this.lblTotalVal.Text = "0";
            this.lblTotalVal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // cardWait
            this.cardWait.BackColor = System.Drawing.Color.FromArgb(255, 251, 235);
            this.cardWait.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardWait.Controls.Add(this.lblWaitVal);
            this.cardWait.Controls.Add(this.lblWaitTitle);
            this.cardWait.Location = new System.Drawing.Point(464, 12);
            this.cardWait.Size = new System.Drawing.Size(210, 96);
            this.lblWaitTitle.Font = new System.Drawing.Font("Tajawal", 10F, System.Drawing.FontStyle.Bold);
            this.lblWaitTitle.ForeColor = System.Drawing.Color.FromArgb(180, 83, 9);
            this.lblWaitTitle.Location = new System.Drawing.Point(10, 12);
            this.lblWaitTitle.Size = new System.Drawing.Size(190, 26);
            this.lblWaitTitle.Text = "المرضى المنتظرون";
            this.lblWaitTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblWaitVal.Font = new System.Drawing.Font("Tajawal", 22F, System.Drawing.FontStyle.Bold);
            this.lblWaitVal.ForeColor = System.Drawing.Color.FromArgb(245, 158, 11);
            this.lblWaitVal.Location = new System.Drawing.Point(10, 42);
            this.lblWaitVal.Size = new System.Drawing.Size(190, 44);
            this.lblWaitVal.Text = "0";
            this.lblWaitVal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // cardDone
            this.cardDone.BackColor = System.Drawing.Color.FromArgb(236, 253, 245);
            this.cardDone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardDone.Controls.Add(this.lblDoneVal);
            this.cardDone.Controls.Add(this.lblDoneTitle);
            this.cardDone.Location = new System.Drawing.Point(238, 12);
            this.cardDone.Size = new System.Drawing.Size(210, 96);
            this.lblDoneTitle.Font = new System.Drawing.Font("Tajawal", 10F, System.Drawing.FontStyle.Bold);
            this.lblDoneTitle.ForeColor = System.Drawing.Color.FromArgb(4, 120, 87);
            this.lblDoneTitle.Location = new System.Drawing.Point(10, 12);
            this.lblDoneTitle.Size = new System.Drawing.Size(190, 26);
            this.lblDoneTitle.Text = "الحالات المكتملة";
            this.lblDoneTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblDoneVal.Font = new System.Drawing.Font("Tajawal", 22F, System.Drawing.FontStyle.Bold);
            this.lblDoneVal.ForeColor = System.Drawing.Color.FromArgb(16, 185, 129);
            this.lblDoneVal.Location = new System.Drawing.Point(10, 42);
            this.lblDoneVal.Size = new System.Drawing.Size(190, 44);
            this.lblDoneVal.Text = "0";
            this.lblDoneVal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // cardPendingLab
            this.cardPendingLab.BackColor = System.Drawing.Color.FromArgb(240, 249, 255);
            this.cardPendingLab.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardPendingLab.Controls.Add(this.lblLabVal);
            this.cardPendingLab.Controls.Add(this.lblLabTitle);
            this.cardPendingLab.Location = new System.Drawing.Point(12, 12);
            this.cardPendingLab.Size = new System.Drawing.Size(210, 96);
            this.lblLabTitle.Font = new System.Drawing.Font("Tajawal", 10F, System.Drawing.FontStyle.Bold);
            this.lblLabTitle.ForeColor = System.Drawing.Color.FromArgb(3, 105, 161);
            this.lblLabTitle.Location = new System.Drawing.Point(10, 12);
            this.lblLabTitle.Size = new System.Drawing.Size(190, 26);
            this.lblLabTitle.Text = "فحوصات بانتظار النتيجة";
            this.lblLabTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblLabVal.Font = new System.Drawing.Font("Tajawal", 22F, System.Drawing.FontStyle.Bold);
            this.lblLabVal.ForeColor = System.Drawing.Color.FromArgb(14, 165, 233);
            this.lblLabVal.Location = new System.Drawing.Point(10, 42);
            this.lblLabVal.Size = new System.Drawing.Size(190, 44);
            this.lblLabVal.Text = "0";
            this.lblLabVal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // pnlTableCard
            this.pnlTableCard.BackColor = System.Drawing.Color.White;
            this.pnlTableCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTableCard.Controls.Add(this.home_dataGridView);
            this.pnlTableCard.Controls.Add(this.pnlToast);
            this.pnlTableCard.Controls.Add(this.btnRefresh);
            this.pnlTableCard.Controls.Add(this.cmbStatus);
            this.pnlTableCard.Controls.Add(this.lblStatusFilter);
            this.pnlTableCard.Controls.Add(this.txtSearch);
            this.pnlTableCard.Controls.Add(this.lblSearch);
            this.pnlTableCard.Controls.Add(this.lblTableTitle);
            this.pnlTableCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTableCard.Location = new System.Drawing.Point(0, 122);
            this.pnlTableCard.Padding = new System.Windows.Forms.Padding(16);
            this.pnlTableCard.Size = new System.Drawing.Size(908, 502);

            // lblTableTitle
            this.lblTableTitle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTableTitle.Font = new System.Drawing.Font("Tajawal", 12.5F, System.Drawing.FontStyle.Bold);
            this.lblTableTitle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblTableTitle.Location = new System.Drawing.Point(710, 14);
            this.lblTableTitle.Size = new System.Drawing.Size(180, 32);
            this.lblTableTitle.Text = "مواعيد اليوم";
            this.lblTableTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // lblSearch & txtSearch (بحث فوري مع كل حرف)
            this.lblSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSearch.Font = new System.Drawing.Font("Tajawal", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSearch.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblSearch.Location = new System.Drawing.Point(620, 16);
            this.lblSearch.Size = new System.Drawing.Size(76, 28);
            this.lblSearch.Text = "بحث فوري:";
            this.lblSearch.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.txtSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearch.Font = new System.Drawing.Font("Tajawal", 10F);
            this.txtSearch.Location = new System.Drawing.Point(416, 16);
            this.txtSearch.Size = new System.Drawing.Size(200, 30);
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);

            // lblStatusFilter & cmbStatus (تصفية فورية حسب حالة الموعد)
            this.lblStatusFilter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStatusFilter.Font = new System.Drawing.Font("Tajawal", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblStatusFilter.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblStatusFilter.Location = new System.Drawing.Point(320, 16);
            this.lblStatusFilter.Size = new System.Drawing.Size(88, 28);
            this.lblStatusFilter.Text = "حالة الموعد:";
            this.lblStatusFilter.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.cmbStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.Font = new System.Drawing.Font("Tajawal", 10F);
            this.cmbStatus.Items.AddRange(new object[] { "الكل", "منتظر", "قيد الفحص", "مكتمل", "ملغي" });
            this.cmbStatus.Location = new System.Drawing.Point(160, 16);
            this.cmbStatus.Size = new System.Drawing.Size(154, 30);
            this.cmbStatus.SelectedIndexChanged += new System.EventHandler(this.cmbStatus_SelectedIndexChanged);
            this.cmbStatus.SelectionChangeCommitted += new System.EventHandler(this.cmbStatus_SelectedIndexChanged);

            // btnRefresh
            this.btnRefresh.Location = new System.Drawing.Point(16, 13);
            this.btnRefresh.Size = new System.Drawing.Size(116, 35);
            this.btnRefresh.Text = "تحديث";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            // pnlToast (رسالة تنبيهية أنيقة تختفي تلقائياً)
            this.pnlToast.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlToast.BackColor = System.Drawing.Color.FromArgb(236, 253, 245);
            this.pnlToast.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlToast.Controls.Add(this.lblToast);
            this.pnlToast.Location = new System.Drawing.Point(16, 56);
            this.pnlToast.Size = new System.Drawing.Size(874, 34);
            this.pnlToast.Visible = false;

            this.lblToast.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblToast.Font = new System.Drawing.Font("Tajawal", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblToast.ForeColor = System.Drawing.Color.FromArgb(4, 120, 87);
            this.lblToast.Text = "✓ تم تحديث البيانات بنجاح";
            this.lblToast.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // home_dataGridView
            this.home_dataGridView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.home_dataGridView.Location = new System.Drawing.Point(16, 98);
            this.home_dataGridView.Size = new System.Drawing.Size(874, 386);
            this.home_dataGridView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.home_dataGridView_CellContentClick);

            // timerToast
            this.timerToast.Interval = 3000;
            this.timerToast.Tick += new System.EventHandler(this.timerToast_Tick);

            // Home
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 248, 253);
            this.ClientSize = new System.Drawing.Size(908, 624);
            this.Controls.Add(this.pnlTableCard);
            this.Controls.Add(this.pnlCards);
            this.Font = new System.Drawing.Font("Tajawal", 9.5F);
            this.Name = "Home";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Load += new System.EventHandler(this.Home_Load);

            this.pnlCards.ResumeLayout(false);
            this.cardPendingLab.ResumeLayout(false);
            this.cardDone.ResumeLayout(false);
            this.cardWait.ResumeLayout(false);
            this.cardTotal.ResumeLayout(false);
            this.pnlTableCard.ResumeLayout(false);
            this.pnlTableCard.PerformLayout();
            this.pnlToast.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.home_dataGridView)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
