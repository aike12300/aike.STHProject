using aike.STHProject.Application.Services;
using aike.STHProject.Core.Interface;
using aike.STHProject.Infrastructure.ObjectTree;
using aike.STHProject.Models;
using aike.STHProject.Presentation.Forms;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Text;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace aike.STHProject
{
    public partial class FrmDeviceDataSet : Form
    {
        /// <summary>
        /// 初始化设备状态窗体，显示线圈和离散输入状态
        /// </summary>
        /// <param name="coils"></param>
        /// <param name="discretes"></param>
        public FrmDeviceDataSet(ITagManager tagManager, IDeviceService deviceService)
        {
            InitializeComponent();

            DeviceService = deviceService;
            TagManager = tagManager;
            SlaveAddress = ConfigService.RootConfig.SerialPortConfig.SlaveAddress;
            InputNode.NodeTagChanged += InputNode_NodeTagChanged;
            CoilNode.NodeTagChanged += DoNode_NodeTagChanged;
            InputRegisterNode.NodeTagChanged += InputRegisterNode_NodeTagChanged;
            HoldingRegisgerNode.NodeTagChanged += HoldingRegisgerNode_NodeTagChanged;

        }


        private FrmSetData FrmSetData { get; set; }
        private ITagManager TagManager { get; }
        private TagNode InputNode => TagManager.GetTreeNode("DI状态占位");
        private TagNode CoilNode => TagManager.GetTreeNode("DO状态占位");
        private TagNode InputRegisterNode => TagManager.GetTreeNode("风机占位");
        private TagNode HoldingRegisgerNode => TagManager.GetTreeNode("电机占位");
        private IDeviceService DeviceService { get; }
        private byte SlaveAddress { get; }
        static Image _on = Properties.Resources.绿;
        static Image _off = Properties.Resources.红;

        private bool[] Inputs { get; set; } = new bool[ConfigService.RootConfig.PollerHostConfig.Input.Length];
        private bool[] Coils { get; set; } = new bool[ConfigService.RootConfig.PollerHostConfig.Coil.Length];
        private ushort[] InputRegisters { get; set; } = new ushort[ConfigService.RootConfig.PollerHostConfig.InputRegister.Length];
        private ushort[] HoldingRegisters { get; set; } = new ushort[ConfigService.RootConfig.PollerHostConfig.HoldingRegister.Length];

        private void timer_Tick(object sender, EventArgs e)
        {
            //var resultInputs = await DeviceService.ReadInputsAsync(SlaveAddress, 0, 8);
            //if (resultInputs.IsSuccess) Inputs = resultInputs.Data;
            //var resultCoils = await DeviceService.ReadCoilsAsync(SlaveAddress, 0, 8);
            //if (resultCoils.IsSuccess) Coils = resultCoils.Data;
            RefreshUI();

        }

        private void RefreshUI()
        {
            BeginInvoke(new Action(() =>
            {
                RefreshInput();
                RefreshCoil();
                RefreshInputRegister();
                RefreshHoldingRegister();
            }));


        }

        private void RefreshInput()
        {
            lblInput1.Text = Inputs[0] ? "TRUE" : "FALSE";
            lblInput1.BackColor = Inputs[0] ? Color.LimeGreen : Color.Firebrick;
            lblInput1.ForeColor = Color.White;
            lblInput2.Text = Inputs[1] ? "TRUE" : "FALSE";
            lblInput2.BackColor = Inputs[1] ? Color.LimeGreen : Color.Firebrick;
            lblInput2.ForeColor = Color.White;
            lblInput3.Text = Inputs[2] ? "TRUE" : "FALSE";
            lblInput3.BackColor = Inputs[2] ? Color.LimeGreen : Color.Firebrick;
            lblInput3.ForeColor = Color.White;
            lblInput4.Text = Inputs[3] ? "TRUE" : "FALSE";
            lblInput4.BackColor = Inputs[3] ? Color.LimeGreen : Color.Firebrick;
            lblInput4.ForeColor = Color.White;
            lblInput5.Text = Inputs[4] ? "TRUE" : "FALSE";
            lblInput5.BackColor = Inputs[4] ? Color.LimeGreen : Color.Firebrick;
            lblInput5.ForeColor = Color.White;
            lblInput6.Text = Inputs[5] ? "TRUE" : "FALSE";
            lblInput6.BackColor = Inputs[5] ? Color.LimeGreen : Color.Firebrick;
            lblInput6.ForeColor = Color.White;
            lblInput7.Text = Inputs[6] ? "TRUE" : "FALSE";
            lblInput7.BackColor = Inputs[6] ? Color.LimeGreen : Color.Firebrick;
            lblInput7.ForeColor = Color.White;
            lblInput8.Text = Inputs[7] ? "TRUE" : "FALSE";
            lblInput8.BackColor = Inputs[7] ? Color.LimeGreen : Color.Firebrick;
            lblInput8.ForeColor = Color.White;
        }
        private void RefreshCoil()
        {
            lblCoil1.Text = Coils[0] ? "TRUE" : "FALSE";
            lblCoil1.BackColor = Coils[0] ? Color.LimeGreen : Color.Firebrick;
            lblCoil1.ForeColor = Color.White;
            lblCoil2.Text = Coils[1] ? "TRUE" : "FALSE";
            lblCoil2.BackColor = Coils[1] ? Color.LimeGreen : Color.Firebrick;
            lblCoil2.ForeColor = Color.White;
            lblCoil3.Text = Coils[2] ? "TRUE" : "FALSE";
            lblCoil3.BackColor = Coils[2] ? Color.LimeGreen : Color.Firebrick;
            lblCoil3.ForeColor = Color.White;
            lblCoil4.Text = Coils[3] ? "TRUE" : "FALSE";
            lblCoil4.BackColor = Coils[3] ? Color.LimeGreen : Color.Firebrick;
            lblCoil4.ForeColor = Color.White;
            lblCoil5.Text = Coils[4] ? "TRUE" : "FALSE";
            lblCoil5.BackColor = Coils[4] ? Color.LimeGreen : Color.Firebrick;
            lblCoil5.ForeColor = Color.White;
            lblCoil6.Text = Coils[5] ? "TRUE" : "FALSE";
            lblCoil6.BackColor = Coils[5] ? Color.LimeGreen : Color.Firebrick;
            lblCoil6.ForeColor = Color.White;
            lblCoil7.Text = Coils[6] ? "TRUE" : "FALSE";
            lblCoil7.BackColor = Coils[6] ? Color.LimeGreen : Color.Firebrick;
            lblCoil7.ForeColor = Color.White;
            lblCoil8.Text = Coils[7] ? "TRUE" : "FALSE";
            lblCoil8.BackColor = Coils[7] ? Color.LimeGreen : Color.Firebrick;
            lblCoil8.ForeColor = Color.White;
        }
        private void RefreshInputRegister()
        {
            lblInputRegister1.Text = InputRegisters[0].ToString();
            lblInputRegister2.Text = InputRegisters[1].ToString();
            lblInputRegister3.Text = InputRegisters[2].ToString();
            lblInputRegister4.Text = InputRegisters[3].ToString();
            lblInputRegister5.Text = InputRegisters[4].ToString();
            lblInputRegister6.Text = InputRegisters[5].ToString();
            lblInputRegister7.Text = InputRegisters[6].ToString();
            lblInputRegister8.Text = InputRegisters[7].ToString();
        }
        private void RefreshHoldingRegister()
        {
            txbHoldingRegister1.Text = HoldingRegisters[0].ToString();
            txbHoldingRegister2.Text = HoldingRegisters[1].ToString();
            txbHoldingRegister3.Text = HoldingRegisters[2].ToString();
            txbHoldingRegister4.Text = HoldingRegisters[3].ToString();
            txbHoldingRegister5.Text = HoldingRegisters[4].ToString();
            txbHoldingRegister6.Text = HoldingRegisters[5].ToString();
            txbHoldingRegister7.Text = HoldingRegisters[6].ToString();
            txbHoldingRegister8.Text = HoldingRegisters[7].ToString();
            txbHoldingRegister9.Text = HoldingRegisters[8].ToString();
            txbHoldingRegister10.Text = HoldingRegisters[9].ToString();
            txbHoldingRegister11.Text = HoldingRegisters[10].ToString();
            txbHoldingRegister12.Text = HoldingRegisters[11].ToString();
            txbHoldingRegister13.Text = HoldingRegisters[12].ToString();
            txbHoldingRegister14.Text = HoldingRegisters[13].ToString();
            txbHoldingRegister15.Text = HoldingRegisters[14].ToString();
            txbHoldingRegister16.Text = HoldingRegisters[15].ToString();
            txbHoldingRegister17.Text = HoldingRegisters[16].ToString();
            txbHoldingRegister18.Text = HoldingRegisters[17].ToString();
            txbHoldingRegister19.Text = HoldingRegisters[18].ToString();
            txbHoldingRegister20.Text = HoldingRegisters[19].ToString();

        }
        /// <summary>
        /// 窗体加载时，订阅数据中心的线圈数据接收事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void FrmDeviceState_Load(object sender, EventArgs e)
        {
            timer.Start();

        }

        /// <summary>
        /// 窗体关闭时，取消订阅数据中心的线圈数据接收事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void FrmDeviceState_FormClosing(object sender, FormClosingEventArgs e)
        {
            InputNode.NodeTagChanged -= InputNode_NodeTagChanged;
            CoilNode.NodeTagChanged -= DoNode_NodeTagChanged;
            InputRegisterNode.NodeTagChanged -= InputRegisterNode_NodeTagChanged;
            HoldingRegisgerNode.NodeTagChanged -= HoldingRegisgerNode_NodeTagChanged;
            timer.Stop();
            timer.Dispose();
        }
        private void InputNode_NodeTagChanged(string tagName, object engineeringValue, object value)
        {
            switch (tagName)
            {
                case "DI1状态":
                    Inputs[0] = (bool)value; break;
                case "DI2状态":
                    Inputs[1] = (bool)value; break;
                case "DI3状态":
                    Inputs[2] = (bool)value; break;
                case "DI4状态":
                    Inputs[3] = (bool)value; break;
                case "DI5状态":
                    Inputs[4] = (bool)value; break;
                case "DI6状态":
                    Inputs[5] = (bool)value; break;
                case "DI7状态":
                    Inputs[6] = (bool)value; break;
                case "DI8状态":
                    Inputs[7] = (bool)value; break;
            }
        }
        private void DoNode_NodeTagChanged(string tagName, object engineeringValue, object value)
        {

            switch (tagName)
            {
                case "DO1状态":
                    Coils[0] = (bool)value; break;
                case "DO2状态":
                    Coils[1] = (bool)value; break;
                case "DO3状态":
                    Coils[2] = (bool)value; break;
                case "DO4状态":
                    Coils[3] = (bool)value; break;
                case "DO5状态":
                    Coils[4] = (bool)value; break;
                case "DO6状态":
                    Coils[5] = (bool)value; break;
                case "DO7状态":
                    Coils[6] = (bool)value; break;
                case "DO8状态":
                    Coils[7] = (bool)value; break;

            }
        }
        private void InputRegisterNode_NodeTagChanged(string tagName, object engineeringValue, object value)
        {
            switch (tagName)
            {
                case "AI1数值3":
                    InputRegisters[0] = Convert.ToUInt16(value); break;
                case "AI2数值3":
                    InputRegisters[1] = Convert.ToUInt16(value); break;
                case "AI3数值3":
                    InputRegisters[2] = Convert.ToUInt16(value); break;
                case "AI4数值3":
                    InputRegisters[3] = Convert.ToUInt16(value); break;
                case "AI5数值3":
                    InputRegisters[4] = Convert.ToUInt16(value); break;
                case "AI6数值3":
                    InputRegisters[5] = Convert.ToUInt16(value); break;
                case "AI7数值3":
                    InputRegisters[6] = Convert.ToUInt16(value); break;
                case "AI8数值3":
                    InputRegisters[7] = Convert.ToUInt16(value); break;
            }
        }
        private void HoldingRegisgerNode_NodeTagChanged(string tagName, object engineeringValue, object value)
        {
            switch (tagName)
            {
                case "1号温度":
                    HoldingRegisters[0] = Convert.ToUInt16(value); break;
                case "1号湿度":
                    HoldingRegisters[1] = Convert.ToUInt16(value); break;
                case "2号温度":
                    HoldingRegisters[2] = Convert.ToUInt16(value); break;
                case "2号湿度":
                    HoldingRegisters[3] = Convert.ToUInt16(value); break;
                case "3号温度":
                    HoldingRegisters[4] = Convert.ToUInt16(value); break;
                case "3号湿度":
                    HoldingRegisters[5] = Convert.ToUInt16(value); break;
                case "4号温度":
                    HoldingRegisters[6] = Convert.ToUInt16(value); break;
                case "4号湿度":
                    HoldingRegisters[7] = Convert.ToUInt16(value); break;
                case "DI输入（16位）":
                    HoldingRegisters[8] = Convert.ToUInt16(value); break;
                case "DI输出（16位）":
                    HoldingRegisters[9] = Convert.ToUInt16(value); break;
                case "AI1数值4":
                    HoldingRegisters[10] = Convert.ToUInt16(value); break;
                case "AI2数值4":
                    HoldingRegisters[11] = Convert.ToUInt16(value); break;
                case "AI3数值4":
                    HoldingRegisters[12] = Convert.ToUInt16(value); break;
                case "AI4数值4":
                    HoldingRegisters[13] = Convert.ToUInt16(value); break;
                case "AI5数值4":
                    HoldingRegisters[14] = Convert.ToUInt16(value); break;
                case "AI6数值4":
                    HoldingRegisters[15] = Convert.ToUInt16(value); break;
                case "AI7数值4":
                    HoldingRegisters[16] = Convert.ToUInt16(value); break;
                case "AI8数值4":
                    HoldingRegisters[17] = Convert.ToUInt16(value); break;
                case "从站地址":
                    HoldingRegisters[18] = Convert.ToUInt16(value); break;
                case "波特率":
                    HoldingRegisters[19] = Convert.ToUInt16(value); break;


            }
        }





        private void lblCoil1_Click(object sender, EventArgs e) => DeviceService.WriteSingleCoilAsync(SlaveAddress, 0, !Coils[0]);

        private void lblCoil2_Click(object sender, EventArgs e) => DeviceService.WriteSingleCoilAsync(SlaveAddress, 1, !Coils[1]);

        private void lblCoil3_Click(object sender, EventArgs e) => DeviceService.WriteSingleCoilAsync(SlaveAddress, 2, !Coils[2]);

        private void lblCoil4_Click(object sender, EventArgs e) => DeviceService.WriteSingleCoilAsync(SlaveAddress, 3, !Coils[3]);

        private void lblCoil5_Click(object sender, EventArgs e) => DeviceService.WriteSingleCoilAsync(SlaveAddress, 4, !Coils[4]);

        private void lblCoil6_Click(object sender, EventArgs e) => DeviceService.WriteSingleCoilAsync(SlaveAddress, 5, !Coils[5]);

        private void lblCoil7_Click(object sender, EventArgs e) => DeviceService.WriteSingleCoilAsync(SlaveAddress, 6, !Coils[6]);

        private void lblCoil8_Click(object sender, EventArgs e) => DeviceService.WriteSingleCoilAsync(SlaveAddress, 7, !Coils[7]);

        private void btnAllCoilOn_Click(object sender, EventArgs e) => DeviceService.WriteMultipleCoilsAsync(SlaveAddress, 0, new bool[] { true, true, true, true, true, true, true, true });

        private void btnAllCoilOff_Click(object sender, EventArgs e) => DeviceService.WriteMultipleCoilsAsync(SlaveAddress, 0, new bool[] { false, false, false, false, false, false, false, false });



        private void btnHoldingRegister19_Click(object sender, EventArgs e)
        {

            FrmSetData = new FrmSetData(DeviceService, 18);
            FrmSetData.ShowDialog();
        }

        private void btnHoldingRegister20_Click(object sender, EventArgs e)
        {

            FrmSetData = new FrmSetData(DeviceService, 19);
            FrmSetData.ShowDialog();
        }

        private void btnHoldingRegister1_Click(object sender, EventArgs e)
        {

        }
    }
}
