using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace aike.STHProject.Infrastructure.Winforms
{
    /// <summary>
    /// 消息工具类，用于显示程序运行提示信息
    /// </summary>
    public class MessageHelper
    {
        /// <summary>
        /// 显示错误消息框
        /// </summary>
        /// <param name="message"></param>
        /// <param name="title"></param>
        /// <param name="button"></param>
        /// <param name="icon"></param>
        /// <returns></returns>
        public static DialogResult Error(string message, string title = "错误提示！", MessageBoxButtons button = MessageBoxButtons.OK, MessageBoxIcon icon = MessageBoxIcon.Error)
        {
           return MessageBox.Show(message, title, button, icon);
        }

        /// <summary>
        /// 显示信息消息框
        /// </summary>
        /// <param name="message"></param>
        /// <param name="title"></param>
        /// <param name="button"></param>
        /// <param name="icon"></param>
        /// <returns></returns>
        public static DialogResult Information(string message, string title = "信息提示！", MessageBoxButtons button = MessageBoxButtons.OK, MessageBoxIcon icon = MessageBoxIcon.Information)
        {
            return MessageBox.Show(message, title, button, icon);
        }

        /// <summary>
        /// 显示警告消息框
        /// </summary>
        /// <param name="message"></param>
        /// <param name="title"></param>
        /// <param name="button"></param>
        /// <param name="icon"></param>
        /// <returns></returns>
        public static DialogResult Warning(string message, string title = "警告提示！", MessageBoxButtons button = MessageBoxButtons.OK, MessageBoxIcon icon = MessageBoxIcon.Warning)
        {
           return MessageBox.Show(message, title, button, icon);
        }

        /// <summary>
        /// 显示询问消息框
        /// </summary>
        /// <param name="message"></param>
        /// <param name="title"></param>
        /// <param name="button"></param>
        /// <param name="icon"></param>
        /// <returns></returns>
        public static DialogResult Question(string message, string title = "询问提示！", MessageBoxButtons button = MessageBoxButtons.OKCancel, MessageBoxIcon icon = MessageBoxIcon.Question)
        {
            return MessageBox.Show(message, title, button, icon);
        }




        // 在主线程上显示消息框
        private static T ShowMessageOnMainThread<T>(Control control, Func<T> action)
        {
            if (control != null && control.InvokeRequired)
            {
                return (T)control.Invoke(action);
            }
            else
            {
                return action();
            }
        }

        // 在主线程上显示消息框（无返回值）
        private static void ShowMessageOnMainThread(Control control, Action action)
        {
            if (control != null && control.InvokeRequired)
            {
                control.Invoke(action);
            }
            else
            {
                action();
            }
        }

        // 获取任意一个可用的控件
        //private static Control GetAnyControl()
        //{
        //    // 这里可以返回一个全局的窗体或控件实例
        //    // 例如，如果你有一个主窗体 MainForm，可以这样返回：
        //    // return MainForm.Instance;
        //    // 如果没有全局窗体，可以考虑传递一个控件作为参数
        //    //return Application.OpenForms.Cast<Form>().FirstOrDefault();
        //}
    }
}
