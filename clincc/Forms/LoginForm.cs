using System;
using System.Windows.Forms;
using clincc.Core;
using clincc.Controllers;

namespace clincc.Forms
{
    public partial class LoginForm : Form
    {
        private readonly AuthController _authController = new AuthController();

        public LoginForm()
        {
            InitializeComponent();
            // تطبيق الهوية اللونية الحديثة وأيقونات الموارد
            UITheme.StylePrimaryButton(btnLogin, Properties.Resources.person);
            UITheme.StyleSecondaryButton(btnQuickAdmin);
            UITheme.StyleSuccessButton(btnQuickDoctor);
            UITheme.StyleSecondaryButton(btnQuickReception);
            btnQuickReception.BackColor = UITheme.SoftOrange;
            btnQuickReception.ForeColor = UITheme.Warning;
            btnQuickReception.FlatAppearance.BorderColor = UITheme.Warning;
            UITheme.ApplyRtl(this);
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            AttemptLogin(txtUsername.Text, txtPassword.Text);
        }

        private void btnQuickAdmin_Click(object sender, EventArgs e)
        {
            txtUsername.Text = "admin";
            txtPassword.Text = "1234";
            AttemptLogin("admin", "1234");
        }

        private void btnQuickDoctor_Click(object sender, EventArgs e)
        {
            txtUsername.Text = "dr.ahmed";
            txtPassword.Text = "1234";
            AttemptLogin("dr.ahmed", "1234");
        }

        private void btnQuickReception_Click(object sender, EventArgs e)
        {
            txtUsername.Text = "reception";
            txtPassword.Text = "1234";
            AttemptLogin("reception", "1234");
        }

        private void AttemptLogin(string username, string password)
        {
            lblStatus.Text = string.Empty;
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                lblStatus.ForeColor = UITheme.Danger;
                lblStatus.Text = "يرجى إدخال اسم المستخدم وكلمة المرور.";
                return;
            }

            try
            {
                if (_authController.Login(username, password))
                {
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    lblStatus.ForeColor = UITheme.Danger;
                    lblStatus.Text = "اسم المستخدم أو كلمة المرور غير صحيحة.";
                }
            }
            catch (Exception ex)
            {
                lblStatus.ForeColor = UITheme.Danger;
                lblStatus.Text = "تعذر الاتصال بقاعدة البيانات: " + ex.Message;
            }
        }
    }
}
