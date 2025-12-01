using aike.STHProject.Core.Interface;
using aike.STHProject.Core.Mappers;
using aike.STHProject.Core.Models;
using aike.STHProject.Infrastructure.Excel;
using aike.STHProject.Infrastructure.FilePath;
using aike.STHProject.Shared;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Text;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aike.STHProject.Infrastructure.ObjectTree
{
    /// <summary>
    /// 标签管理，获取寄存器映射对象
    /// </summary>
    public class TagManager : ITagManager, IRegisterMap
    {
        public TagManager()
        {
            Maps = EPPlusHelper.LoadRegisterMap(ConfigFilePath.RegisterMapPath);

            Blocks = BuildBlocks(Maps);

            MapByTagName = Maps.ToDictionary(m => m.TagName);

            PreCreateNodes(Maps);


        }
        /// <summary>
        /// 根节点
        /// </summary>
        private TagNode RootNode { get; } = new TagNode("Root", null);//全局唯一的根目录

        /// <summary>
        /// 节点名及节点映射对象
        /// </summary>
        public Dictionary<string, RegisterMap> MapByTagName { get; }// => Maps.ToDictionary(m => m.TagName);
        /// <summary>
        /// 映射区块
        /// </summary>
        public IReadOnlyList<RegisterMapBlock> Blocks { get; }// => BuildBlocks(Maps);

        /// <summary>
        /// 寄存器映射表
        /// </summary>
        public IReadOnlyList<RegisterMap> Maps { get; }

        /// <summary>
        /// 同步锁
        /// </summary>
        private object Lock { get; } = new object();



        /// <summary>
        /// 事件版存档插座（推荐）：防止外部误赋值，只允许多播+=/-=
        /// </summary>
        public event Action<RegisterMap> RegisterMapChanged;//事件


        /// <summary>
        /// 根据“/”分割路径确保节点存在，自动创建缺失的文件夹
        /// </summary>
        /// <param name="nodePath"></param>
        /// <returns></returns>
        public TagNode EnsurePath(string nodePath)
        {
            var nodeNames = nodePath.Split(new[] { '/' }, StringSplitOptions.RemoveEmptyEntries);
            var currentNode = RootNode;
            foreach (var nodeName in nodeNames)
                currentNode = currentNode.EnsureChild(nodeName);

            return currentNode;
        }
        private void PreCreateNodes(IReadOnlyList<RegisterMap> maps)
        {
            foreach (var map in maps)
                EnsurePath(map.NodePath);
        }

        /// <summary>
        /// 获取节点对象
        /// </summary>
        /// <param name="tagName"></param>
        /// <returns></returns>
        public TagNode GetNodePath(string tagName)
        {
            return RootNode.EnsureChild(tagName);
        }

        /// <summary>
        /// 创建寄存器映射对象区块
        /// </summary>
        /// <param name="maps"></param>
        /// <returns></returns>
        private IReadOnlyList<RegisterMapBlock> BuildBlocks(IReadOnlyList<RegisterMap> maps)
        {
            return maps.GroupBy(m => (m.RegisterAddress) / 10000)   // 
                         .Select(g => new RegisterMapBlock
                         {
                             StartAddress = g.Min(m => m.RegisterAddress), // 真正的最小地址
                             Length = (ushort)(g.Max(x => x.RegisterAddress) - g.Min(m => m.RegisterAddress) + 1),
                             Maps = g.ToList()
                         })
                         .OrderBy(b => b.StartAddress)
                         .ToList();
        }

        /// <summary>
        /// 根据标签名获取映射行数据
        /// </summary>
        /// <param name="tagname"></param>
        /// <returns></returns>
        public RegisterMap TryGetMap(string tagname) => MapByTagName.TryGetValue(tagname, out var map) ? map : null;

        /// <summary>
        /// 通过标签名定位节点（先查映射，再EnsurePath）
        /// </summary>
        /// <param name="tagName"></param>
        /// <returns>返回Null表示映射表中不存在该标签</returns>
        public TagNode GetTreeNode(string tagName)
        {
            var map = TryGetMap(tagName);
            //_ = MapByTagName.TryGetValue(tagName, out var map) ? map : null;
            return map == null ? null : EnsurePath(map.NodePath);
        }

        /// <summary>
        /// 设置指定标签的值
        /// 线程安全写 Tag（内部加锁）
        /// 会自动触发节点级 NodeTagChanged 事件与全局 RegisterMapChanged
        /// </summary>
        /// <param name="tagName"></param>
        /// <param name="engineeringValue"></param>
        public void SetTagValue(string tagName, object engineeringValue, object rawValue = null)
        {
            lock (Lock)
            {
                var map = TryGetMap(tagName);
                var node = GetTreeNode(tagName);
                if (node == null) return;

                node.SetTagValue(tagName, engineeringValue, rawValue);

                node.OnNodeTagChanged(tagName, engineeringValue, rawValue);//触发节点事件

                RegisterMapChanged?.Invoke(map);//触发寄存器标签事件

            }
        }



        /// <summary>
        /// 线程安全读 Tag（内部加锁）
        /// 找不到返回 default(T)
        /// </summary>
        public T GetTagValue<T>(string tagName)
        {
            lock (Lock)
            {
                var map = TryGetMap(tagName);
                if (map == null) return default(T);

                var node = GetTreeNode(tagName);
                return node != null && node.GetTagValue(tagName, out object value)
                    ? (T)Convert.ChangeType(value, typeof(T))
                    : default;
            }

        }


        /// <summary>
        /// 带单位格式化读 Tag，找不到返回 "--"
        /// </summary>
        /// <param name="tagName"></param>
        /// <returns></returns>
        public string GetTagValueWithUnit<T>(string tagName)
        {
            var value = GetTagValue<T>(tagName);
            if (value == null) return null;
            var unit = TryGetMap(tagName).Unit;
            return value != null ? $"{value} {unit}" : "--";
        }




    }


}
