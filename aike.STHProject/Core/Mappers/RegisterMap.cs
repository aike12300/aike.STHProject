using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace aike.STHProject.Core.Mappers
{
    /// <summary>
    /// 寄存器映射
    /// </summary>
    public class RegisterMap : INotifyPropertyChanged
    {

        private object _rawValue;
        private object _engineeringValue;

        public DateTime RecordTime { get; set; }
        /// <summary>
        /// 序号
        /// </summary>
        public int SerialNumber { get; set; }
        /// <summary>
        /// 节点路径
        /// </summary>
        public string NodePath { get; set; }
        /// <summary>
        /// 标签名称
        /// </summary>
        public string TagName { get; set; }
        /// <summary>
        /// 寄存器地址
        /// </summary>
        public ushort RegisterAddress { get; set; }
        /// <summary>
        /// 数据类型
        /// </summary>
        public string DataType { get; set; }
        /// <summary>
        /// 原始值
        /// </summary>
        public object RawValue
        {
            get => _rawValue;
            set
            {
                if (Equals(_rawValue, value)) return;
                _rawValue = value;
                OnPropertyChanged();
            }
        }
        /// <summary>
        /// 工程值
        /// </summary>
        public object EngineeringValue
        {
            get => _engineeringValue;
            set
            {
                if (Equals(_engineeringValue, value)) return;
                _engineeringValue = value;
                OnPropertyChanged();
            }
        }
        /// <summary>
        /// 单位
        /// </summary>
        public string Unit { get; set; }
        /// <summary>
        /// 系数
        /// </summary>
        public double Coefficient { get; set; }
        /// <summary>
        /// 是否只读
        /// </summary>
        public bool ReadOnly { get; set; }

        /// <summary>
        /// 属性更改事件
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// 属性更改通知
        /// </summary>
        /// <param name="propertyName"></param>
        private void OnPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
