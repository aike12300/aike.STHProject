using aike.STHProject.Infrastructure.Winforms;
using aike.STHProject.Models;
using aike.STHProject.Application.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using aike.STHProject.Core.Mappers;
using aike.STHProject.Core.Interface;
using aike.STHProject.Infrastructure.FilePath;

namespace aike.STHProject
{
    public partial class FrmDeviceData : Form
    {
        private readonly BindingList<RegisterMap> _bindList;//这里用的PropertyChanged

        public FrmDeviceData(IRegisterMap map)
        {
            
            InitializeComponent();

            

            SetDataGridView(dgvDeviceData);

            _bindList = new BindingList<RegisterMap>((IList<RegisterMap>)map.Maps);
            dgvDeviceData.DataSource = _bindList;
            
        }
        private ITagManager TagManager {  get; set; }
        /// <summary>
        /// 设置DGV显示样式及行号
        /// </summary>
        private void SetDataGridView(DataGridView dataGridView)
        {
            dataGridView.AutoGenerateColumns = false;
            dataGridView.RowPostPaint += (sender, e) => new DataGridViewHelper().RowPostPaint(dataGridView, e);
            new DataGridViewHelper().DgvStyle1(dataGridView);
        }


    }
}
