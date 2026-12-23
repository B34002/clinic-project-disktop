namespace clincc.Forms.Manager
{
    partial class ManagerReportsForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlFilter;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.Panel pnlCards;
        private System.Windows.Forms.Panel cardPatients;
        private System.Windows.Forms.Label lblPatientsVal;
        private System.Windows.Forms.Label lblPatientsTitle;
        private System.Windows.Forms.Panel cardClinics;
        private System.Windows.Forms.Label lblClinicsVal;
        private System.Windows.Forms.Label lblClinicsTitle;
        private System.Windows.Forms.Panel cardEmployees;
        private System.Windows.Forms.Label lblEmployeesVal;
        private System.Windows.Forms.Label lblEmployeesTitle;
        private System.Windows.Forms.Panel cardAppointments;
        private System.Windows.Forms.Label lblAppointmentsVal;
        private System.Windows.Forms.Label lblAppointmentsTitle;
        private System.Windows.Forms.TabControl tabReports;
        private System.Windows.Forms.TabPage tabCharts;
        private System.Windows.Forms.TableLayoutPanel tlpCharts;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartClinics;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartStatuses;
        private System.Windows.Forms.TabPage tabClinics;
        private System.Windows.Forms.DataGridView dgvClinicsReport;
        private System.Windows.Forms.TabPage tabDoctors;
        private System.Windows.Forms.DataGridView dgvDoctorsReport;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartAreaClinics = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legendClinics = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartAreaStatus = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legendStatus = new System.Windows.Forms.DataVisualization.Charting.Legend();

            this.pnlFilter = new System.Windows.Forms.Panel();
            this.btnLoad = new System.Windows.Forms.Button();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblFrom = new System.Windows.Forms.Label();
            this.pnlCards = new System.Windows.Forms.Panel();
            this.cardAppointments = new System.Windows.Forms.Panel();
            this.lblAppointmentsVal = new System.Windows.Forms.Label();
            this.lblAppointmentsTitle = new System.Windows.Forms.Label();
            this.cardEmployees = new System.Windows.Forms.Panel();
            this.lblEmployeesVal = new System.Windows.Forms.Label();
            this.lblEmployeesTitle = new System.Windows.Forms.Label();
            this.cardClinics = new System.Windows.Forms.Panel();
            this.lblClinicsVal = new System.Windows.Forms.Label();
            this.lblClinicsTitle = new System.Windows.Forms.Label();
            this.cardPatients = new System.Windows.Forms.Panel();
            this.lblPatientsVal = new System.Windows.Forms.Label();
            this.lblPatientsTitle = new System.Windows.Forms.Label();
            this.tabReports = new System.Windows.Forms.TabControl();
            this.tabCharts = new System.Windows.Forms.TabPage();
            this.tlpCharts = new System.Windows.Forms.TableLayoutPanel();
            this.chartClinics = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartStatuses = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.tabClinics = new System.Windows.Forms.TabPage();
            this.dgvClinicsReport = new System.Windows.Forms.DataGridView();
            this.tabDoctors = new System.Windows.Forms.TabPage();
            this.dgvDoctorsReport = new System.Windows.Forms.DataGridView();

            this.pnlFilter.SuspendLayout();
            this.pnlCards.SuspendLayout();
            this.cardAppointments.SuspendLayout();
            this.cardEmployees.SuspendLayout();
            this.cardClinics.SuspendLayout();
            this.cardPatients.SuspendLayout();
            this.tabReports.SuspendLayout();
            this.tabCharts.SuspendLayout();
            this.tlpCharts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartClinics)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartStatuses)).BeginInit();
            this.tabClinics.SuspendLayout();
            this.tabDoctors.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClinicsReport)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoctorsReport)).EndInit();
            this.SuspendLayout();

            // pnlFilter
            this.pnlFilter.BackColor = System.Drawing.Color.White;
            this.pnlFilter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlFilter.Controls.Add(this.btnLoad);
            this.pnlFilter.Controls.Add(this.dtpTo);
            this.pnlFilter.Controls.Add(this.lblTo);
            this.pnlFilter.Controls.Add(this.dtpFrom);
            this.pnlFilter.Controls.Add(this.lblFrom);
            this.pnlFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilter.Size = new System.Drawing.Size(908, 64);

            this.lblFrom.Font = new System.Drawing.Font("Tajawal", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblFrom.Location = new System.Drawing.Point(805, 19);
            this.lblFrom.Size = new System.Drawing.Size(80, 26);
            this.lblFrom.Text = "من تاريخ:";
            this.lblFrom.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.dtpFrom.Font = new System.Drawing.Font("Tajawal", 10F);
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFrom.Location = new System.Drawing.Point(625, 17);
            this.dtpFrom.Size = new System.Drawing.Size(170, 30);

            this.lblTo.Font = new System.Drawing.Font("Tajawal", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTo.Location = new System.Drawing.Point(525, 19);
            this.lblTo.Size = new System.Drawing.Size(80, 26);
            this.lblTo.Text = "إلى تاريخ:";
            this.lblTo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.dtpTo.Font = new System.Drawing.Font("Tajawal", 10F);
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTo.Location = new System.Drawing.Point(345, 17);
            this.dtpTo.Size = new System.Drawing.Size(170, 30);

            this.btnLoad.Location = new System.Drawing.Point(18, 13);
            this.btnLoad.Size = new System.Drawing.Size(160, 36);
            this.btnLoad.Text = "عرض وتحديث التقارير";
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);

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
            this.cardPatients.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardPatients.Margin = new System.Windows.Forms.Padding(6);
            this.cardClinics.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardClinics.Margin = new System.Windows.Forms.Padding(6);
            this.cardEmployees.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardEmployees.Margin = new System.Windows.Forms.Padding(6);
            this.cardAppointments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardAppointments.Margin = new System.Windows.Forms.Padding(6);
            tlpCards.Controls.Add(this.cardAppointments, 0, 0);
            tlpCards.Controls.Add(this.cardEmployees, 1, 0);
            tlpCards.Controls.Add(this.cardClinics, 2, 0);
            tlpCards.Controls.Add(this.cardPatients, 3, 0);
            this.pnlCards.Controls.Add(tlpCards);
            this.pnlCards.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCards.Size = new System.Drawing.Size(908, 122);

            this.cardPatients.BackColor = System.Drawing.Color.FromArgb(239, 246, 255);
            this.cardPatients.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardPatients.Controls.Add(this.lblPatientsVal);
            this.cardPatients.Controls.Add(this.lblPatientsTitle);
            this.cardPatients.Location = new System.Drawing.Point(690, 12);
            this.cardPatients.Size = new System.Drawing.Size(210, 96);
            this.lblPatientsTitle.Font = new System.Drawing.Font("Tajawal", 10F, System.Drawing.FontStyle.Bold);
            this.lblPatientsTitle.ForeColor = System.Drawing.Color.FromArgb(30, 58, 138);
            this.lblPatientsTitle.Location = new System.Drawing.Point(10, 12);
            this.lblPatientsTitle.Size = new System.Drawing.Size(190, 26);
            this.lblPatientsTitle.Text = "إجمالي المرضى";
            this.lblPatientsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblPatientsVal.Font = new System.Drawing.Font("Tajawal", 22F, System.Drawing.FontStyle.Bold);
            this.lblPatientsVal.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.lblPatientsVal.Location = new System.Drawing.Point(10, 42);
            this.lblPatientsVal.Size = new System.Drawing.Size(190, 44);
            this.lblPatientsVal.Text = "0";
            this.lblPatientsVal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.cardClinics.BackColor = System.Drawing.Color.FromArgb(240, 249, 255);
            this.cardClinics.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardClinics.Controls.Add(this.lblClinicsVal);
            this.cardClinics.Controls.Add(this.lblClinicsTitle);
            this.cardClinics.Location = new System.Drawing.Point(464, 12);
            this.cardClinics.Size = new System.Drawing.Size(210, 96);
            this.lblClinicsTitle.Font = new System.Drawing.Font("Tajawal", 10F, System.Drawing.FontStyle.Bold);
            this.lblClinicsTitle.ForeColor = System.Drawing.Color.FromArgb(3, 105, 161);
            this.lblClinicsTitle.Location = new System.Drawing.Point(10, 12);
            this.lblClinicsTitle.Size = new System.Drawing.Size(190, 26);
            this.lblClinicsTitle.Text = "العيادات النشطة";
            this.lblClinicsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblClinicsVal.Font = new System.Drawing.Font("Tajawal", 22F, System.Drawing.FontStyle.Bold);
            this.lblClinicsVal.ForeColor = System.Drawing.Color.FromArgb(14, 165, 233);
            this.lblClinicsVal.Location = new System.Drawing.Point(10, 42);
            this.lblClinicsVal.Size = new System.Drawing.Size(190, 44);
            this.lblClinicsVal.Text = "0";
            this.lblClinicsVal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.cardEmployees.BackColor = System.Drawing.Color.FromArgb(255, 251, 235);
            this.cardEmployees.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardEmployees.Controls.Add(this.lblEmployeesVal);
            this.cardEmployees.Controls.Add(this.lblEmployeesTitle);
            this.cardEmployees.Location = new System.Drawing.Point(238, 12);
            this.cardEmployees.Size = new System.Drawing.Size(210, 96);
            this.lblEmployeesTitle.Font = new System.Drawing.Font("Tajawal", 10F, System.Drawing.FontStyle.Bold);
            this.lblEmployeesTitle.ForeColor = System.Drawing.Color.FromArgb(180, 83, 9);
            this.lblEmployeesTitle.Location = new System.Drawing.Point(10, 12);
            this.lblEmployeesTitle.Size = new System.Drawing.Size(190, 26);
            this.lblEmployeesTitle.Text = "إجمالي الموظفين";
            this.lblEmployeesTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblEmployeesVal.Font = new System.Drawing.Font("Tajawal", 22F, System.Drawing.FontStyle.Bold);
            this.lblEmployeesVal.ForeColor = System.Drawing.Color.FromArgb(245, 158, 11);
            this.lblEmployeesVal.Location = new System.Drawing.Point(10, 42);
            this.lblEmployeesVal.Size = new System.Drawing.Size(190, 44);
            this.lblEmployeesVal.Text = "0";
            this.lblEmployeesVal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.cardAppointments.BackColor = System.Drawing.Color.FromArgb(236, 253, 245);
            this.cardAppointments.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardAppointments.Controls.Add(this.lblAppointmentsVal);
            this.cardAppointments.Controls.Add(this.lblAppointmentsTitle);
            this.cardAppointments.Location = new System.Drawing.Point(12, 12);
            this.cardAppointments.Size = new System.Drawing.Size(210, 96);
            this.lblAppointmentsTitle.Font = new System.Drawing.Font("Tajawal", 10F, System.Drawing.FontStyle.Bold);
            this.lblAppointmentsTitle.ForeColor = System.Drawing.Color.FromArgb(4, 120, 87);
            this.lblAppointmentsTitle.Location = new System.Drawing.Point(10, 12);
            this.lblAppointmentsTitle.Size = new System.Drawing.Size(190, 26);
            this.lblAppointmentsTitle.Text = "المواعيد خلال الفترة";
            this.lblAppointmentsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblAppointmentsVal.Font = new System.Drawing.Font("Tajawal", 22F, System.Drawing.FontStyle.Bold);
            this.lblAppointmentsVal.ForeColor = System.Drawing.Color.FromArgb(16, 185, 129);
            this.lblAppointmentsVal.Location = new System.Drawing.Point(10, 42);
            this.lblAppointmentsVal.Size = new System.Drawing.Size(190, 44);
            this.lblAppointmentsVal.Text = "0";
            this.lblAppointmentsVal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // tabReports
            this.tabReports.Controls.Add(this.tabCharts);
            this.tabReports.Controls.Add(this.tabClinics);
            this.tabReports.Controls.Add(this.tabDoctors);
            this.tabReports.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabReports.Font = new System.Drawing.Font("Tajawal", 10F, System.Drawing.FontStyle.Bold);

            // tabCharts
            this.tabCharts.BackColor = System.Drawing.Color.White;
            this.tabCharts.Controls.Add(this.tlpCharts);
            this.tabCharts.Padding = new System.Windows.Forms.Padding(12);
            this.tabCharts.Text = "المخططات الإحصائية";

            this.tlpCharts.ColumnCount = 2;
            this.tlpCharts.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55F));
            this.tlpCharts.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this.tlpCharts.Controls.Add(this.chartClinics, 0, 0);
            this.tlpCharts.Controls.Add(this.chartStatuses, 1, 0);
            this.tlpCharts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpCharts.RowCount = 1;
            this.tlpCharts.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

            chartAreaClinics.Name = "MainArea";
            this.chartClinics.ChartAreas.Add(chartAreaClinics);
            legendClinics.Name = "Legend1";
            this.chartClinics.Legends.Add(legendClinics);
            this.chartClinics.Dock = System.Windows.Forms.DockStyle.Fill;

            chartAreaStatus.Name = "StatusArea";
            this.chartStatuses.ChartAreas.Add(chartAreaStatus);
            legendStatus.Name = "Legend2";
            this.chartStatuses.Legends.Add(legendStatus);
            this.chartStatuses.Dock = System.Windows.Forms.DockStyle.Fill;

            // tabClinics
            this.tabClinics.BackColor = System.Drawing.Color.White;
            this.tabClinics.Controls.Add(this.dgvClinicsReport);
            this.tabClinics.Padding = new System.Windows.Forms.Padding(12);
            this.tabClinics.Text = "تقرير المواعيد حسب العيادة";
            this.dgvClinicsReport.Dock = System.Windows.Forms.DockStyle.Fill;

            // tabDoctors
            this.tabDoctors.BackColor = System.Drawing.Color.White;
            this.tabDoctors.Controls.Add(this.dgvDoctorsReport);
            this.tabDoctors.Padding = new System.Windows.Forms.Padding(12);
            this.tabDoctors.Text = "تقرير أداء الأطباء والمختبر";
            this.dgvDoctorsReport.Dock = System.Windows.Forms.DockStyle.Fill;

            // ManagerReportsForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(244, 248, 253);
            this.ClientSize = new System.Drawing.Size(908, 624);
            this.Controls.Add(this.tabReports);
            this.Controls.Add(this.pnlCards);
            this.Controls.Add(this.pnlFilter);
            this.Font = new System.Drawing.Font("Tajawal", 9.5F);
            this.Name = "ManagerReportsForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Load += new System.EventHandler(this.ManagerReportsForm_Load);

            this.pnlFilter.ResumeLayout(false);
            this.pnlCards.ResumeLayout(false);
            this.cardAppointments.ResumeLayout(false);
            this.cardEmployees.ResumeLayout(false);
            this.cardClinics.ResumeLayout(false);
            this.cardPatients.ResumeLayout(false);
            this.tabReports.ResumeLayout(false);
            this.tabCharts.ResumeLayout(false);
            this.tlpCharts.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartClinics)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartStatuses)).EndInit();
            this.tabClinics.ResumeLayout(false);
            this.tabDoctors.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvClinicsReport)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoctorsReport)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
