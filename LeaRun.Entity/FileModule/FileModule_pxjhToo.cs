using LeaRun.DataAccess.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace LeaRun.Entity.FileModule
{
    [Description("FileModule_pxjhToo[正式文件管理文件表]")]
    [PrimaryKey("id")]
    public  class FileModule_pxjhToo : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("ID")]
        public string id { get; set; }
        /// <summary>
        /// mainid
        /// </summary>
        /// <returns></returns>
        [DisplayName("mainid")]
        public string mainid { get; set; }
        /// <summary>
        /// B_BM
        /// </summary>
        /// <returns></returns>
        [DisplayName("B_BM")]
        public string B_BM { get; set; }
        /// <summary>
        /// B_SXRY
        /// </summary>
        /// <returns></returns>
        [DisplayName("B_SXRY")]
        public string B_SXRY { get; set; }
       
        /// <summary>
        /// B_state
        /// </summary>
        /// <returns></returns>
        [DisplayName("B_state")]
        public string B_state { get; set; }

        #endregion
    }
}
