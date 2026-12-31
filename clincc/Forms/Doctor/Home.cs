using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using clincc.Controllers;
using clincc.Core;

namespace clincc.Forms.Doctor
{
    /// <summary>
    /// الواجهة الرئيسية للطبيب (Singleton)
    /// تتضمن: بحثاً فورياً مع كل حرف، زر (عرض التفاصيل) داخل كل صف، ورسالة تحديث تلقائية الاختفاء
    /// </summary>
    public partial class Home : Form
    {
        private static Home inst;
        private readonly DoctorController _controller = new DoctorController();
        private const string DetailsColName = "colViewDetails";

        public Home()
        {
            InitializeComponent();
            UITheme.StyleSecondaryButton(btnRefresh, Properties.Resources.refresh);
            UITheme.StyleDataGrid(home_dataGridView);
            UITheme.ApplyRtl(this);
        }

        public static Home getInst()
        {
            if (inst == null || inst.IsDisposed)
            {
                inst = new Home();
            }
            return inst;
        }

        private void Home_Load(object sender, EventArgs e)
        {
            if (cmbStatus.Items.Count > 0 && cmbStatus.SelectedIndex < 0)
            {
                cmbStatus.SelectedIndex = 0;
            }
            RefreshData();
        }

        /// <summary>إعادة تحميل البطاقات الإحصائية ومواعيد اليوم من قاعدة البيانات</summary>
        public void RefreshData(string search = null)
        {
            try
            {
                DataRow summary = _controller.GetDoctorSummary(UserSession.UserId);
                lblTotalVal.Text = summary["TodayTotal"].ToString();
                lblWaitVal.Text = summary["WaitingCount"].ToString();
                lblDoneVal.Text = summary["CompletedCount"].ToString();
                lblLabVal.Text = summary["PendingLabCount"].ToString();

                string query = search ?? txtSearch.Text;
                string statusFilter = cmbStatus.SelectedItem?.ToString();
                DataTable dt = _controller.GetDoctorAppointments(
                    UserSession.UserId,
                    date: DateTime.Today,
                    status: statusFilter,
                    search: query);
                home_dataGridView.DataSource = dt;
                EnsureDetailsButtonColumn();
                FormatGridColumns();
            }
            catch (Exception ex)
            {
                ToastNotification.Error("تعذر تحديث البيانات: " + ex.Message, DocForm.getInst());
            }
        }

        private void EnsureDetailsButtonColumn()
        {
            if (!home_dataGridView.Columns.Contains(DetailsColName))
            {
                var btnCol = new DataGridViewButtonColumn
                {
                    Name = DetailsColName,
                    HeaderText = "الإجراء",
                    Text = "عرض التفاصيل",
                    UseColumnTextForButtonValue = true,
                    FlatStyle = FlatStyle.Flat,
                    FillWeight = 85
                };
                btnCol.DefaultCellStyle.BackColor = UITheme.SoftBlue;
                btnCol.DefaultCellStyle.ForeColor = UITheme.Primary;
                btnCol.DefaultCellStyle.SelectionBackColor = UITheme.Primary;
                btnCol.DefaultCellStyle.SelectionForeColor = Color.White;
                btnCol.DefaultCellStyle.Font = UITheme.FontBold(9f);
                home_dataGridView.Columns.Add(btnCol);
            }
            home_dataGridView.Columns[DetailsColName].DisplayIndex = home_dataGridView.Columns.Count - 1;
        }

        private void FormatGridColumns()
        {
            if (home_dataGridView.Columns.Contains("AppointmentId")) home_dataGridView.Columns["AppointmentId"].Visible = false;
            if (home_dataGridView.Columns.Contains("PatientId")) home_dataGridView.Columns["PatientId"].Visible = false;
            if (home_dataGridView.Columns.Contains("DoctorId")) home_dataGridView.Columns["DoctorId"].Visible = false;
            if (home_dataGridView.Columns.Contains("DoctorName")) home_dataGridView.Columns["DoctorName"].Visible = false;
            if (home_dataGridView.Columns.Contains("AppointmentDate")) home_dataGridView.Columns["AppointmentDate"].Visible = false;
            if (home_dataGridView.Columns.Contains("AppointmentTime")) home_dataGridView.Columns["AppointmentTime"].HeaderText = "الوقت";
            if (home_dataGridView.Columns.Contains("PatientName")) home_dataGridView.Columns["PatientName"].HeaderText = "المريض";
            if (home_dataGridView.Columns.Contains("PatientPhone")) home_dataGridView.Columns["PatientPhone"].HeaderText = "الهاتف";
            if (home_dataGridView.Columns.Contains("ClinicName")) home_dataGridView.Columns["ClinicName"].HeaderText = "العيادة";
            if (home_dataGridView.Columns.Contains("VisitType")) home_dataGridView.Columns["VisitType"].HeaderText = "نوع الزيارة";
            if (home_dataGridView.Columns.Contains("Reason")) home_dataGridView.Columns["Reason"].HeaderText = "السبب";
            if (home_dataGridView.Columns.Contains("Status")) home_dataGridView.Columns["Status"].HeaderText = "الحالة";
        }

        /// <summary>إظهار رسالة تنبيهية متوافقة مع الهوية اللونية وتختفي بعد 3 ثوانٍ</summary>
        private void ShowToast(string message, bool isError = false)
        {
            timerToast.Stop();
            pnlToast.BackColor = isError ? UITheme.SoftRed : UITheme.SoftGreen;
            lblToast.ForeColor = isError ? UITheme.Danger : ColorTranslator.FromHtml("#047857");
            lblToast.Text = (isError ? "⚠ " : "✓ ") + message;
            pnlToast.Visible = true;
            timerToast.Start();
        }

        private void timerToast_Tick(object sender, EventArgs e)
        {
            pnlToast.Visible = false;
            timerToast.Stop();
        }

        private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshData(txtSearch.Text);
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            // بحث فوري مباشر مع كل حرف يُكتب في مربع البحث
            RefreshData(txtSearch.Text);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            int previousCount = home_dataGridView.Rows.Count;
            RefreshData(txtSearch.Text);
            int currentCount = home_dataGridView.Rows.Count;

            if (currentCount > previousCount)
            {
                ToastNotification.Success($"تم تحديث البيانات — تمت إضافة ({currentCount - previousCount}) موعد جديد.", DocForm.getInst());
            }
            else
            {
                ToastNotification.Success("تم تحديث البيانات بنجاح — جميع المواعيد محدّثة.", DocForm.getInst());
            }
        }

        private void home_dataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && home_dataGridView.Columns[e.ColumnIndex].Name == DetailsColName)
            {
                int appId = Convert.ToInt32(home_dataGridView.Rows[e.RowIndex].Cells["AppointmentId"].Value);
                DocForm.getInst().showForm(DetailsDate.getInst(appId, DetailsOrigin.Home), "تفاصيل المريض والموعد");
            }
        }
    }
}
