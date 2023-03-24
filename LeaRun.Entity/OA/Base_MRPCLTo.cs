using LeaRun.DataAccess.Attributes;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace LeaRun.Entity.OA
{
    [Description("Base_MRPCLTo[Base_MRPCLTo]")]
    [PrimaryKey("id")]
    public  class Base_MRPCLTo : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }

        /// <summary>
        /// X_id
        /// </summary>
        /// <returns></returns>
        [DisplayName("X_id")]
        public string X_id { get; set; }
        /// <summary>
        /// 每日班次
        /// </summary>
        /// <returns></returns>
        [DisplayName("X_MRBC")]
        public string X_MRBC { get; set; }
        /// <summary>
        /// 产量
        /// </summary>
        /// <returns></returns>
        [DisplayName("X_PCL")]
        public string X_PCL { get; set; }
        /// <summary>
        /// 日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("X_RQ")]
        public string X_RQ { get; set; }

        #endregion

    }
}
