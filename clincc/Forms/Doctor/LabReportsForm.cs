using System;
using System.Drawing;
using System.Windows.Forms;
using clincc.Controllers;
using clincc.Core;
using clincc.Services;

namespace clincc.Forms.Doctor
{
    public partial class LabReportsForm : Form
    {
        private static LabReportsForm _instance;
        private readonly LabController _controller = new LabController();

        public static LabReportsForm GetInstance()
        {
            if (_instance == null || _instance.IsDisposed)
            {
                _instance = new LabReportsForm();
            }
            return _instance;
        }

        public LabReportsForm()
        {
            InitializeComponent();
            UITheme.StylePrimaryButton(btnSync, Properties.Resources.refresh);
            UITheme.StyleSecondaryButton(btnFilter);
            UITheme.StyleDataGrid(dgvRequests);
            UITheme.StyleDataGrid(dgvItems);
            dgvItems.CellFormatting += DgvItems_CellFormatting;
            UITheme.ApplyRtl(this);
        }

        public void RefreshData()
        {
            LoadRequests();
        }

        private void LabReportsForm_Load(object sender, EventArgs e)
        {
            cmbStatus.SelectedIndex = 0;
            lblFolderHint.Text = $"مجلد استقبال نتائج المختبر (JSON): {_controller.ResultsFolder}";
            LoadRequests();
        }

        private void LoadRequests()
        {
            dgvRequests.DataSource = _controller.GetRequestsByDoctor(UserSession.UserId, cmbStatus.SelectedItem?.ToString());
            if (dgvRequests.Columns.Contains("RequestId")) dgvRequests.Columns["RequestId"].Visible = false;
            if (dgvRequests.Columns.Contains("RequestCode")) dgvRequests.Columns["RequestCode"].HeaderText = "رمز الطلب";
            if (dgvRequests.Columns.Contains("PatientName")) dgvRequests.Columns["PatientName"].HeaderText = "المريض";
            if (dgvRequests.Columns.Contains("Status")) dgvRequests.Columns["Status"].HeaderText = "الحالة";
            if (dgvRequests.Columns.Contains("SentAt")) dgvRequests.Columns["SentAt"].HeaderText = "تاريخ الإرسال";
            if (dgvRequests.Columns.Contains("ResultReceivedAt")) dgvRequests.Columns["ResultReceivedAt"].HeaderText = "تاريخ النتيجة";
            if (dgvRequests.Columns.Contains("TestsCount")) dgvRequests.Columns["TestsCount"].HeaderText = "عدد الفحوصات";
            if (dgvRequests.Columns.Contains("Notes")) dgvRequests.Columns["Notes"].HeaderText = "ملاحظات";

            LoadSelectedItems();
        }

        private void LoadSelectedItems()
        {
            if (dgvRequests.CurrentRow == null)
            {
                dgvItems.DataSource = null;
                return;
            }
            int requestId = Convert.ToInt32(dgvRequests.CurrentRow.Cells["RequestId"].Value);
            dgvItems.DataSource = _controller.GetRequestItems(requestId);
            if (dgvItems.Columns.Contains("TestCode")) dgvItems.Columns["TestCode"].HeaderText = "الرمز";
            if (dgvItems.Columns.Contains("TestName")) dgvItems.Columns["TestName"].HeaderText = "اسم الفحص";
            if (dgvItems.Columns.Contains("ResultValue")) dgvItems.Columns["ResultValue"].HeaderText = "النتيجة";
            if (dgvItems.Columns.Contains("Unit")) dgvItems.Columns["Unit"].HeaderText = "الوحدة";
            if (dgvItems.Columns.Contains("NormalRange")) dgvItems.Columns["NormalRange"].HeaderText = "المعدل الطبيعي";
            if (dgvItems.Columns.Contains("ResultStatus")) dgvItems.Columns["ResultStatus"].HeaderText = "التقييم";
            if (dgvItems.Columns.Contains("ResultNotes")) dgvItems.Columns["ResultNotes"].HeaderText = "ملاحظات المختبر";
        }

        private void DgvItems_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvItems.Columns[e.ColumnIndex].Name == "ResultStatus" && e.Value != null)
            {
                string val = e.Value.ToString();
                if (val == "طبيعي")
                {
                    e.CellStyle.ForeColor = UITheme.Success;
                    e.CellStyle.Font = UITheme.FontBold(9.5f);
                }
                else if (val == "مرتفع" || val == "منخفض")
                {
                    e.CellStyle.ForeColor = UITheme.Danger;
                    e.CellStyle.Font = UITheme.FontBold(9.5f);
                }
                else
                {
                    e.CellStyle.ForeColor = UITheme.Warning;
                }
            }
        }

        private void dgvRequests_SelectionChanged(object sender, EventArgs e)
        {
            LoadSelectedItems();
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            LoadRequests();
        }

        private void btnSync_Click(object sender, EventArgs e)
        {
            try
            {
                LabExchangeResultSummary summary = _controller.SyncResultsFromLab();
                string details = summary.Messages.Count > 0
                    ? "\n\n" + string.Join("\n", summary.Messages)
                    : string.Empty;

                ToastNotification.Info($"تمت المزامنة: استيراد ({summary.ImportedCount}) نتيجة جديدة، تجاهل ({summary.SkippedCount}).", DocForm.getInst());
                LoadRequests();
            }
            catch (Exception ex)
            {
                ToastNotification.Error("تعذر مزامنة النتائج: " + ex.Message, DocForm.getInst());
            }
        }
    }
}
