using aike.STHProject.Application.Services;
using aike.STHProject.Core.Models;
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
    public partial class FrmTHConfig : Form
    {
        public FrmTHConfig()
        {
            InitializeComponent();

            LoadTHConfigToUI();
        }
        private RootConfig RootConfig => ConfigService.RootConfig;
        /// <summary>
        /// 读取温湿度配置
        /// </summary>
        private void LoadTHConfigToUI()
        {
            nuTemperatureSet.Value = (decimal)RootConfig.THConfig.TemperatureSet;
            nuTemperatureHys.Value = (decimal)RootConfig.THConfig.TemperatureHys;
            nuTemperatureAlarm.Value = (decimal)RootConfig.THConfig.TemperatureAlarm;

            nuHumiditySet.Value = (decimal)RootConfig.THConfig.HumiditySet;
            nuHumidityHys.Value = (decimal)RootConfig.THConfig.HumidityHys;
            nuHumidityAlarm.Value = (decimal)RootConfig.THConfig.HumidityAlarm;

        }


        /// <summary>
        /// 保存温湿度配置
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnSaveTHConfig_Click(object sender, EventArgs e)
        {
            RootConfig.THConfig.TemperatureSet = (float)nuTemperatureSet.Value;
            RootConfig.THConfig.TemperatureHys = (float)nuTemperatureHys.Value;
            RootConfig.THConfig.TemperatureAlarm = (float)nuTemperatureAlarm.Value;

            RootConfig.THConfig.HumiditySet = (float)nuHumiditySet.Value;
            RootConfig.THConfig.HumidityHys = (float)nuHumidityHys.Value;
            RootConfig.THConfig.HumidityAlarm = (float)nuHumidityAlarm.Value;

            var result = ConfigService.SaveConfig(RootConfig);
            if (!result.IsSuccess)
                MessageHelper.Information(result.Message);


        }

        private void nuTemperatureSet_ValueChanged(object sender, EventArgs e)
        {
            RootConfig.THConfig.TemperatureSet = (float)nuTemperatureSet.Value;
        }

        private void nuTemperatureHys_ValueChanged(object sender, EventArgs e)
        {
            RootConfig.THConfig.TemperatureHys = (float)nuTemperatureHys.Value;
        }

        private void nuTemperatureAlarm_ValueChanged(object sender, EventArgs e)
        {
            RootConfig.THConfig.TemperatureAlarm = (float)nuTemperatureAlarm.Value;
        }

        private void nuHumiditySet_ValueChanged(object sender, EventArgs e)
        {
            RootConfig.THConfig.HumiditySet = (float)nuHumiditySet.Value;
        }

        private void nuHumidityHys_ValueChanged(object sender, EventArgs e)
        {
            RootConfig.THConfig.HumidityHys = (float)nuHumidityHys.Value;
        }

        private void nuHumidityAlarm_ValueChanged(object sender, EventArgs e)
        {
            RootConfig.THConfig.HumidityAlarm = (float)nuHumidityAlarm.Value;
        }

        private void btnCannelModify_Click(object sender, EventArgs e)
        {
            LoadTHConfigToUI();
        }
    }
}
