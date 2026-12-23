using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using clincc.Controllers;
using clincc.Core;

namespace clincc.Forms.Manager
{
    /// <summary>
    /// واجهة تقارير المدير والمخططات الإحصائية (Singleton)
    /// </summary>
    public partial class ManagerReportsForm : Form
    {
        private static ManagerReportsForm _instance;
        private readonly ManagerController _controller = new ManagerController();

        public static ManagerReportsForm GetInstance()
        {
            if (_instance == null || _instance.IsDisposed)
            {
                _instance = new ManagerReportsForm();
            }
            return _instance;
        }

        public ManagerReportsForm()
        {
            InitializeComponent();
            UITheme.StylePrimaryButton(btnLoad, Properties.Resources.refresh);
            UITheme.StyleDataGrid(dgvClinicsReport);
            UITheme.StyleDataGrid(dgvDoctorsReport);
            UITheme.ApplyRtl(this);
        }

        private void ManagerReportsForm_Load(object sender, EventArgs e)
        {
            dtpFrom.Value = DateTime.Today.AddDays(-30);
            dtpTo.Value = DateTime.Today.AddDays(1);
            LoadReports();
        }

        public void LoadReports()
        {
            try
            {
                DataRow summary = _controller.GetDashboardSummary(dtpFrom.Value, dtpTo.Value);
                lblPatientsVal.Text = summary["TotalPatients"].ToString();
                lblClinicsVal.Text = summary["TotalClinics"].ToString();
                lblEmployeesVal.Text = summary["TotalEmployees"].ToString();
                lblAppointmentsVal.Text = summary["PeriodAppointments"].ToString();

                DataTable clinicsDt = _controller.GetClinicAppointmentsReport(dtpFrom.Value, dtpTo.Value);
                dgvClinicsReport.DataSource = clinicsDt;
                if (dgvClinicsReport.Columns.Contains("ClinicName")) dgvClinicsReport.Columns["ClinicName"].HeaderText = "اسم العيادة";
                if (dgvClinicsReport.Columns.Contains("TotalAppointments")) dgvClinicsReport.Columns["TotalAppointments"].HeaderText = "الإجمالي";
                if (dgvClinicsReport.Columns.Contains("WaitingCount")) dgvClinicsReport.Columns["WaitingCount"].HeaderText = "منتظر";
                if (dgvClinicsReport.Columns.Contains("InProgressCount")) dgvClinicsReport.Columns["InProgressCount"].HeaderText = "قيد الفحص";
                if (dgvClinicsReport.Columns.Contains("CompletedCount")) dgvClinicsReport.Columns["CompletedCount"].HeaderText = "مكتمل";
                if (dgvClinicsReport.Columns.Contains("CancelledCount")) dgvClinicsReport.Columns["CancelledCount"].HeaderText = "ملغي";

                dgvDoctorsReport.DataSource = _controller.GetDoctorPerformanceReport(dtpFrom.Value, dtpTo.Value);
                if (dgvDoctorsReport.Columns.Contains("DoctorName")) dgvDoctorsReport.Columns["DoctorName"].HeaderText = "الطبيب";
                if (dgvDoctorsReport.Columns.Contains("ClinicName")) dgvDoctorsReport.Columns["ClinicName"].HeaderText = "العيادة";
                if (dgvDoctorsReport.Columns.Contains("TotalAppointments")) dgvDoctorsReport.Columns["TotalAppointments"].HeaderText = "إجمالي المواعيد";
                if (dgvDoctorsReport.Columns.Contains("CompletedAppointments")) dgvDoctorsReport.Columns["CompletedAppointments"].HeaderText = "المكتملة";
                if (dgvDoctorsReport.Columns.Contains("LabRequests")) dgvDoctorsReport.Columns["LabRequests"].HeaderText = "طلبات الفحوصات";

                DataTable statusDt = _controller.GetAppointmentsStatusSummary(dtpFrom.Value, dtpTo.Value);
                RenderClinicsChart(clinicsDt);
                RenderStatusesChart(statusDt);
            }
            catch (Exception ex)
            {
                ToastNotification.Error("تعذر تحميل التقارير: " + ex.Message);
            }
        }

        private void RenderClinicsChart(DataTable clinicsDt)
        {
            chartClinics.Series.Clear();
            chartClinics.Titles.Clear();
            chartClinics.Titles.Add(new Title("عدد المواعيد حسب العيادة", Docking.Top, UITheme.FontBold(12f), UITheme.TextPrimary));
            chartClinics.Legends[0].Enabled = false;

            var area = chartClinics.ChartAreas[0];
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisX.LabelStyle.Font = UITheme.FontRegular(9.5f);
            area.AxisY.MajorGrid.LineColor = UITheme.Border;
            area.AxisY.LabelStyle.Font = UITheme.FontRegular(9f);

            var series = new Series("المواعيد")
            {
                ChartType = SeriesChartType.Column,
                IsValueShownAsLabel = true,
                Font = UITheme.FontBold(9.5f),
                Color = UITheme.Primary
            };

            Color[] palette = { UITheme.Primary, UITheme.Info, UITheme.Success, UITheme.Warning, UITheme.Indigo };
            int idx = 0;
            foreach (DataRow row in clinicsDt.Rows)
            {
                string name = row["ClinicName"].ToString();
                int total = Convert.ToInt32(row["TotalAppointments"]);
                int pIndex = series.Points.AddXY(name, total);
                series.Points[pIndex].Color = palette[idx % palette.Length];
                idx++;
            }
            chartClinics.Series.Add(series);
        }

        private void RenderStatusesChart(DataTable statusDt)
        {
            chartStatuses.Series.Clear();
            chartStatuses.Titles.Clear();
            chartStatuses.Titles.Add(new Title("توزيع حالات المواعيد", Docking.Top, UITheme.FontBold(12f), UITheme.TextPrimary));
            chartStatuses.Legends[0].Enabled = true;
            chartStatuses.Legends[0].Docking = Docking.Bottom;
            chartStatuses.Legends[0].Font = UITheme.FontRegular(9.5f);

            var series = new Series("الحالات")
            {
                ChartType = SeriesChartType.Doughnut,
                IsValueShownAsLabel = true,
                Font = UITheme.FontBold(9.5f)
            };

            foreach (DataRow row in statusDt.Rows)
            {
                string status = row["Status"].ToString();
                int count = Convert.ToInt32(row["TotalCount"]);
                int pIndex = series.Points.AddXY(status, count);
                series.Points[pIndex].LegendText = $"{status} ({count})";
                switch (status)
                {
                    case "مكتمل":
                        series.Points[pIndex].Color = UITheme.Success;
                        break;
                    case "منتظر":
                        series.Points[pIndex].Color = UITheme.Warning;
                        break;
                    case "قيد الفحص":
                        series.Points[pIndex].Color = UITheme.Info;
                        break;
                    case "ملغي":
                        series.Points[pIndex].Color = UITheme.Danger;
                        break;
                    default:
                        series.Points[pIndex].Color = UITheme.Indigo;
                        break;
                }
            }
            chartStatuses.Series.Add(series);
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadReports();
        }
    }
}
