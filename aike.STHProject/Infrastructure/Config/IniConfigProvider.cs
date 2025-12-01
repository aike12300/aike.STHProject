using aike.STHProject.Infrastructure.FileSystem;
using aike.STHProject.Core.Models;
using aike.STHProject.Infrastructure.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using aike.STHProject.Core.Interface;
using aike.STHProject.Application.Services;
using aike.STHProject.Core.Enums;
using aike.STHProject.Infrastructure.FilePath;
using aike.STHProject.Shared;

namespace aike.STHProject.Infrastructure.Config
{
    /// <summary>
    /// Ini配置文件读取实现
    /// </summary>
    public class IniConfigProvider : IConfigService
    {
        /// <summary>
        /// INI配置文件路径
        /// </summary>
        private string IniConfigPath => ConfigFilePath.IniConfigPath;

        private ILogger Logger { get; set; }
        public IniConfigProvider(ILogger logger) { Logger = logger; }

        /// <summary>
        /// 读取配置文件，若失败则加载默认配置并保存
        /// </summary>
        /// <returns></returns>
        public ResultHelper<RootConfig> LoadOrCreateDefaultConfig()
        {
            if (!File.Exists(IniConfigPath))
            {
                Logger.Info(LogType.Config, $"配置文件不存在，准备加载默认配置并保存！文件路径:[{IniConfigPath}]");

                var defaultConfig = new RootConfig()
                {
                    SerialPortConfig = SerialPortConfig.LoadDefaults(),
                    THConfig = THConfig.LoadDefault(),
                    PollerHostConfig = new PollerHostConfig()
                    {
                        Coil = Coil.LoadDefault(),
                        Input = Input.LoadDefault(),
                        HoldingRegister = HoldingRegister.LoadDefault(),
                        InputRegister = InputRegister.LoadDefault(),
                    }
                };
                var saveResult = SaveConfig(defaultConfig);
                return saveResult.IsSuccess
                    ? ResultHelper<RootConfig>.OK(defaultConfig)
                    : ResultHelper<RootConfig>.Fail(saveResult.Message);
            }

            return LoadConfig();


        }

        private ResultHelper<RootConfig> LoadConfig()
        {
            try
            {
                var cfg = new RootConfig()
                {
                    //SerialPortConfig = ReadSerialPort(),
                    //THConfig = ReadTHConfig(),
                    //PollerHostConfig = ReadPollerHostConfig()

                    SerialPortConfig = IniHelper.Read<SerialPortConfig>(IniConfigPath, nameof(SerialPortConfig)),
                    THConfig = IniHelper.Read<THConfig>(IniConfigPath, nameof(THConfig)),
                    PollerHostConfig = new PollerHostConfig()
                    {
                        Coil = IniHelper.Read<Coil>(IniConfigPath, nameof(Coil)),
                        Input = IniHelper.Read<Input>(IniConfigPath, nameof(Input)),
                        HoldingRegister = IniHelper.Read<HoldingRegister>(IniConfigPath, nameof(HoldingRegister)),
                        InputRegister = IniHelper.Read<InputRegister>(IniConfigPath, nameof(InputRegister))
                    }
                };
                Logger.Info(LogType.Control, $"RootConfig配置加载成功！文件路径:[{ConfigFilePath.IniConfigPath}]");
                return ResultHelper<RootConfig>.OK(cfg);
            }
            catch (Exception ex)
            {

                return ResultHelper<RootConfig>.Exception(ex);
            }

        }

        private SerialPortConfig ReadSerialPort()
        {
            return new SerialPortConfig()
            {
                SlaveAddress = IniHelper.GetValue<byte>(IniConfigPath, nameof(SerialPortConfig), nameof(SerialPortConfig.SlaveAddress), 1),
                PortName = IniHelper.GetValue(IniConfigPath, nameof(SerialPortConfig), nameof(SerialPortConfig.PortName), "COM1"),
                BaudRate = IniHelper.GetValue<int>(IniConfigPath, nameof(SerialPortConfig), nameof(SerialPortConfig.BaudRate), 9600),
                Parity = (System.IO.Ports.Parity)Enum.Parse(typeof(System.IO.Ports.Parity), IniHelper.GetValue(IniConfigPath, nameof(SerialPortConfig), nameof(SerialPortConfig.Parity), "None")),
                DataBits = IniHelper.GetValue<byte>(IniConfigPath, nameof(SerialPortConfig), nameof(SerialPortConfig.DataBits), 8),
                StopBits = (System.IO.Ports.StopBits)Enum.Parse(typeof(System.IO.Ports.StopBits), IniHelper.GetValue(IniConfigPath, nameof(SerialPortConfig), nameof(SerialPortConfig.StopBits), "One")),
                ReadTimeout = IniHelper.GetValue(IniConfigPath, nameof(SerialPortConfig), nameof(SerialPortConfig.ReadTimeout), 1000),
                WriteTimeout = IniHelper.GetValue(IniConfigPath, nameof(SerialPortConfig), nameof(SerialPortConfig.WriteTimeout), 1000),
                
            };
        }

