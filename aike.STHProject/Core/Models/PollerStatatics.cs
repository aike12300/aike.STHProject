using aike.STHProject.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aike.STHProject.Core.Models
{
    public class PollerStatatics
    {
        //基础统计
        public long CoilReadCount { get; set; }//线圈读取总次数
        public long InputReadCount { get; set; }//输入读取总次数
        public long HoldingRegisterReadCount { get; set; }//保持寄存器读取总次数
        public long InputRegisterReadCount { get; set; }//输入寄存器读取总次数

        //错误统计
        public long CoilErrorCount { get; set; }//线圈读取错误次数
        public long InputErrorCount { get; set; }//输入读取错误次数
        public long HoldingRegisterErrorCount { get; set; }//保持寄存器读取错误次数
        public long InputRegisterErrorCount { get; set; }//输入寄存器读取错误次数

        public long CoilReadSlowCount { get; set; }
        public long InputReadSlowCount { get; set; }
        public long HoldingRegisterReadSlowCount { get; set; }
        public long InputRegisterReadSlowCount { get;set; }

        //性能指标
        public double CoilReadTimeMS { get; set; }//线圈读取时长
        public double InputReadTimeMS { get; set; }//输入读取时长
        public double HoildingRegisterReadTimeMS { get; set; }//保持寄存器读取时长
        public double InputRegisterReadTimeMS { get; set; }//输入寄存器读取时长

        public double CoilReadTimeAvarageMS { get; set; }
        public double InputReadTimeAvarageMS { get;set; }
        public double HoldingRegisterReadTimeAvarageMS { get;set; }
        public double InputRegsterReadTimeAvarageMS { get; set; }

        public double CoilSetReadTimeMS { get; set; }
        public double InputSetReadTimeMS { get;set; }
        public double HoldingRegisterSetReadTimeMS { get;set; }
        public double InputRegisterSetReadTimeMS { get; set; }

        //系统信息
        public PollerLifePhase CuurentPhase { get; set; }//当前状态

    }
}
