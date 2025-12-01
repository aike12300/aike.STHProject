using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aike.STHProject.Shared
{
    /// <summary>
    /// 统一操作结果
    /// </summary>
    /// <typeparam name="T">具体数据类型</typeparam>
    public struct ResultHelper<T>
    {
        /// <summary>
        /// 是否成功
        /// </summary>
        public bool IsSuccess { get; set; }
        /// <summary>
        /// 附加消息
        /// </summary>
        public string Message { get; set; }
        /// <summary>
        /// 携带数据
        /// </summary>
        public T Data { get; set; }

        public Exception Except { get; private set; }

        /// <summary>
        /// 私有构造：统一入口
        /// </summary>
        /// <param name="success"></param>
        /// <param name="message"></param>
        /// <param name="data"></param>
        private ResultHelper(bool success, string message, T data, Exception ex = null)
        {
            IsSuccess = success;
            Message = message;
            Data = data;
            Except = ex;
        }
        /// <summary>
        /// 操作成功
        /// </summary>
        /// <param name="data"></param>
        /// <returns>返回True和具体数据对象</returns>
        public static ResultHelper<T> OK(T data, string message = null)
        {
            return new ResultHelper<T>(true, message ?? string.Empty, data);
        }
        /// <summary>
        /// 操作失败
        /// </summary>
        /// <param name="message"></param>
        /// <returns>返回False和错误信息</returns>
        public static ResultHelper<T> Fail(string message)
        {
            return new ResultHelper<T>(false, message, default(T));
        }
        /// <summary>
        /// 操作错误
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        public static ResultHelper<T> Error(string message)
        {
            return new ResultHelper<T>(false, message, default(T));
        }
        /// <summary>
        /// 取消操作
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        public static ResultHelper<T> Canceled(string message = "任务被取消")
        {
            return new ResultHelper<T>(false, message, default(T));
        }
        /// <summary>
        /// 操作异常
        /// </summary>
        /// <param name="exceptionMassage"></param>
        /// <returns>返回false和异常信息</returns>
        public static ResultHelper<T> Exception(Exception ex)
        {
            return new ResultHelper<T>(false, ex.ToString(), default(T),ex);
        }
        public override string ToString()
        {
            return IsSuccess ? $"success:{Data}" : $"error:{Message}";
        }
    }
}
