using aike.STHProject.Application.Services;
using aike.STHProject.Core.Enums;
using aike.STHProject.Core.Interface;
using aike.STHProject.Core.Models;
using aike.STHProject.Infrastructure.StateMachine;
using aike.STHProject.Infrastructure.Winforms;
using aike.STHProject.Infrastructure.WinForms;
using aike.STHProject.Presentation.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using thinger.CommonControlLib;




namespace aike.STHProject
{
    public partial class FrmMain : Form
    {
        protected override bool ShowFocusCues => false;   // 去掉所有按钮的焦点虚线框

        private IDeviceService DeviceService { get; set; }
        private IStateMachinePoller StateMachinePoller { get; set; }
        private SemaphoreSlim ConnectLock { get; set; } = new SemaphoreSlim(1, 1);
        private IDevicePoller DevicePoller { get; set; }

        private FrmTHDataChart _frmTHDataChart;
        private FrmDeviceData _frmDeviceData;
        private FrmRegisterMap _frmRegisterMap;
        private FrmPollerHostState _frmPollerHostState;
        private FrmPollerHostConfig _frmPollerHostConfig;
        private FrmSerialPortConfig _frmSerialPortConfig;
        private FrmTHConfig _frmTHConfig;
        private FrmDeviceDataSet _frmDeviceDataSet;

        private bool BtnHeatingState { get; set; }
        private bool BtnVertilatingState { get; set; }
        private bool WarningLightTemperature { get; set; }
        private bool WarningLightHumidity { get; set; }

        private IModbusAduArchive AduArchive { get; set; }

        private IRegisterMap Maps { get; set; }
        private ILogger Logger { get; set; }
        private ITagManager TagManager { get; set; }
        private IRegisterMapArchive HistoryArchive { get; set; }
        private DateTime StartTime { get; } = DateTime.Now;
        public FrmMain(IDeviceService deviceService, IDevicePoller devicePoller, IStateMachinePoller stateMachinePoller,
            ILogger logger, ITagManager tagManager, IRegisterMapArchive historyArchive, IRegisterMap maps,
            IModbusAduArchive aduArchive)
        {
            InitializeComponent();

            DeviceService = deviceService;
            DevicePoller = devicePoller;
            StateMachinePoller = stateMachinePoller;
            Logger = logger;
            TagManager = tagManager;
            HistoryArchive = historyArchive;

            Maps = maps;
            AduArchive = aduArchive;
            aduArchive.Start();

            HistoryArchive.Start();

            RefreshUI();

            FormHelper.HideFocusRectangle(this);

        }

        private void TimerRefreshUI_Tick(object sender, EventArgs e)
        {
            tsslCurrentTime.Text = DateTime.Now.ToString("F");
            tsslRuningTime.Text = (DateTime.Now - StartTime).ToString(@"hh\:mm\:ss");
            RefreshUI();

        }

        /// <summary>
        /// 连接设备
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void btnDeviceConnect_Click(object sender, EventArgs e)
        {
            btnDeviceConnect.Enabled = false;
            await ConnectLock.WaitAsync();
            try
            {
                if (!DeviceService.IsConnected)
                    TryConnect();
                else
                    await TryDisconnectAsync();


            }
            finally
            {
                ConnectLock.Release();
                btnDeviceConnect.Enabled = true;
                RefreshUI();
            }

        }

        /// <summary>
        /// 连接设备
        /// </summary>
        /// <returns></returns>
        private bool TryConnect()
        {
            var result = DeviceService.Connect();
            if (!result.IsSuccess)
            {
                MessageHelper.Information(result.Message);
                Logger.Error(LogType.SerialPort, result.Message);
                return false;
            }
            Logger.Info(LogType.SerialPort, result.Message);

            return result.IsSuccess;
        }

        /// <summary>
        /// 断开设备
        /// </summary>
        /// <returns></returns>
        private async Task TryDisconnectAsync()
        {

            if (StateMachinePoller.IsRunning)
                StateMachinePoller.Stop();

            if (DevicePoller.IsPollering)
                await DevicePoller?.StopAsync();

            var result = DeviceService.Disconnect();//断开串口
            Logger.Info(LogType.SerialPort, result.Message);


        }

