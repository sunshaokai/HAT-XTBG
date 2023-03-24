using LeaRun.DataAccess.Attributes;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace LeaRun.Entity
{
    [Description("PR_Comments[PR_Comments]")]
    [PrimaryKey("id")]
    public class PR_Comments: BaseEntity
    {

        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// parentid
        /// </summary>
        /// <returns></returns>
        [DisplayName("parentid")]
        public string parentid { get; set; }
        /// <summary>
        /// node
        /// </summary>
        /// <returns></returns>
        [DisplayName("node")]
        public int? node { get; set; }
        /// <summary>
        /// comment
        /// </summary>
        /// <returns></returns>
        [DisplayName("comment")]
        public string comment { get; set; }
        /// <summary>
        /// datetime
        /// </summary>
        /// <returns></returns>
        [DisplayName("datetime")]
        public DateTime? datetime { get; set; }
        /// <summary>
        /// type
        /// </summary>
        /// <returns></returns>
        [DisplayName("type")]
        public int? type { get; set; }
        #endregion

        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            this.id = CommonHelper.GetGuid;
        }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {
            this.id = KeyValue;
        }
        #endregion
    }
}
