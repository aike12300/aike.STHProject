using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace aike.STHProject.Infrastructure.FileSystem
{
    /// <summary>
    /// Xml文件读写，分别用FileStream 和 File 两个版本实现
    /// </summary>
    public static class XmlHelper
    {
        /// <summary>
        /// 保存配置文件
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="filePath"></param>
        /// <param name="obj"></param>
        public static void Save<T>(string filePath, T obj)
        {

            //using (var fileStream = new FileStream(filePath, FileMode.Create,FileAccess.Write,FileShare.Read))
            //    new XmlSerializer(typeof(T)).Serialize(fileStream, obj);


            using (var stringWriter = new StringWriter())// 内存里的字符缓冲区
            {
                new XmlSerializer(typeof(T)).Serialize(stringWriter, obj);// 把对象 → 字符
                File.WriteAllText(filePath, stringWriter.ToString());// 字符 → 文件
            }

        }
        /// <summary>
        /// 按对象读取配置文件
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public static T Load<T>(string filePath)
        {

            //using (var fileStream = new FileStream(filePath, FileMode.Open,FileAccess.Read,FileShare.Read))
            //    return (T)new XmlSerializer(typeof(T)).Deserialize(fileStream);


            var xml = File.ReadAllText(filePath, Encoding.UTF8);
            return (T)new XmlSerializer(typeof(T)).Deserialize(new StringReader(xml));
        }

    }
}