        private THConfig ReadTHConfig()
        {
            return new THConfig()
            {
                TemperatureSet = IniHelper.GetValue(IniConfigPath, nameof(THConfig), nameof(THConfig.TemperatureSet), 30),
                TemperatureHys = IniHelper.GetValue(IniConfigPath, nameof(THConfig), nameof(THConfig.TemperatureHys), 2),
                TemperatureAlarm = IniHelper.GetValue(IniConfigPath, nameof(THConfig), nameof(THConfig.TemperatureAlarm), 35),

                HumiditySet = IniHelper.GetValue(IniConfigPath, nameof(THConfig), nameof(THConfig.HumiditySet), 70),
                HumidityHys = IniHelper.GetValue(IniConfigPath, nameof(THConfig), nameof(THConfig.HumidityHys), 5),
                HumidityAlarm = IniHelper.GetValue(IniConfigPath, nameof(THConfig), nameof(THConfig.HumidityAlarm), 80)
            };
        }

        private PollerHostConfig ReadPollerHostConfig()
        {
            return new PollerHostConfig()
            {
                Coil = new Coil()
                {
                    StartAddress = IniHelper.GetValue<ushort>(IniConfigPath, nameof(Coil), nameof(Coil.StartAddress), 1),
                    Length = IniHelper.GetValue<ushort>(IniConfigPath, nameof(Coil), nameof(Coil.Length), 8),
                    Interval = IniHelper.GetValue(IniConfigPath, nameof(Coil), nameof(Coil.Interval), 500)
                },
                Input = new Input()
                {
                    StartAddress = IniHelper.GetValue<ushort>(IniConfigPath, nameof(Input), nameof(Input.StartAddress), 1),
                    Length = IniHelper.GetValue<ushort>(IniConfigPath, nameof(Input), nameof(Input.Length), 8),
                    Interval = IniHelper.GetValue(IniConfigPath, nameof(Input), nameof(Input.Interval), 500)
                },
                HoldingRegister = new HoldingRegister()
                {
                    StartAddress = IniHelper.GetValue<ushort>(IniConfigPath, nameof(HoldingRegister), nameof(HoldingRegister.StartAddress), 1),
                    Length = IniHelper.GetValue<ushort>(IniConfigPath, nameof(HoldingRegister), nameof(HoldingRegister.Length), 20),
                    Interval = IniHelper.GetValue(IniConfigPath, nameof(HoldingRegister), nameof(HoldingRegister.Interval), 500)
                },
                InputRegister = new InputRegister()
                {
                    StartAddress = IniHelper.GetValue<ushort>(IniConfigPath, nameof(InputRegister), nameof(InputRegister.StartAddress), 1),
                    Length = IniHelper.GetValue<ushort>(IniConfigPath, nameof(InputRegister), nameof(InputRegister.Length), 8),
                    Interval = IniHelper.GetValue(IniConfigPath, nameof(InputRegister), nameof(InputRegister.Interval), 500)
                }
            };
        }

        /// <summary>
        /// 保存配置文件
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        public ResultHelper<bool> SaveConfig(RootConfig config)
        {
            try
            {
                //SaveSerialPortConfig(config.SerialPortConfig);
                //SaveTHConfig(config.THConfig);
                //SavePollerHostConfig(config.PollerHostConfig);

                IniHelper.Save<SerialPortConfig>(IniConfigPath, nameof(SerialPortConfig), config.SerialPortConfig);
                IniHelper.Save<THConfig>(IniConfigPath, nameof(THConfig), config.THConfig);
                IniHelper.Save<Coil>(IniConfigPath, nameof(Coil), config.PollerHostConfig.Coil);
                IniHelper.Save<Input>(IniConfigPath, nameof(Input), config.PollerHostConfig.Input);
                IniHelper.Save<HoldingRegister>(IniConfigPath, nameof(HoldingRegister), config.PollerHostConfig.HoldingRegister);
                IniHelper.Save<InputRegister>(IniConfigPath, nameof(InputRegister), config.PollerHostConfig.InputRegister);

                Logger.Info(LogType.Control, $"配置文件保存成功！文件路径:[{ConfigFilePath.IniConfigPath}]");
                return ResultHelper<bool>.OK(true, $"配置文件保存成功！文件路径:[{ConfigFilePath.IniConfigPath}]");
            }
            catch (Exception ex)
            {
                Logger.Error(LogType.Control, $"配置文件保存失败！{ex}");
                return ResultHelper<bool>.Fail($"配置文件保存失败！{ex.Message}");
            }
        }

