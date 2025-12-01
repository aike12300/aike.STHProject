using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aike.STHProject.Models
{
    /// <summary>
    /// 历史数据模型
    /// </summary>
    public class HistoryData
    {
        /// <summary>
        /// 序号
        /// </summary>
        public int SerialNumber { get; set; }
        /// <summary>
        /// 采集时间
        /// </summary>
        public DateTime RecordTime { get; set; }
        /// <summary>
        /// 节点路径
        /// </summary>
        public string NodePath { get; set; }
        /// <summary>
        /// 标签名称
        /// </summary>
        public string TagName {  get; set; }
        /// <summary>
        /// 寄存器地址
        /// </summary>
        public int RegisterAddress { get; set; }
        /// <summary>
        /// 数据类型
        /// </summary>
        public string DataType { get; set; }
        /// <summary>
        /// 原始值
        /// </summary>
        public object RawValue { get; set; }
        /// <summary>
        /// 工程值
        /// </summary>
        public object EngineeringValue {  get; set; }
        /// <summary>
        /// 单位
        /// </summary>
        public string Unit { get; set; }
        /// <summary>
        /// 系数
        /// </summary>
        public double Coefficient { get; set; }
    }
}
