using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace clincc.Core
{
    /// <summary>
    /// الهوية البصرية الحديثة (ألوان فاتحة من الأزرق + ألوان دلالية حيوية للتقارير والأزرار)
    /// وتدعم خط Tajawal واتجاه RTL الكامل وأيقونات PNG المنسقة
    /// </summary>
    public static class UITheme
    {
        // الألوان الأساسية الحديثة (أزرق فاتح وحيوي)
        public static readonly Color Primary = ColorTranslator.FromHtml("#2563EB");         // أزرق حيوي أساسي
        public static readonly Color PrimaryHover = ColorTranslator.FromHtml("#1D4ED8");    // تفاعل الأزرار
        public static readonly Color SkyAccent = ColorTranslator.FromHtml("#0EA5E9");       // أزرق سماوي فاتح
        public static readonly Color SidebarBg = ColorTranslator.FromHtml("#EAF2FF");       // خلفية القائمة الجانبية الفاتحة
        public static readonly Color SidebarBorder = ColorTranslator.FromHtml("#CBDDFB");   // حد القائمة الجانبية
        public static readonly Color CardBorder = ColorTranslator.FromHtml("#BFDBFE");      // حد موحد لجميع البطاقات والواجهات (أغمق بدرجة واحدة من السايد منيو)
        public static readonly Color SidebarText = ColorTranslator.FromHtml("#1E3A8A");     // نص القائمة الجانبية
        public static readonly Color SidebarHover = ColorTranslator.FromHtml("#DBEAFE");    // تمرير الماوس على القائمة
        public static readonly Color Dark = ColorTranslator.FromHtml("#1E3A8A");            // أزرق داكن متوازن للنصوص المميزة
        public static readonly Color Secondary = ColorTranslator.FromHtml("#3B82F6");       // أزرق ثانوي
        public static readonly Color Background = ColorTranslator.FromHtml("#F4F8FD");      // خلفية رئيسية فاتحة جداً
        public static readonly Color Card = ColorTranslator.FromHtml("#FFFFFF");            // خلفية البطاقات البيضاء
        public static readonly Color TextPrimary = ColorTranslator.FromHtml("#1E293B");     // النص الأساسي
        public static readonly Color TextSecondary = ColorTranslator.FromHtml("#64748B");   // النص الثانوي
        public static readonly Color Border = ColorTranslator.FromHtml("#E2E8F0");          // حدود ناعمة

        // ألوان دلالية حيوية للتقارير والمخططات والحالات
        public static readonly Color Success = ColorTranslator.FromHtml("#10B981");         // أخضر (مكتمل / طبيعي)
        public static readonly Color SuccessHover = ColorTranslator.FromHtml("#059669");
        public static readonly Color Warning = ColorTranslator.FromHtml("#F59E0B");         // أصفر / كهرماني (منتظر)
        public static readonly Color Danger = ColorTranslator.FromHtml("#EF4444");          // أحمر (ملغي / مرتفع)
        public static readonly Color DangerHover = ColorTranslator.FromHtml("#DC2626");
        public static readonly Color Info = ColorTranslator.FromHtml("#0EA5E9");            // سماوي (قيد الفحص)
        public static readonly Color Indigo = ColorTranslator.FromHtml("#6366F1");          // نيلي للإحصائيات

        // خلفيات ناعمة للبطاقات والأزرار الثانوية
        public static readonly Color SoftBlue = ColorTranslator.FromHtml("#EFF6FF");
        public static readonly Color SoftGreen = ColorTranslator.FromHtml("#ECFDF5");
        public static readonly Color SoftOrange = ColorTranslator.FromHtml("#FFFBEB");
        public static readonly Color SoftRed = ColorTranslator.FromHtml("#FEF2F2");

        public const string FontName = "Tajawal";

        public static Font FontRegular(float size = 10f) => new Font(FontName, size, FontStyle.Regular);
        public static Font FontBold(float size = 10f) => new Font(FontName, size, FontStyle.Bold);

        /// <summary>تغيير حجم أيقونة PNG من الموارد وتلوينها لتناسب لون نص الزر بوضوح تام</summary>
        public static Image ResizeIcon(Image source, int size = 20, Color? tintColor = null)
        {
            if (source == null) return null;
            var bmp = new Bitmap(size, size);
            using (var g = Graphics.FromImage(bmp))
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.DrawImage(source, new Rectangle(0, 0, size, size));
            }

            if (tintColor.HasValue)
            {
                Color tint = tintColor.Value;
                for (int y = 0; y < bmp.Height; y++)
                {
                    for (int x = 0; x < bmp.Width; x++)
                    {
                        Color px = bmp.GetPixel(x, y);
                        if (px.A > 0)
                        {
                            bmp.SetPixel(x, y, Color.FromArgb(px.A, tint.R, tint.G, tint.B));
                        }
                    }
                }
            }
            return bmp;
        }

        /// <summary>تنسيق الزر الأساسي بألوان زرقاء حيوية</summary>
        public static void StylePrimaryButton(Button btn, Image icon = null)
        {
            btn.BackColor = Primary;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = PrimaryHover;
            btn.FlatAppearance.MouseDownBackColor = Dark;
            btn.Font = FontBold(10f);
            btn.Cursor = Cursors.Hand;
            if (icon != null)
            {
                btn.Image = ResizeIcon(icon, 18, Color.White);
                btn.ImageAlign = ContentAlignment.MiddleRight;
                btn.TextImageRelation = TextImageRelation.TextBeforeImage;
            }
        }

        /// <summary>تنسيق زر النجاح/الحفظ باللون الأخضر الحيوي</summary>
        public static void StyleSuccessButton(Button btn, Image icon = null)
        {
            btn.BackColor = Success;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = SuccessHover;
            btn.Font = FontBold(10f);
            btn.Cursor = Cursors.Hand;
            if (icon != null)
            {
                btn.Image = ResizeIcon(icon, 18, Color.White);
                btn.ImageAlign = ContentAlignment.MiddleRight;
                btn.TextImageRelation = TextImageRelation.TextBeforeImage;
            }
        }

        /// <summary>تنسيق الزر الثانوي بألوان زرقاء فاتحة عصرية</summary>
        public static void StyleSecondaryButton(Button btn, Image icon = null)
        {
            btn.BackColor = SoftBlue;
            btn.ForeColor = Primary;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderColor = ColorTranslator.FromHtml("#BFDBFE");
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.MouseOverBackColor = SidebarHover;
            btn.Font = FontBold(9.5f);
            btn.Cursor = Cursors.Hand;
            if (icon != null)
            {
                btn.Image = ResizeIcon(icon, 18, Primary);
                btn.ImageAlign = ContentAlignment.MiddleRight;
                btn.TextImageRelation = TextImageRelation.TextBeforeImage;
            }
        }

        /// <summary>تنسيق زر الإلغاء والحذف باللون الأحمر الحديث</summary>
        public static void StyleDangerButton(Button btn, Image icon = null)
        {
            btn.BackColor = SoftRed;
            btn.ForeColor = Danger;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderColor = ColorTranslator.FromHtml("#FECACA");
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.MouseOverBackColor = ColorTranslator.FromHtml("#FEE2E2");
            btn.Font = FontBold(9.5f);
            btn.Cursor = Cursors.Hand;
            if (icon != null)
            {
                btn.Image = ResizeIcon(icon, 18, Danger);
                btn.ImageAlign = ContentAlignment.MiddleRight;
                btn.TextImageRelation = TextImageRelation.TextBeforeImage;
            }
        }

        /// <summary>
        /// تنسيق أزرار القائمة الجانبية الفاتحة الحديثة (على اليمين) مع تلوين الأيقونات وعكس اتجاه النص
        /// </summary>
        public static void StyleSidebarButton(Button btn, bool active = false, Image icon = null)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = active ? PrimaryHover : SidebarHover;
            btn.BackColor = active ? Primary : SidebarBg;
            btn.ForeColor = active ? Color.White : SidebarText;
            btn.Font = active ? FontBold(10.5f) : FontRegular(10.5f);
            btn.TextAlign = ContentAlignment.MiddleRight;
            btn.Padding = new Padding(12, 0, 16, 0);
            btn.Cursor = Cursors.Hand;
            btn.RightToLeft = RightToLeft.No;
            if (icon != null)
            {
                btn.Image = ResizeIcon(icon, 20, active ? Color.White : SidebarText);
                btn.ImageAlign = ContentAlignment.MiddleRight;
                btn.TextImageRelation = TextImageRelation.TextBeforeImage;
            }
        }

        /// <summary>تنسيق زر تسجيل الخروج في القائمة الجانبية الفاتحة</summary>
        public static void StyleLogoutButton(Button btn, Image icon = null)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = ColorTranslator.FromHtml("#FECACA");
            btn.FlatAppearance.MouseOverBackColor = ColorTranslator.FromHtml("#FEE2E2");
            btn.BackColor = SoftRed;
            btn.ForeColor = Danger;
            btn.Font = FontBold(10f);
            btn.Cursor = Cursors.Hand;
            btn.RightToLeft = RightToLeft.No;
            if (icon != null)
            {
                btn.Image = ResizeIcon(icon, 18, Danger);
                btn.ImageAlign = ContentAlignment.MiddleRight;
                btn.TextImageRelation = TextImageRelation.TextBeforeImage;
            }
        }

        /// <summary>تنسيق جداول DataGridView بتصميم عصري فاتح وألوان دلالية للحالات</summary>
        public static void StyleDataGrid(DataGridView grid)
        {
            grid.BackgroundColor = Card;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = Border;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Primary;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = FontBold(10f);
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.ColumnHeadersHeight = 42;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            grid.DefaultCellStyle.BackColor = Card;
            grid.DefaultCellStyle.ForeColor = TextPrimary;
            grid.DefaultCellStyle.SelectionBackColor = SidebarHover;
            grid.DefaultCellStyle.SelectionForeColor = Dark;
            grid.DefaultCellStyle.Font = FontRegular(9.5f);
            grid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            grid.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#F8FBFF");
            grid.RowHeadersVisible = false;
            grid.RowTemplate.Height = 38;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.ReadOnly = true;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.RightToLeft = RightToLeft.Yes;
        }

        /// <summary>
        /// ضبط اتجاه النص ومحاذاة وتنسيق مربعات الإدخال بشكل موحد لجميع النوافذ
        /// ملاحظة: في WinForms ضبط RightToLeft = No مع TextAlign = Right يمنع عكس المحاذاة المزدوج في TextBox و Label
        /// </summary>
        public static void ApplyRtl(Control root)
        {
            if (root == null) return;

            if (root is TextBox txt)
            {
                txt.RightToLeft = RightToLeft.No;
                txt.TextAlign = HorizontalAlignment.Right;
                txt.BorderStyle = BorderStyle.FixedSingle;
                txt.BackColor = ColorTranslator.FromHtml("#F8FAFF");
                txt.ForeColor = TextPrimary;
                txt.Font = FontRegular(10.5f);
            }
            else if (root is Label lbl)
            {
                lbl.RightToLeft = RightToLeft.No;
                if (lbl.TextAlign == ContentAlignment.TopLeft || lbl.TextAlign == ContentAlignment.MiddleLeft)
                {
                    lbl.TextAlign = ContentAlignment.MiddleRight;
                }
            }
            else if (root is ComboBox cmb)
            {
                cmb.RightToLeft = RightToLeft.No;
                cmb.FlatStyle = FlatStyle.Flat;
                cmb.BackColor = ColorTranslator.FromHtml("#F8FAFF");
                cmb.ForeColor = TextPrimary;
            }
            else if (root is CheckBox chk)
            {
                chk.RightToLeft = RightToLeft.No;
                chk.CheckAlign = ContentAlignment.MiddleRight;
                chk.TextAlign = ContentAlignment.MiddleRight;
            }
            else if (root is RadioButton rdo)
            {
                rdo.RightToLeft = RightToLeft.No;
                rdo.CheckAlign = ContentAlignment.MiddleRight;
                rdo.TextAlign = ContentAlignment.MiddleRight;
            }
            else if (root is DataGridView grid)
            {
                grid.RightToLeft = RightToLeft.Yes;
            }
            else if (root is TabControl tab)
            {
                tab.RightToLeft = RightToLeft.Yes;
                tab.RightToLeftLayout = true;
            }
            else if (root is Panel pnl && pnl.BorderStyle == BorderStyle.FixedSingle)
            {
                // استبدال الإطار الأسود الافتراضي بحد أزرق فاتح متناسق مع حد السايد منيو
                pnl.BorderStyle = BorderStyle.None;
                pnl.Paint += (s, e) =>
                {
                    using (var pen = new Pen(CardBorder, 1.5f))
                    {
                        e.Graphics.DrawRectangle(pen, 0, 0, pnl.Width - 1, pnl.Height - 1);
                    }
                };
                pnl.Resize += (s, e) => pnl.Invalidate();
            }
            else if (root is Form form)
            {
                form.RightToLeft = RightToLeft.No;
                form.RightToLeftLayout = false;
            }

            foreach (Control child in root.Controls)
            {
                ApplyRtl(child);
            }
        }

        /// <summary>إضافة حد جانبي أنيق للسايد منيو من الجهة الملتصقة ببقية عناصر الواجهة (اليسار)</summary>
        public static void ApplySidebarBorder(Panel sidebar)
        {
            if (sidebar == null) return;
            sidebar.Paint += (s, e) =>
            {
                using (var pen = new Pen(SidebarBorder, 2f))
                {
                    e.Graphics.DrawLine(pen, 0, 0, 0, sidebar.Height);
                }
            };
        }
    }
}
