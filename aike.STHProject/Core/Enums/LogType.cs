using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aike.STHProject.Core.Enums
{
    /// <summary>
    /// 日志类型枚举，用于区分不同的日志类别。
    /// </summary>
    public enum LogType
    {
        

        Add,
        Delete,
        Modify,
        Query,


        User,
        Role,
        Permisson,
        RolePerssion,
        Login,

        

        THData,

        SerialPort,
        THConfig,
        Control,
        Frame,
        Register,
        Coil,
        Config,
        Pressure,
        Input,
        HoldingRegister,
        InputRegister,
        HistoryData,
        Poller,
        RegisterMap,
    }
}
