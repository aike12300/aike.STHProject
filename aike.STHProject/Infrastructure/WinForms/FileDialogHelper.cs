using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace aike.STHProject.Infrastructure.Winforms
{
    public static class FileDialogHelper
    {
        

        /// <summary>
        /// 获取Excel保存路径
        /// </summary>
        /// <param name="fileName">文件名</param>
        /// <returns>用户选择的文件路径，如果用户取消操作则返回 null</returns>
        public static string SaveExcelFile(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
            {
                throw new ArgumentException("文件名不能为空", nameof(fileName));
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog()
            {
                Filter = "Excel文件|*.xlsx|Excel文件|*.xls|所有文件|*.*",
                Title = "导出数据到Excel文件！",
                FileName = $"{fileName}_" + DateTime.Now.ToString("yyyyMMdd_HHmmss"),
                //InitialDirectory = LastFolder,
            };
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                //LastFolder = Path.GetDirectoryName(saveFileDialog.FileName);
                return saveFileDialog.FileName;

            }
            return null;

        }
        /// <summary>
        /// 选择Excel文件
        /// </summary>
        /// <returns></returns>
        public static string PickExcelFile()
        {
            OpenFileDialog openFileDialog = new OpenFileDialog()
            {
                Title = "请选择要导入的文件！",
                Filter = "Excel文件|*.xlsx|Excel文件|*.xls|所有文件|*.*",
                CheckFileExists = true,
                //InitialDirectory = LastFolder,
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                //LastFolder = Path.GetDirectoryName(openFileDialog.FileName);
                return openFileDialog.FileName;
            }
            return null;
        }

        public static string[] PickExcelFiles()
        {
            OpenFileDialog openFileDialog = new OpenFileDialog()
            {
                Title = "请选择要导入的文件！",
                Filter = "Excel文件|*.xlsx|Excel文件|*.xls|所有文件|*.*",
                CheckFileExists = true,
                Multiselect = true
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {

                return openFileDialog.FileNames;
            }
            return Array.Empty<string>();
        }
        /// <summary>
        /// 选择图片文件
        /// </summary>
        /// <returns></returns>
        public static string PickImageFile()
        {
            OpenFileDialog openFileDialog = new OpenFileDialog()
            {
                Filter = "JPEG Files(*.jpg)|*.jpg|PNG Files(*.png)|*.png|BMP Files(*.bmp)|*.bmp|所有文件（*.*）|*.*",
                Title = "选择学员图片！",
                CheckFileExists = true,
            };


            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                return openFileDialog.FileName;
            }
            return null;
        }

        public static string[] PickImageFiles()
        {
            OpenFileDialog openFileDialog = new OpenFileDialog()
            {
                Filter = "JPEG Files(*.jpg)|*.jpg|PNG Files(*.png)|*.png|BMP Files(*.bmp)|*.bmp|所有文件（*.*）|*.*",
                Title = "选择学员图片！",
                CheckFileExists = true,
                Multiselect = true
            };
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                return openFileDialog.FileNames;
            }
            return Array.Empty<string>();
        }
        public static string SaveImageFile()
        {
            return null;
        }
    }
}
