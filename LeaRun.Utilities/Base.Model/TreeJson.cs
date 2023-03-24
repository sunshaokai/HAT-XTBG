using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LeaRun.Utilities
{
    /// <summary>
    /// 构造树形Json
    /// </summary>
    public static class TreeJson
    {
        /// <summary>
        /// 转换树形Json
        /// </summary>
        /// <returns></returns>
        public static string TreeToJson(this IList list, string ParentId = "0")
        {
            StringBuilder strJson = new StringBuilder();
            List<TreeJsonEntity> item = DataHelper.IListToList<TreeJsonEntity>(list).FindAll(t => t.parentId == ParentId);
            strJson.Append("[");
            if (item.Count > 0)
            {
                foreach (TreeJsonEntity entity in item)
                {
                    strJson.Append("{");
                    strJson.Append("\"id\":\"" + entity.id + "\",");
                    strJson.Append("\"text\":\"" + entity.text.Replace("&nbsp;", "") + "\",");
                    strJson.Append("\"value\":\"" + entity.value + "\",");
                    if (entity.Attribute != null && !string.IsNullOrEmpty(entity.Attribute))
                    {
                        strJson.Append("\"" + entity.Attribute + "\":\"" + entity.AttributeValue + "\",");
                    }
                    if (entity.AttributeA != null && !string.IsNullOrEmpty(entity.AttributeA))
                    {
                        strJson.Append("\"" + entity.AttributeA + "\":\"" + entity.AttributeValueA + "\",");
                    }
                    if (entity.AttributeB != null && !string.IsNullOrEmpty(entity.AttributeB))
                    {
                        strJson.Append("\"" + entity.AttributeB + "\":\"" + entity.AttributeValueB + "\",");
                    }
                    if (entity.AttributeC != null && !string.IsNullOrEmpty(entity.AttributeC))
                    {
                        strJson.Append("\"" + entity.AttributeC + "\":\"" + entity.AttributeValueC + "\",");
                    }
                    if (entity.AttributeD != null && !string.IsNullOrEmpty(entity.AttributeD))
                    {
                        strJson.Append("\"" + entity.AttributeD + "\":\"" + entity.AttributeValueD + "\",");
                    }
                    if (entity.title != null && !string.IsNullOrEmpty(entity.title.Replace("&nbsp;", "")))
                    {
                        strJson.Append("\"title\":\"" + entity.title.Replace("&nbsp;", "") + "\",");
                    }
                    if (entity.img != null && !string.IsNullOrEmpty(entity.img.Replace("&nbsp;", "")))
                    {
                        strJson.Append("\"img\":\"" + entity.img.Replace("&nbsp;", "") + "\",");
                    }
                    if (entity.checkstate != null)
                    {
                        strJson.Append("\"checkstate\":" + entity.checkstate + ",");
                    }
                    if (entity.parentId != null)
                    {
                        strJson.Append("\"parentnodes\":\"" + entity.parentId + "\",");
                    }
                    strJson.Append("\"showcheck\":" + entity.showcheck.ToString().ToLower() + ",");
                    strJson.Append("\"isexpand\":" + entity.isexpand.ToString().ToLower() + ",");
                    if (entity.complete == true)
                    {
                        strJson.Append("\"complete\":" + entity.complete.ToString().ToLower() + ",");
                    }
                    strJson.Append("\"hasChildren\":" + entity.hasChildren.ToString().ToLower() + ",");
                    if (!string.IsNullOrEmpty(entity.OrganizationalType))
                    {
                        strJson.Append("\"OrganizationalType\":" + entity.OrganizationalType + ",");
                    }
                  
                    strJson.Append("\"ChildNodes\":" + TreeToJson(list, entity.id) + "");
                 
                    strJson.Append("},");
                }
                strJson = strJson.Remove(strJson.Length - 1, 1);
            }
            strJson.Append("]");
            return strJson.ToString();
        }


    }
    public class TreeJsonEntity
    {
        public string parentId { get; set; }
        public string id { get; set; }
        public string text { get; set; }
        public string value { get; set; }
        public int? checkstate { get; set; }
        public bool showcheck { get; set; }
        /// <summary>
        /// 是否展开
        /// </summary>
        public bool isexpand { get; set; }
        public bool complete { get; set; }
        /// <summary>
        /// 是否有子节点
        /// </summary>
        public bool hasChildren { get; set; }
        public string img { get; set; }
        public string title { get; set; }
        /// <summary>
        /// 自定义属性
        /// </summary>
        public string Attribute { get; set; }
        /// <summary>
        /// 自定义属性值
        /// </summary>
        public string AttributeValue { get; set; }
        /// <summary>
        /// 自定义属性A
        /// </summary>
        public string AttributeA { get; set; }
        /// <summary>
        /// 自定义属性值A
        /// </summary>
        public string AttributeValueA { get; set; }
        /// <summary>
        /// 自定义属性B
        /// </summary>
        public string AttributeB { get; set; }
        /// <summary>
        /// 自定义属性值B
        /// </summary>
        public string AttributeValueB { get; set; }
        /// <summary>
        /// 自定义属性C
        /// </summary>
        public string AttributeC { get; set; }
        /// <summary>
        /// 自定义属性值B
        /// </summary>
        public string AttributeValueC { get; set; }
        /// <summary>
        /// 自定义属性D
        /// </summary>
        public string AttributeD { get; set; }
        /// <summary>
        /// 自定义属性值D
        /// </summary>
        public string AttributeValueD { get; set; }
        

        /// <summary>
        /// 组织类别 1公司 2部门
        /// </summary>
        public string OrganizationalType { get; set; }
    }
}
