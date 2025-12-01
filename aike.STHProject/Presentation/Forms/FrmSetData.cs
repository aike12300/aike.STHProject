using aike.STHProject.Application.Services;
using aike.STHProject.Core.Interface;
using aike.STHProject.Infrastructure.Winforms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace aike.STHProject.Presentation.Forms
{
    public partial class FrmSetData : Form
    {
        public FrmSetData(IDeviceService deviceService, ushort startAddress)
        {
            InitializeComponent();
            DeviceService = deviceService;
            StartAddress = startAddress;
            SlaveAddress = ConfigService.RootConfig.SerialPortConfig.SlaveAddress;
        }

        private ushort StartAddress { get; }
        private byte SlaveAddress { get; }
        private IDeviceService DeviceService { get; }
        private async void BtnWrite_Click(object sender, EventArgs e)
        {
            string dataStr = txbValue.Text.Trim();
            if (string.IsNullOrWhiteSpace(dataStr))
            {
                MessageHelper.Information("请输入设定值！");
                txbValue.Focus();
                return;
            }

            if (!ushort.TryParse(dataStr, out ushort data))
            {
                MessageHelper.Information("请输入正确的数值！设定值必须是无符号 16 位整数 (0-65535)！");
                txbValue.Focus();
                return;
            }
            var result = await DeviceService.WriteSingleRegisterAsync(SlaveAddress, StartAddress, data);
            if (result.IsSuccess)
            {
                MessageHelper.Information("设定成功！");
                this.Close();
            }
            else
            {
                MessageHelper.Error($"设定失败！{result.Message}");
            }
        }
    }
}
