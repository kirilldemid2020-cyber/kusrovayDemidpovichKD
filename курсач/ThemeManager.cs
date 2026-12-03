using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Forms;

namespace курсач
{
    internal class ThemeManager
    {
        // Текущая тема (по умолчанию светлая)
        public static bool IsDarkMode = false;

        public static void ApplyTheme(Form form)
        {
            if (IsDarkMode)
            {
                // Темная тема
                form.BackColor = Color.FromArgb(45, 45, 48);
                form.ForeColor = Color.White;
                ApplyToControls(form.Controls);
            }
            else
            {
                // Светлая тема
                form.BackColor = SystemColors.Control;
                form.ForeColor = SystemColors.ControlText;
                ApplyToControls(form.Controls);
            }
        }

        private static void ApplyToControls(Control.ControlCollection controls)
        {
            foreach (Control control in controls)
            {
                if (IsDarkMode)
                {
                    control.BackColor = Color.FromArgb(45, 45, 48);
                    control.ForeColor = Color.White;

                    // Для таблиц и текстовых полей делаем фон чуть темнее
                    if (control is DataGridView || control is TextBox)
                    {
                        control.BackColor = Color.FromArgb(30, 30, 30);
                    }
                }
                else
                {
                    control.BackColor = SystemColors.Control;
                    control.ForeColor = SystemColors.ControlText;

                    if (control is TextBox)
                    {
                        control.BackColor = Color.White;
                    }
                }

                // Рекурсивно применяем к вложенным элементам (например, внутри GroupBox или Panel)
                if (control.HasChildren)
                {
                    ApplyToControls(control.Controls);
                }
            }
        }
    }
}
