using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using clincc.Controllers;
using clincc.Core;

namespace clincc.Forms.Doctor
{
    public partial class TodayDate : Form
    {
        private static TodayDate inst;
        private readonly DoctorController _controller = new DoctorController();
        private const string DetailsColName = "colViewDetails";

        public TodayDate()
        {
            InitializeComponent();
            UITheme.StylePrimaryButton(btnDetails, Properties.Resources.person);
            UITheme.StyleSecondaryButton(btnRefresh, Properties.Resources.refresh);
            UITheme.StyleDataGrid(toDayDate_dataGridView);
            UITheme.ApplyRtl(this);
        }

        public static TodayDate getInst()
        {
            if (inst == null || inst.IsDisposed)
            {
                inst = new TodayDate();
            }
            return inst;
        }

        private void TodayDate_Load(object sender, EventArgs e)
        {
            cmbStatus.SelectedIndex = 0;
            dtpDate.Value = DateTime.Today;
            RefreshData();
        }

        public void RefreshData()
        {
            try
            {
                DateTime? dateFilter = chkDate.Checked ? (DateTime?)dtpDate.Value.Date : null;
                DataTable dt = _controller.GetDoctorAppointments(
                    UserSession.UserId,
                    dateFilter,
                    cmbStatus.SelectedItem?.ToString(),
                    txtSearch.Text);
                toDayDate_dataGridView.DataSource = dt;
                EnsureDetailsButtonColumn();
                if (toDayDate_dataGridView.Columns.Contains("AppointmentId")) toDayDate_dataGridView.Columns["AppointmentId"].Visible = false;
                if (toDayDate_dataGridView.Columns.Contains("PatientId")) toDayDate_dataGridView.Columns["PatientId"].Visible = false;
                if (toDayDate_dataGridView.Columns.Contains("DoctorId")) toDayDate_dataGridView.Columns["DoctorId"].Visible = false;
                if (toDayDate_dataGridView.Columns.Contains("DoctorName")) toDayDate_dataGridView.Columns["DoctorName"].Visible = false;
                if (toDayDate_dataGridView.Columns.Contains("AppointmentDate")) toDayDate_dataGridView.Columns["AppointmentDate"].HeaderText = "التاريخ";
                if (toDayDate_dataGridView.Columns.Contains("AppointmentTime")) toDayDate_dataGridView.Columns["AppointmentTime"].HeaderText = "الوقت";
                if (toDayDate_dataGridView.Columns.Contains("PatientName")) toDayDate_dataGridView.Columns["PatientName"].HeaderText = "المريض";
                if (toDayDate_dataGridView.Columns.Contains("PatientPhone")) toDayDate_dataGridView.Columns["PatientPhone"].HeaderText = "الهاتف";
                if (toDayDate_dataGridView.Columns.Contains("ClinicName")) toDayDate_dataGridView.Columns["ClinicName"].HeaderText = "العيادة";
                if (toDayDate_dataGridView.Columns.Contains("VisitType")) toDayDate_dataGridView.Columns["VisitType"].HeaderText = "نوع الزيارة";
                if (toDayDate_dataGridView.Columns.Contains("Reason")) toDayDate_dataGridView.Columns["Reason"].HeaderText = "السبب";
                if (toDayDate_dataGridView.Columns.Contains("Status")) toDayDate_dataGridView.Columns["Status"].HeaderText = "الحالة";
            }
            catch (Exception ex)
            {
                ToastNotification.Error("تعذر تحميل المواعيد: " + ex.Message, DocForm.getInst());
            }
        }

        private void EnsureDetailsButtonColumn()
        {
            if (!toDayDate_dataGridView.Columns.Contains(DetailsColName))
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
                toDayDate_dataGridView.Columns.Add(btnCol);
            }
            toDayDate_dataGridView.Columns[DetailsColName].DisplayIndex = toDayDate_dataGridView.Columns.Count - 1;
        }

        private void OpenDetails(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= toDayDate_dataGridView.Rows.Count) return;
            int appId = Convert.ToInt32(toDayDate_dataGridView.Rows[rowIndex].Cells["AppointmentId"].Value);
            DocForm.getInst().showForm(DetailsDate.getInst(appId, DetailsOrigin.TodayAppointments), "تفاصيل المريض والموعد");
        }

        private void FilterControl_Changed(object sender, EventArgs e) => RefreshData();
        private void txtSearch_TextChanged(object sender, EventArgs e) => RefreshData();

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            int previousCount = toDayDate_dataGridView.Rows.Count;
            RefreshData();
            int currentCount = toDayDate_dataGridView.Rows.Count;

            if (currentCount > previousCount)
            {
                ToastNotification.Success($"تم تحديث البيانات — تمت إضافة ({currentCount - previousCount}) موعد جديد.", DocForm.getInst());
            }
            else
            {
                ToastNotification.Success("تم تحديث البيانات بنجاح — جميع المواعيد محدّثة.", DocForm.getInst());
            }
        }

        private void toDayDate_dataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && toDayDate_dataGridView.Columns[e.ColumnIndex].Name == DetailsColName)
            {
                OpenDetails(e.RowIndex);
            }
        }
    }
}
