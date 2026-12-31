using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using clincc.Controllers;
using clincc.Core;
using clincc.Models;

namespace clincc.Forms.Doctor
{
    /// <summary>
    /// نافذة طلب فحوصات مخبرية (Singleton)
    /// إضافة الفحص تلقائياً فور اختياره من القائمة + أسماء علمية + زر حذف بجانب كل صف + تصدير JSON
    /// </summary>
    public partial class Lab : Form
    {
        private static Lab inst;
        private readonly LabController _controller = new LabController();
        private readonly List<LabRequestItemModel> _selectedItems = new List<LabRequestItemModel>();
        private DataTable _catalogTable;
        private const string DeleteColName = "colDeleteTest";

        private int _appointmentId;
        private int _patientId;
        private string _patientName;
        private int _patientAge;
        private string _patientGender;

        public Lab()
        {
            InitializeComponent();
            UITheme.StyleSuccessButton(btnSend, Properties.Resources.lab_items);
            UITheme.StyleSecondaryButton(btnCancel);
            UITheme.StyleDataGrid(lab_dataGridView);
            UITheme.ApplyRtl(this);

            lab_dataGridView.Columns.Add("TestCode", "Code");
            lab_dataGridView.Columns.Add("TestName", "Scientific Test Name");
            lab_dataGridView.Columns.Add("Category", "التصنيف");

            var delCol = new DataGridViewButtonColumn
            {
                Name = DeleteColName,
                HeaderText = "حذف",
                Text = "حذف",
                UseColumnTextForButtonValue = true,
                FlatStyle = FlatStyle.Flat,
                FillWeight = 55
            };
            delCol.DefaultCellStyle.BackColor = UITheme.SoftRed;
            delCol.DefaultCellStyle.ForeColor = UITheme.Danger;
            delCol.DefaultCellStyle.SelectionBackColor = UITheme.Danger;
            delCol.DefaultCellStyle.SelectionForeColor = Color.White;
            delCol.DefaultCellStyle.Font = UITheme.FontBold(9f);
            lab_dataGridView.Columns.Add(delCol);
        }

        public static Lab getInst(int appointmentId, int patientId, string patientName, int age, string gender)
        {
            if (inst == null || inst.IsDisposed)
            {
                inst = new Lab();
            }
            inst._appointmentId = appointmentId;
            inst._patientId = patientId;
            inst._patientName = patientName;
            inst._patientAge = age;
            inst._patientGender = gender;
            inst.ResetView();
            return inst;
        }

        private void Lab_Load(object sender, EventArgs e)
        {
            LoadCatalog();
        }

        private void ResetView()
        {
            lab_pat_name.Text = "طلب فحوصات للمريض: " + _patientName;
            lab_pat_meta.Text = $"العمر: {_patientAge} سنة  |  الجنس: {_patientGender}  |  المجلد: {_controller.RequestsFolder}";
            _selectedItems.Clear();
            lab_dataGridView.Rows.Clear();
            txtNotes.Clear();
        }

        private void LoadCatalog()
        {
            _catalogTable = _controller.GetCatalog();
            comboBox_chack_name.DataSource = _catalogTable;
            comboBox_chack_name.DisplayMember = "TestName";
            comboBox_chack_name.ValueMember = "TestId";
            comboBox_chack_name.SelectedIndex = -1;
        }

        private void comboBox_chack_name_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (comboBox_chack_name.SelectedItem == null || _catalogTable == null) return;
            DataRowView drv = comboBox_chack_name.SelectedItem as DataRowView;
            if (drv == null) return;

            string code = drv["TestCode"].ToString();
            if (_selectedItems.Any(i => i.TestCode == code))
            {
                ToastNotification.Warning($"الفحص ({code}) مضاف مسبقاً إلى القائمة.", this);
                return;
            }

            var item = new LabRequestItemModel
            {
                TestId = Convert.ToInt32(drv["TestId"]),
                TestCode = code,
                TestName = drv["TestName"].ToString(),
                NormalRange = drv["NormalRange"] == DBNull.Value ? string.Empty : drv["NormalRange"].ToString(),
                Unit = drv["Unit"] == DBNull.Value ? string.Empty : drv["Unit"].ToString()
            };
            _selectedItems.Add(item);
            lab_dataGridView.Rows.Add(item.TestCode, item.TestName, drv["Category"].ToString());
            ToastNotification.Success($"تمت إضافة الفحص: {item.TestName}", this);
        }

        private void lab_dataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && lab_dataGridView.Columns[e.ColumnIndex].Name == DeleteColName)
            {
                string code = lab_dataGridView.Rows[e.RowIndex].Cells["TestCode"].Value.ToString();
                _selectedItems.RemoveAll(i => i.TestCode == code);
                lab_dataGridView.Rows.RemoveAt(e.RowIndex);
                ToastNotification.Info($"تم حذف الفحص ({code}).", this);
            }
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            if (_selectedItems.Count == 0)
            {
                ToastNotification.Warning("يرجى اختيار فحص واحد على الأقل من القائمة قبل الإرسال.", this);
                return;
            }
            try
            {
                string filePath;
                string code = _controller.SendLabRequest(
                    _appointmentId,
                    _patientId,
                    _patientName,
                    _patientAge,
                    _patientGender,
                    UserSession.UserId,
                    UserSession.FullName,
                    txtNotes.Text,
                    _selectedItems,
                    out filePath);

                ToastNotification.Success($"تم إرسال طلب الفحوصات بنجاح (الرمز: {code}).", Owner ?? this);
                Close();
            }
            catch (Exception ex)
            {
                ToastNotification.Error("تعذر إرسال الطلب للمختبر: " + ex.Message, this);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
