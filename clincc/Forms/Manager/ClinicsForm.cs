using System;
using System.Windows.Forms;
using clincc.Controllers;
using clincc.Core;
using clincc.Models;

namespace clincc.Forms.Manager
{
    public partial class ClinicsForm : Form
    {
        private static ClinicsForm _instance;
        private readonly ManagerController _controller = new ManagerController();

        public static ClinicsForm GetInstance()
        {
            if (_instance == null || _instance.IsDisposed)
            {
                _instance = new ClinicsForm();
            }
            return _instance;
        }

        public ClinicsForm()
        {
            InitializeComponent();
            UITheme.StyleSuccessButton(btnAdd, Properties.Resources.add_500px);
            UITheme.StyleDataGrid(dgvClinics);
            UITheme.ApplyRtl(this);
        }

        private void ClinicsForm_Load(object sender, EventArgs e)
        {
            LoadClinics();
        }

        public void LoadClinics()
        {
            // الخيار (أ): ربط مباشر بقائمة كائنات List<ClinicModel> من Custom Mini-ORM
            dgvClinics.DataSource = _controller.GetClinics();
            if (dgvClinics.Columns.Contains("IsActive")) dgvClinics.Columns["IsActive"].Visible = false;
            if (dgvClinics.Columns.Contains("ClinicId")) dgvClinics.Columns["ClinicId"].HeaderText = "الرقم";
            if (dgvClinics.Columns.Contains("ClinicName")) dgvClinics.Columns["ClinicName"].HeaderText = "اسم العيادة";
            if (dgvClinics.Columns.Contains("Specialization")) dgvClinics.Columns["Specialization"].HeaderText = "التخصص";
            if (dgvClinics.Columns.Contains("RoomNumber")) dgvClinics.Columns["RoomNumber"].HeaderText = "الغرفة";
            if (dgvClinics.Columns.Contains("Phone")) dgvClinics.Columns["Phone"].HeaderText = "الهاتف";
            if (dgvClinics.Columns.Contains("DoctorsCount")) dgvClinics.Columns["DoctorsCount"].HeaderText = "عدد الأطباء";
            if (dgvClinics.Columns.Contains("StatusText")) dgvClinics.Columns["StatusText"].HeaderText = "الحالة";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtSpec.Text))
            {
                ToastNotification.Warning("يرجى إدخال اسم العيادة والتخصص.");
                return;
            }
            try
            {
                _controller.AddClinic(new ClinicModel
                {
                    ClinicName = txtName.Text,
                    Specialization = txtSpec.Text,
                    RoomNumber = txtRoom.Text,
                    Phone = txtPhone.Text
                });
                txtName.Clear();
                txtSpec.Clear();
                txtRoom.Clear();
                txtPhone.Clear();
                LoadClinics();
                ToastNotification.Success("تمت إضافة العيادة بنجاح.");
            }
            catch (Exception ex)
            {
                ToastNotification.Error("حدث خطأ أثناء إضافة العيادة: " + ex.Message);
            }
        }
    }
}
