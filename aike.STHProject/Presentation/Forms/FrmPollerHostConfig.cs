using aike.STHProject.Application.Services;
using aike.STHProject.Core.Models;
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
    public partial class FrmPollerHostConfig : Form
    {
        public FrmPollerHostConfig()
        {
            InitializeComponent();

            LoadConfigToUI();
        }
        private RootConfig RootConfig => ConfigService.RootConfig;


        private void LoadConfigToUI()
        {

            nudCoilStartAddress.Value = RootConfig.PollerHostConfig.Coil.StartAddress;
            nudCoilLength.Value = RootConfig.PollerHostConfig.Coil.Length;
            nudCoilInterval.Value = RootConfig.PollerHostConfig.Coil.Interval;


            nudInputStartAddress.Value = RootConfig.PollerHostConfig.Input.StartAddress;
            nudInputLength.Value = RootConfig.PollerHostConfig.Input.Length;
            nudInputInterval.Value = RootConfig.PollerHostConfig.Input.Interval;


            nudHoldingRegisterStartAddress.Value = RootConfig.PollerHostConfig.HoldingRegister.StartAddress;
            nudHoldingRegisterLength.Value = RootConfig.PollerHostConfig.HoldingRegister.Length;
            nudHoldingRegistInterval.Value = RootConfig.PollerHostConfig.HoldingRegister.Interval;


            nudInputRegisterStartAddress.Value = RootConfig.PollerHostConfig.InputRegister.StartAddress;
            nudInputRegisterLength.Value = RootConfig.PollerHostConfig.InputRegister.Length;
            nudInputRegisterInterval.Value = RootConfig.PollerHostConfig.InputRegister.Interval;
        }

        private void btnSaveConfig_Click(object sender, EventArgs e)
        {

            RootConfig.PollerHostConfig.Coil.StartAddress = (ushort)nudCoilStartAddress.Value;
            RootConfig.PollerHostConfig.Coil.Length = (ushort)nudCoilLength.Value;
            RootConfig.PollerHostConfig.Coil.Interval = (int)nudCoilInterval.Value;


            RootConfig.PollerHostConfig.Input.StartAddress = (ushort)nudInputStartAddress.Value;
            RootConfig.PollerHostConfig.Input.Length = (ushort)nudInputLength.Value;
            RootConfig.PollerHostConfig.Input.Interval = (int)nudInputInterval.Value;


            RootConfig.PollerHostConfig.HoldingRegister.StartAddress = (ushort)nudHoldingRegisterStartAddress.Value;
            RootConfig.PollerHostConfig.HoldingRegister.Length = (ushort)nudHoldingRegisterLength.Value;
            RootConfig.PollerHostConfig.HoldingRegister.Interval = (int)nudHoldingRegistInterval.Value;


            RootConfig.PollerHostConfig.InputRegister.StartAddress = (ushort)nudInputRegisterStartAddress.Value;
            RootConfig.PollerHostConfig.InputRegister.Length = (ushort)nudInputRegisterLength.Value;
            RootConfig.PollerHostConfig.InputRegister.Interval = (ushort)nudInputRegisterInterval.Value;

            
            var result = ConfigService.SaveConfig(RootConfig);
            if(!result.IsSuccess)
                return;
        }

        private void btnCannelModify_Click(object sender, EventArgs e)
        {
            LoadConfigToUI();
        }
    }
}
