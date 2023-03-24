using LeaRun.DataAccess.Attributes;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace LeaRun.Entity.OA
{
    [Description("问卷_答卷")]
    [PrimaryKey("答卷ID")]
    public class 问卷_答卷 : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 答卷ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("答卷ID")]
        public string 答卷ID { get; set; }

        /// <summary>
        /// 问卷ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("问卷ID")]
        public string 问卷ID { get; set; }

        /// <summary>
        /// 答卷者
        /// </summary>
        /// <returns></returns>
        [DisplayName("答卷者")]
        public string 答卷者 { get; set; }

        /// <summary>
        /// 答卷时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("答卷时间")]
        public DateTime? 答卷时间 { get; set; }


        [DisplayName("巡检时间点")]
        public string 巡检时间点 { get; set; }
        #endregion

        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            this.答卷ID = CommonHelper.GetGuid;
            this.答卷时间 = DateTime.Now;

        }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {
            this.答卷ID = KeyValue;
        }
        #endregion
    }
}