        /// <summary>
        /// 刷新连接按钮状态
        /// </summary>
        private void RefreshUI()
        {
            btnDeviceConnect.Text = DeviceService.IsConnected ? "断开设备" : "连接设备";
            btnDeviceConnect.BackColor = DeviceService.IsConnected ? Color.LimeGreen : Color.Firebrick;
            btnDeviceConnect.ForeColor = Color.White;
            ledSerialPortState.LedState = DeviceService.IsConnected ? 1 : 0;

            btnDevicePoller.Text = DevicePoller.IsPollering ? "停止轮询" : "启动轮询";
            btnDevicePoller.BackColor = DevicePoller.IsPollering ? Color.LimeGreen : Color.Firebrick;
            btnDevicePoller.ForeColor = Color.White;
            ledDevicePollerState.LedState = DevicePoller.IsPollering ? 1 : 0;


            btnStateMachinePoller.Text = StateMachinePoller.IsRunning ? "停止状态机" : "启动状态机";
            btnStateMachinePoller.BackColor = StateMachinePoller.IsRunning ? Color.LimeGreen : Color.Firebrick;
            btnStateMachinePoller.ForeColor = Color.White;
            ledStateMachinePollerState.LedState = StateMachinePoller.IsRunning ? 1 : 0;
            ckbAutoControl.Checked = StateMachinePoller.IsRunning;
            lblStateMachinePollerState.Text = StateMachinePoller.CurrentState.ToString().ToUpper();

            equipHouse.Image = BtnHeatingState ? Properties.Resources.on : Properties.Resources.off;
            btnHeating.Text = BtnHeatingState ? "停止加热" : "启动加热";
            btnHeating.BackColor = BtnHeatingState ? Color.Orange : Color.DarkSlateBlue;
            btnHeating.ForeColor = BtnHeatingState ? Color.Black : Color.White;

            equipMotor.IsRun = BtnVertilatingState;
            btnVertilating.Text = BtnVertilatingState ? "停止通风" : "启动通风";
            btnVertilating.BackColor = BtnVertilatingState ? Color.Orange : Color.DarkSlateBlue;
            btnVertilating.ForeColor = BtnVertilatingState ? Color.Black : Color.White;

            warningLightTemperature.IsWarning = WarningLightTemperature;
            warningLightHunidity.IsWarning = WarningLightHumidity;


        }

        /// <summary>
        /// 刷新UI断开状态
        /// </summary>
        private void RefreshDisconnectState()
        {
            meterTemperature.CurrentValue = 0;
            meterHumidity.Value = 0;
            meterHumidity.ValueColor = Color.Gray;

            lbltemperature.Text = "00.00";
            lblHumidity.Text = "00.00";

            warningLightTemperature.IsWarning = false;

            //equipHouse.Image = Properties.Resources.off;
            equipHouse.Image = Image.FromFile(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "Images", "off.png"));
            equipMotor.IsRun = false;
        }

        /// <summary>
        /// 启动轮询器
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void btnDevicePoller_Click(object sender, EventArgs e)
        {
            if (!DeviceService.IsConnected)
            {
                MessageHelper.Information("串口未连接，请先连接串口！");
                return;
            }

            btnDevicePoller.Enabled = false;
            try
            {
                if (!DevicePoller.IsPollering)
                {
                    DevicePoller.StartAsync();
                }
                else
                {
                    if (StateMachinePoller.IsRunning)
                        StateMachinePoller.Stop();

                    await DevicePoller.StopAsync();

                    RefreshDisconnectState();
                }
            }
            finally
            {
                btnDevicePoller.Enabled = true;

                RefreshUI();

            }

        }

        /// <summary>
        /// 启动状态机
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnStateMachinePoller_Click(object sender, EventArgs e)
        {

            //var btn = sender as Button;
            //bool isRunning = !(bool)(btn.Tag ?? false);

            //btn.Tag = isRunning;
            //btn.Text = isRunning ? "停止状态机" : "启动状态机";

            if (!DeviceService.IsConnected)
            {
                MessageHelper.Information("串口未连接，请先连接串口！");
                return;
            }

            if (!DevicePoller.IsPollering)
            {
                MessageHelper.Information("轮询器未启动，请先启动轮询器！");
                return;

            }

            if (!StateMachinePoller.IsRunning)
                StateMachinePoller.Start();
            else
                StateMachinePoller.Stop();


            RefreshUI();

        }

        /// <summary>
        /// 加热
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnHeating_Click(object sender, EventArgs e)
        {
            if (DevicePoller.IsPollering)
                if (StateMachinePoller.CurrentState == DeviceState.Idle)
                    if (!TagManager.GetTagValue<bool>("DO1状态"))
                        StateMachinePoller.ManualTemperatureON();
                    else
                        StateMachinePoller.ManualTemperatureOFF();

        }

        /// <summary>
        /// 通风
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnVertilating_Click(object sender, EventArgs e)
        {
            if (DevicePoller.IsPollering)
                if (StateMachinePoller.CurrentState == DeviceState.Idle)
                    if (!TagManager.GetTagValue<bool>("DO2状态"))
                        StateMachinePoller.ManualHumidityON();
                    else
                        StateMachinePoller.ManualHumidityOFF();

        }



        private void btnRestTemperatureAlarm_Click(object sender, EventArgs e)
        {
            if (StateMachinePoller.CurrentState == DeviceState.Fault)
                StateMachinePoller.ResetTemperatureAlarm();


            if (StateMachinePoller.CurrentState == DeviceState.Idle)
                if (TagManager.GetTagValue<bool>("DO3状态"))
                    StateMachinePoller.ResetTemperatureAlarm();

        }
        private void btnResetHumidityAlarm_Click(object sender, EventArgs e)
        {
            if (StateMachinePoller.CurrentState == DeviceState.Fault)
                StateMachinePoller.ResetHumidityAlarm();


            if (StateMachinePoller.CurrentState == DeviceState.Idle)
                if (TagManager.GetTagValue<bool>("DO4状态"))
                    StateMachinePoller.ResetHumidityAlarm();
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            var node = TagManager.GetTreeNode("电机占位");
            node.NodeTagChanged += Node_TagChanged;

            var doNode = TagManager.GetTreeNode("DO状态占位");
            doNode.NodeTagChanged += DoNode_TagChanged;

            Logger.OnLogged += Logger_OnLogged;




        }


