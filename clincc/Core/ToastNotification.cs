using System;
using System.Drawing;
using System.Windows.Forms;

namespace clincc.Core
{
    public enum ToastType
    {
        Success,
        Error,
        Warning,
        Info
    }

    /// <summary>
    /// إشعار منبثق عصري (Toast) يحل محل MessageBox في جميع واجهات النظام
    /// يظهر بألوان حيوية متناسبة مع نوع الرسالة ويختفي تلقائياً بعد مدة مناسبة
    /// </summary>
    public class ToastNotification : Form
    {
        private readonly Timer _autoCloseTimer;
        private readonly Label _lblMessage;
        private readonly Label _lblIcon;
        private readonly Panel _accentBar;
        private static ToastNotification _currentToast;

        private ToastNotification(string message, ToastType type, Form owner)
        {
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            TopMost = true;
            Size = new Size(460, 62);
            Padding = new Padding(0);
            DoubleBuffered = true;
            Cursor = Cursors.Hand;

            Color bg;
            Color accent;
            Color fg;
            string icon;
            int durationMs;

            switch (type)
            {
                case ToastType.Success:
                    bg = ColorTranslator.FromHtml("#ECFDF5");
                    accent = ColorTranslator.FromHtml("#10B981");
                    fg = ColorTranslator.FromHtml("#065F46");
                    icon = "✓";
                    durationMs = 3000;
                    break;
                case ToastType.Error:
                    bg = ColorTranslator.FromHtml("#FEF2F2");
                    accent = ColorTranslator.FromHtml("#EF4444");
                    fg = ColorTranslator.FromHtml("#991B1B");
                    icon = "✕";
                    durationMs = 5000;
                    break;
                case ToastType.Warning:
                    bg = ColorTranslator.FromHtml("#FFFBEB");
                    accent = ColorTranslator.FromHtml("#F59E0B");
                    fg = ColorTranslator.FromHtml("#92400E");
                    icon = "!";
                    durationMs = 4000;
                    break;
                case ToastType.Info:
                default:
                    bg = ColorTranslator.FromHtml("#EFF6FF");
                    accent = ColorTranslator.FromHtml("#2563EB");
                    fg = ColorTranslator.FromHtml("#1E3A8A");
                    icon = "i";
                    durationMs = 3500;
                    break;
            }

            BackColor = bg;

            _accentBar = new Panel
            {
                BackColor = accent,
                Dock = DockStyle.Right,
                Width = 8
            };

            _lblIcon = new Label
            {
                Text = icon,
                Dock = DockStyle.Right,
                Width = 48,
                Font = UITheme.FontBold(16f),
                ForeColor = accent,
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand
            };

            _lblMessage = new Label
            {
                Text = message,
                Dock = DockStyle.Fill,
                Font = UITheme.FontBold(10f),
                ForeColor = fg,
                TextAlign = ContentAlignment.MiddleRight,
                Padding = new Padding(14, 4, 8, 4),
                AutoEllipsis = true,
                Cursor = Cursors.Hand
            };

            Controls.Add(_lblMessage);
            Controls.Add(_lblIcon);
            Controls.Add(_accentBar);

            // رسم إطار ناعم حول الإشعار
            Paint += (s, e) =>
            {
                using (var pen = new Pen(accent, 1.5f))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
                }
            };

            // إغلاق الإشعار عند النقر عليه في أي مكان
            Click += (s, e) => CloseSafe();
            _lblMessage.Click += (s, e) => CloseSafe();
            _lblIcon.Click += (s, e) => CloseSafe();

            // حساب موقع الظهور:
            // - للنوافذ المنبثقة (مثل Lab): أسفل النافذة حتى لا يغطي ComboBox أو الحقول
            // - للنوافذ التي تحتوي DataGridView: شريط بعرض الجدول وفوقه مباشرةً
            Rectangle targetBounds = owner != null && !owner.IsDisposed
                ? owner.Bounds
                : Screen.PrimaryScreen.WorkingArea;

            int toastHeight = 44;
            bool isDialog = owner != null && !owner.IsDisposed && owner.FormBorderStyle == FormBorderStyle.FixedDialog;
            DataGridView grid = isDialog ? null : FindFirstVisibleGrid(owner);

            if (isDialog)
            {
                Size = new Size(Math.Max(340, targetBounds.Width - 24), toastHeight);
                Location = new Point(targetBounds.Left + 12, targetBounds.Bottom - toastHeight - 10);
            }
            else if (grid != null && grid.IsHandleCreated && grid.Width > 200)
            {
                Point gridScreenTopLeft = grid.PointToScreen(Point.Empty);
                Size = new Size(grid.Width, toastHeight);
                Location = new Point(gridScreenTopLeft.X, Math.Max(targetBounds.Top + 12, gridScreenTopLeft.Y - toastHeight - 4));
            }
            else
            {
                int width = Math.Max(380, targetBounds.Width - 280);
                Size = new Size(width, toastHeight);
                Location = new Point(targetBounds.Left + 24, targetBounds.Top + 72);
            }

            _autoCloseTimer = new Timer { Interval = durationMs };
            _autoCloseTimer.Tick += (s, e) => CloseSafe();
            _autoCloseTimer.Start();
        }

        private static DataGridView FindFirstVisibleGrid(Control root)
        {
            if (root == null) return null;
            if (root is DataGridView g && g.Visible) return g;
            foreach (Control child in root.Controls)
            {
                DataGridView found = FindFirstVisibleGrid(child);
                if (found != null) return found;
            }
            return null;
        }

        private void CloseSafe()
        {
            _autoCloseTimer.Stop();
            _autoCloseTimer.Dispose();
            if (!IsDisposed)
            {
                Close();
            }
        }

        public static void Show(string message, ToastType type = ToastType.Info, Form owner = null)
        {
            try
            {
                if (_currentToast != null && !_currentToast.IsDisposed)
                {
                    _currentToast.CloseSafe();
                }

                Form activeOwner = owner ?? Form.ActiveForm;
                if (activeOwner != null && activeOwner.InvokeRequired)
                {
                    activeOwner.BeginInvoke(new Action(() => Show(message, type, activeOwner)));
                    return;
                }

                _currentToast = new ToastNotification(message, type, activeOwner);
                _currentToast.Show();
            }
            catch
            {
                // تجاهل أخطاء الإغلاق أثناء تدمير النافذة الأم
            }
        }

        public static void Success(string message, Form owner = null) => Show(message, ToastType.Success, owner);
        public static void Error(string message, Form owner = null) => Show(message, ToastType.Error, owner);
        public static void Warning(string message, Form owner = null) => Show(message, ToastType.Warning, owner);
        public static void Info(string message, Form owner = null) => Show(message, ToastType.Info, owner);
    }
}
