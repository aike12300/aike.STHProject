using aike.STHProject.Application.Services;
using aike.STHProject.Core.Interface;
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
    public partial class FrmPollerHostState : Form
    {
        public FrmPollerHostState(IDevicePoller pollerHost)
        {
            InitializeComponent();
            PollerHost = pollerHost;
            pollerHost.PollerStataticsUpdated += PollerHost_PollerStataticsUpdated;
        }
        private IDevicePoller PollerHost { get; }
        private void PollerHost_PollerStataticsUpdated(PollerStatatics pollerStatatics)
        {
            BeginInvoke(new Action(() => RefreshPollerStatatics(pollerStatatics)));
        }

        private void RefreshPollerStatatics(PollerStatatics pollerStatatics)
        {
            lblCoilReadCount.Text = pollerStatatics.CoilReadCount.ToString();
            lblCoilErrorCount.Text = pollerStatatics.CoilErrorCount.ToString();
            lblCoilReadSlowCount.Text = pollerStatatics.CoilReadSlowCount.ToString();
            lblCoilSetReadTimeMS.Text = pollerStatatics.CoilSetReadTimeMS.ToString("F1");
            lblCoilReadTimeMS.Text = pollerStatatics.CoilReadTimeMS.ToString("F1");
            lblCoilReadTimeAvarageMS.Text = pollerStatatics.CoilReadTimeAvarageMS.ToString("F1");

            lblInputReadCount.Text = pollerStatatics.InputReadCount.ToString();
            lblInputErrorCount.Text = pollerStatatics.InputErrorCount.ToString();
            lblInputReadSlowCount.Text = pollerStatatics.InputReadSlowCount.ToString();
            lblInputSetReadTimeMS.Text = pollerStatatics.InputSetReadTimeMS.ToString("F1");
            lblInputReadTimeMS.Text = pollerStatatics.InputReadTimeMS.ToString("F1");
            lblInputReadTimeAvarageMS.Text = pollerStatatics.InputReadTimeAvarageMS.ToString("F1");

            lblHoldingRegisterReadCount.Text = pollerStatatics.HoldingRegisterReadCount.ToString();
            lblHoldingRegisterErrorCount.Text = pollerStatatics.HoldingRegisterErrorCount.ToString();
            lblHoldingRegisterReadSlowCount.Text = pollerStatatics.HoldingRegisterReadSlowCount.ToString();
            lblHoldingRegisterSetReadTimeMS.Text = pollerStatatics.HoldingRegisterSetReadTimeMS.ToString("F1");
            lblHoldingRegisterReadTimeMS.Text = pollerStatatics.HoildingRegisterReadTimeMS.ToString("F1");
            lblHoldingRegsiterReadTimeAvarageMS.Text = pollerStatatics.HoldingRegisterReadTimeAvarageMS.ToString("F1");

            lblInputRegisterReadCount.Text = pollerStatatics.InputRegisterReadCount.ToString();
            lblInputRegisterErrorCount.Text = pollerStatatics.InputRegisterErrorCount.ToString();
            lblInputRegisterReadSlowCount.Text = pollerStatatics.InputRegisterReadSlowCount.ToString();
            lblInputRegisterSetReadTimeMS.Text = pollerStatatics.InputRegisterSetReadTimeMS.ToString("F1");
            lblInputRegisterReadTimeMS.Text = pollerStatatics.InputRegisterReadTimeMS.ToString("F1");
            lblInputRegisterReadTimeAvarageMS.Text = pollerStatatics.InputRegsterReadTimeAvarageMS.ToString("F1");

            lblPollerHostLifePhase.Text = "轮询器状态：" + pollerStatatics.CuurentPhase.ToString();
        }

        private void FrmPollerHostState_FormClosing(object sender, FormClosingEventArgs e)
        {
            PollerHost.PollerStataticsUpdated -= PollerHost_PollerStataticsUpdated;
        }
    }
}
