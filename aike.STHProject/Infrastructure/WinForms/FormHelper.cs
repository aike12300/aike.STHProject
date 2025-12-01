using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace aike.STHProject.Infrastructure.WinForms
{
    public static class FormHelper
    {
        /// <summary>
        /// 创建或显示窗体
        /// </summary>
        /// <typeparam name="TForm"></typeparam>
        /// <param name="form"></param>
        /// <param name="create"></param>
        public static void CreateOrShowForm<TForm>(ref TForm form, Func<TForm> create) where TForm : Form
        {
            if (form == null || form.IsDisposed)
            {
                form = create();
                form.Show();
            }
            else
            {
                if (form.WindowState == FormWindowState.Minimized)
                    form.WindowState = FormWindowState.Normal;
                form.BringToFront();
            }
        }

        /// <summary>
        /// 隐藏焦点
        /// </summary>
        /// <param name="parent"></param>
        public static void HideFocusRectangle(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is Button)
                {
                    // 反射调用 protected SetStyle
                    typeof(Control)
                        .GetMethod("SetStyle", BindingFlags.NonPublic | BindingFlags.Instance)
                        ?.Invoke(c, new object[] { ControlStyles.Selectable, false });
                }
                else
                {
                    HideFocusRectangle(c);
                }
            }
        }


    }
}