        private void SavePollerHostConfig(PollerHostConfig cfg)
        {
            IniHelper.SetValue(IniConfigPath, nameof(Coil), nameof(cfg.Coil.StartAddress), cfg.Coil.StartAddress.ToString());
            IniHelper.SetValue(IniConfigPath, nameof(Coil), nameof(cfg.Coil.Length), cfg.Coil.Length.ToString());
            IniHelper.SetValue(IniConfigPath, nameof(Coil), nameof(cfg.Coil.Interval), cfg.Input.Interval.ToString());

            IniHelper.SetValue(IniConfigPath, nameof(Input), nameof(cfg.Input.StartAddress), cfg.Input.StartAddress.ToString());
            IniHelper.SetValue(IniConfigPath, nameof(Input), nameof(cfg.Input.Length), cfg.Input.Length.ToString());
            IniHelper.SetValue(IniConfigPath, nameof(Input), nameof(cfg.Input.Interval), cfg.Input.Interval.ToString());

            IniHelper.SetValue(IniConfigPath, nameof(HoldingRegister), nameof(cfg.HoldingRegister.StartAddress), cfg.HoldingRegister.StartAddress.ToString());
            IniHelper.SetValue(IniConfigPath, nameof(HoldingRegister), nameof(cfg.HoldingRegister.Length), cfg.HoldingRegister.Length.ToString());
            IniHelper.SetValue(IniConfigPath, nameof(HoldingRegister), nameof(cfg.HoldingRegister.Interval), cfg.HoldingRegister.Interval.ToString());

            IniHelper.SetValue(IniConfigPath, nameof(InputRegister), nameof(cfg.InputRegister.StartAddress), cfg.InputRegister.StartAddress.ToString());
            IniHelper.SetValue(IniConfigPath, nameof(InputRegister), nameof(cfg.InputRegister.Length), cfg.InputRegister.Length.ToString());
            IniHelper.SetValue(IniConfigPath, nameof(InputRegister), nameof(cfg.InputRegister.Interval), cfg.InputRegister.Interval.ToString());

        }

        private void SaveTHConfig(THConfig cfg)
        {
            IniHelper.SetValue(IniConfigPath, nameof(THConfig), nameof(cfg.TemperatureSet), cfg.TemperatureSet);
            IniHelper.SetValue(IniConfigPath, nameof(THConfig), nameof(cfg.TemperatureHys), cfg.TemperatureHys);
            IniHelper.SetValue(IniConfigPath, nameof(THConfig), nameof(cfg.TemperatureAlarm), cfg.TemperatureAlarm);
            IniHelper.SetValue(IniConfigPath, nameof(THConfig), nameof(cfg.HumiditySet), cfg.HumiditySet);
            IniHelper.SetValue(IniConfigPath, nameof(THConfig), nameof(cfg.HumidityHys), cfg.HumidityHys);
            IniHelper.SetValue(IniConfigPath, nameof(THConfig), nameof(cfg.HumidityAlarm), cfg.HumidityAlarm);

        }

        private void SaveSerialPortConfig(SerialPortConfig cfg)
        {
            IniHelper.SetValue(IniConfigPath, nameof(SerialPortConfig), nameof(cfg.SlaveAddress), cfg.SlaveAddress);
            IniHelper.SetValue(IniConfigPath, nameof(SerialPortConfig), nameof(cfg.PortName), cfg.PortName);
            IniHelper.SetValue(IniConfigPath, nameof(SerialPortConfig), nameof(cfg.BaudRate), cfg.BaudRate);
            IniHelper.SetValue(IniConfigPath, nameof(SerialPortConfig), nameof(cfg.Parity), cfg.Parity.ToString());
            IniHelper.SetValue(IniConfigPath, nameof(SerialPortConfig), nameof(cfg.DataBits), cfg.DataBits);
            IniHelper.SetValue(IniConfigPath, nameof(SerialPortConfig), nameof(cfg.StopBits), cfg.StopBits.ToString());
            IniHelper.SetValue(IniConfigPath, nameof(SerialPortConfig), nameof(cfg.ReadTimeout), cfg.ReadTimeout);
            IniHelper.SetValue(IniConfigPath, nameof(SerialPortConfig), nameof(cfg.WriteTimeout), cfg.WriteTimeout);
            
        }
    }
}