        /// <summary>
        /// 退出程序
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void FrmMain_FormClosing(object sender, FormClosingEventArgs e)
        {

            // 先问用户，再决定是否释放
            DialogResult result = MessageBox.Show("您确认要退出吗？", "退出询问！", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (result == DialogResult.Cancel)
            {
                e.Cancel = true;
                return;
            }
            // 真正要退了才释放
            DevicePoller.StopAsync();
            HistoryArchive.Stop();
            Logger.OnLogged -= Logger_OnLogged;

            AduArchive.Stop();
        }


        /// <summary>
        /// 窗体日志显示
        /// </summary>
        /// <param name="logItem"></param>
        private void Logger_OnLogged(LogItem logItem)
        {
            var item = new ListViewItem(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
            item.SubItems.Add(logItem.Level.ToString());
            item.SubItems.Add(logItem.Message);

            BeginInvoke(new Action(() =>
            {

                listViewLogger.Items.Insert(0, item);
                if (listViewLogger.Items.Count > 20)
                    listViewLogger.Items.RemoveAt(listViewLogger.Items.Count - 1);
            }));
        }

        /// <summary>
        /// DO状态响应事件
        /// </summary>
        /// <param name="tagName"></param>
        /// <param name="engineeringValue"></param>
        /// <param name="rawValue"></param>
        private void DoNode_TagChanged(string tagName, object engineeringValue, object rawValue)
        {
            switch (tagName)
            {
                case "DO1状态":
                    BtnHeatingState = (bool)engineeringValue;
                    BeginInvoke(new Action(() => RefreshUI()));
                    break;
                case "DO2状态":
                    BtnVertilatingState = (bool)engineeringValue;
                    BeginInvoke(new Action(() => RefreshUI()));
                    break;
                case "DO3状态":
                    WarningLightTemperature = (bool)engineeringValue;
                    BeginInvoke(new Action(() => RefreshUI()));
                    break;
                case "DO4状态":
                    WarningLightHumidity = (bool)engineeringValue;
                    BeginInvoke(new Action(() => RefreshUI()));
                    break;
            }
        }


        /// <summary>
        ///  寄存器相应事件
        /// </summary>
        /// <param name="tagName"></param>
        /// <param name="engineeringValue"></param>
        /// <param name="rawValue"></param>
        private void Node_TagChanged(string tagName, object engineeringValue, object rawValue)
        {
            switch (tagName)
            {
                case "1号温度":
                    BeginInvoke(new Action(() =>
                    {
                        var temperature = Convert.ToDouble(engineeringValue);
                        meterTemperature.CurrentValue = (float)temperature;
                        lbltemperature.Text = $"{temperature}℃";
                    }));

                    break;
                case "1号湿度":
                    BeginInvoke(new Action(() =>
                    {
                        var humidity = Convert.ToDouble(engineeringValue);
                        meterHumidity.Value = (int)humidity;
                        lblHumidity.Text = $"{humidity:F1}%";
                    }));


                    break;


            }

        }




        private void tsmiTHChart_Click(object sender, EventArgs e)
        {

            FormHelper.CreateOrShowForm(ref _frmTHDataChart, () => new FrmTHDataChart(TagManager));
        }

        private void tsmiDeviceData_Click(object sender, EventArgs e)
        {

            FormHelper.CreateOrShowForm(ref _frmDeviceData, () => new FrmDeviceData(Maps));
        }

        private void tsmiRegisterMap_Click(object sender, EventArgs e)
        {

            FormHelper.CreateOrShowForm(ref _frmRegisterMap, () => new FrmRegisterMap(HistoryArchive));
        }

        private void tmsiPollerHostState_Click(object sender, EventArgs e)
        {

            FormHelper.CreateOrShowForm(ref _frmPollerHostState, () => new FrmPollerHostState(DevicePoller));
        }

        private void tsmiPollerHostConfig_Click(object sender, EventArgs e)
        {

            FormHelper.CreateOrShowForm(ref _frmPollerHostConfig, () => new FrmPollerHostConfig());
        }

        private void tsmiSerialPortConfig_Click(object sender, EventArgs e)
        {
            FormHelper.CreateOrShowForm(ref _frmSerialPortConfig, () => new FrmSerialPortConfig());
        }

        private void tsmiTHConfig_Click(object sender, EventArgs e)
        {
            FormHelper.CreateOrShowForm(ref _frmTHConfig, () => new FrmTHConfig());
        }

        private void tsmiDeviceDataSet_Click(object sender, EventArgs e)
        {
            FormHelper.CreateOrShowForm(ref _frmDeviceDataSet, () => new FrmDeviceDataSet(TagManager, DeviceService));
        }
    }
}
