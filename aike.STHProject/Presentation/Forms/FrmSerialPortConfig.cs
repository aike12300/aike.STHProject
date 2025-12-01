using aike.STHProject.Application.Services;
using aike.STHProject.Core.Models;
using aike.STHProject.Infrastructure.Winforms;
using aike.STHProject.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace aike.STHProject.Presentation.Forms
{
    public partial class FrmSerialPortConfig : Form
    {
        public FrmSerialPortConfig()
        {
            InitializeComponent();

            InitialSerialPort();

            LoadSerialPortConfigToUI();
        }

        public RootConfig RootConfig => ConfigService.RootConfig;

        /// <summary>
        /// 初始化串口
        /// </summary>
        public void InitialSerialPort()
        {
            cbbSlaveAddress.DataSource = SerialPortHelper.SlaveAddresses;
            //绑定串口号
            cbbPortName.DataSource = SerialPortHelper.PortNamesWithDescription;

            //绑定波特率
            cbbBaudRate.DataSource = SerialPortHelper.BaudRates;

            //绑定校验位
            cbbParity.DataSource = SerialPortHelper.Parities;

            //绑定数据位
            cbbDataBits.DataSource = SerialPortHelper.DataBits;

            //绑定停止位
            cbbStopBits.DataSource = SerialPortHelper.StopBits;

        }

        /// <summary>
        /// 加载串口配置
        /// </summary>
        private void LoadSerialPortConfigToUI()
        {
            cbbSlaveAddress.SelectedItem = RootConfig.SerialPortConfig.SlaveAddress;
            cbbPortName.SelectedItem = RootConfig.SerialPortConfig.PortName ?? "COM1";
            cbbBaudRate.SelectedItem = RootConfig.SerialPortConfig.BaudRate;
            cbbParity.SelectedItem = RootConfig.SerialPortConfig.Parity;
            cbbDataBits.SelectedItem = RootConfig.SerialPortConfig.DataBits;
            cbbStopBits.SelectedItem = RootConfig.SerialPortConfig.StopBits;
            nudReadTimeOut.Value = RootConfig.SerialPortConfig.ReadTimeout;
            nudWriteTimeOut.Value= RootConfig.SerialPortConfig.WriteTimeout;
        }


        /// <summary>
        /// 保存所有配置信息
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void butSaveSerialPortConfig_Click(object sender, EventArgs e)
        {

            //串口号、波特率、校验位、数据位、停止位是否选中
            if (cbbPortName.SelectedIndex == -1 || cbbBaudRate.SelectedIndex == -1 || cbbParity.SelectedIndex == -1 ||
                cbbDataBits.SelectedIndex == -1 || cbbStopBits.SelectedIndex == -1)
            {
                MessageHelper.Information("串口配置参数不正确！", "消息提示！");
                return;
            }

            //创建串口对象并封装数据

            RootConfig.SerialPortConfig.SlaveAddress = byte.Parse(cbbSlaveAddress.Text.Trim());
            RootConfig.SerialPortConfig.PortName = cbbPortName.Text;
            RootConfig.SerialPortConfig.BaudRate = Convert.ToInt32(cbbBaudRate.Text);
            RootConfig.SerialPortConfig.Parity = (Parity)Enum.Parse(typeof(Parity), cbbParity.Text);
            RootConfig.SerialPortConfig.DataBits = byte.Parse(cbbDataBits.Text);
            RootConfig.SerialPortConfig.StopBits = (StopBits)Enum.Parse(typeof(StopBits), cbbStopBits.Text);


            var result = ConfigService.SaveConfig(RootConfig);
            if (!result.IsSuccess)
                MessageHelper.Error(result.Message);



        }

        private void btnCannelModify_Click(object sender, EventArgs e)
        {
            LoadSerialPortConfigToUI();
        }
    }
}
