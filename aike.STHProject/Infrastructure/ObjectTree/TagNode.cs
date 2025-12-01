using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aike.STHProject.Infrastructure.ObjectTree
{
    /// <summary>
    /// 对象树**非静态**数据节点 = 文件夹（可嵌套） + 键值对文件 + 变更事件
    /// </summary>
    public class TagNode
    {

        
        /// <summary>
        /// 初始化子节点
        /// </summary>
        /// <param name="nodeName"></param>
        /// <param name="parentNode"></param>
        public TagNode(string nodeName, TagNode parentNode)
        {
            NodeName = nodeName;
            ParentNode = parentNode;


        }
        /// <summary>
        /// 节点名称
        /// </summary>
        public string NodeName { get; set; }// 文件夹名字，例如“电机3”
        /// <summary>
        /// 父节点引用（反向导航用）
        /// </summary>
        public TagNode ParentNode { get; set; }// 上一级文件夹，用来反向导航
        /// <summary>
        /// 子节点池：名称→节点
        /// </summary>
        private Dictionary<string, TagNode> Children { get; set; } = new Dictionary<string, TagNode>();//文件夹里再放文件夹
        /// <summary>
        /// 标签池：key=TagName,value=实时值（键值对数据）
        /// </summary>
        private Dictionary<string, object> Tags { get; set; } = new Dictionary<string, object>();//文件夹里放文件
        /// <summary>
        /// 标签到原始值池：key=TagName,value=原始值（用于历史存档）
        /// </summary>
        private Dictionary<string, object> RawTags { get; set; } = new Dictionary<string, object>();

        

        /// <summary>
        /// 获取或创建子节点（线程安全）
        /// 延迟创建：用到才 new，避免启动时整棵树膨胀。
        /// </summary>
        /// <param name="nodeName"></param>
        public TagNode EnsureChild(string nodeName)//自动创建缺失的文件夹
        {
            if (!Children.TryGetValue(nodeName, out var node))
                Children[nodeName] = node = new TagNode(nodeName, this);
            return node;
        }
        /// <summary>
        /// 写标签，设置键值对数据。若提供 rawValue，则同时写入原始值池供存档。
        /// </summary>
        /// <param name="tagName"></param>
        /// <param name="engineeringValue"></param>
        /// <param name="rawValue"></param>
        public void SetTagValue(string tagName, object engineeringValue, object rawValue = null)//把值放进文件
        {
            lock (Tags) Tags[tagName] = engineeringValue;

            if (rawValue != null)
                lock (RawTags) RawTags[tagName] = rawValue;

        }
        /// <summary>
        /// 读标签，读工程值（线程安全）
        /// </summary>
        /// <param name="tagName"></param>
        /// <param name="engineeringValue"></param>
        /// <returns>返回是否找到；out 参数未找到时为 null。</returns>
        public bool GetTagValue(string tagName, out object engineeringValue)//从文件拿工程值
        {
            lock (Tags) return Tags.TryGetValue(tagName, out engineeringValue);
        }
        /// <summary>
        /// 读原始值（线程安全）
        /// </summary>
        /// <param name="tagName"></param>
        /// <param name="rawValue"></param>
        /// <returns>返回是否找到；out 参数未找到时为 null。</returns>
        public bool GetRawTagValue(string tagName, out object rawValue)//从文件拿原始值
        {
            lock (RawTags) return RawTags.TryGetValue(tagName, out rawValue);
        }
        /// <summary>
        /// 标签变更事件：文件内容变化时触发
        /// 外部订阅者通过 TreeNode.TagChanged 监听
        /// </summary>
        public event Action<string, object, object> NodeTagChanged;

        /// <summary>
        /// 节点标签更新事件
        /// </summary>
        /// <param name="tagName"></param>
        /// <param name="engineeringValue"></param>
        /// <param name="rawValue"></param>
        public void OnNodeTagChanged(string tagName, object engineeringValue, object rawValue = null)//文件一变化，立刻通知外界
        {
            NodeTagChanged?.Invoke(tagName, engineeringValue, rawValue);

        }


    }
}
