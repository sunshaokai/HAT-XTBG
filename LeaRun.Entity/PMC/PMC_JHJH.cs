using LeaRun.DataAccess.Attributes;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace LeaRun.Entity.PMC
{
    [Description("PMC_JHJH[交货计划]")]
    [PrimaryKey("id")]
    public class PMC_JHJH : BaseEntity
    {
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// so
        /// </summary>
        /// <returns></returns>
        [DisplayName("so")]
        public string so { get; set; }
        /// <summary>
        /// wo
        /// </summary>
        /// <returns></returns>
        [DisplayName("wo")]
        public string wo { get; set; }
        /// <summary>
        /// pc
        /// </summary>
        /// <returns></returns>
        [DisplayName("pc")]
        public string pc { get; set; }
        /// <summary>
        /// jq
        /// </summary>
        /// <returns></returns>
        [DisplayName("jq")]
        public DateTime? jq { get; set; }
        /// <summary>
        /// sl
        /// </summary>
        /// <returns></returns>
        [DisplayName("sl")]
        public int? sl { get; set; }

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
