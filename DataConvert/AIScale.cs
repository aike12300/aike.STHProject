using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataConverter
{
    /// <summary>
    /// 模拟量程转换类
    /// </summary>
    public class AIScale
    {
        private readonly double _codeMin;
        private readonly double _codeMax;
        private readonly double _valueMin;
        private readonly double _valueMax;

        /// <summary>
        /// 量程转换构造函数，参数化构造函数。
        /// 
        /// 10位量程0~1023，11位量程2047，12位量程0~4095，13位量程0~8191，14位量程0~16383，
        /// 15位量程0~32767，16位量程0~65535，
        /// </summary>
        /// <param name="codeMin"></param>
        /// <param name="codeMax"></param>
        /// <param name="valueMin"></param>
        /// <param name="valueMax"></param>
        /// <exception cref="ArgumentException"></exception>
        public AIScale(double codeMin, double codeMax, double valueMin, double valueMax)
        {
            if (codeMax <= codeMin)
                throw new ArgumentException("codeMax must be greater than codeMin");
            if (valueMax <= valueMin)
                throw new ArgumentException("valueMax must be greater than valueMin");
            _codeMin = codeMin;
            _codeMax = codeMax;
            _valueMin = valueMin;
            _valueMax = valueMax;
        }
        /// <summary>
        /// 参数换算
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public double ScaleValue(int code)
        {
            if (code < _codeMin || code > _codeMax)
                throw new ArgumentOutOfRangeException(nameof(code), $"code must be between {_codeMin} and {_codeMax}");
            return _valueMin + (code - _codeMin) * (_valueMax - _valueMin) / (_codeMax - _codeMin);
        }
        /// <summary>
        /// 反向换算
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public int InverseScale(double value)
        {
            if (value < _valueMin || value > _valueMax)
                throw new ArgumentOutOfRangeException(nameof(value), $"value must be between {_valueMin} and {_valueMax}");
            return (int)Math.Round(_codeMin + (value - _valueMin) * (_codeMax - _codeMin) / (_valueMax - _valueMin));
        }
    }
}
