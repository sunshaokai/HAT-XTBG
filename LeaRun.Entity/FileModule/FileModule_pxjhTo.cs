using LeaRun.DataAccess.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace LeaRun.Entity.FileModule
{
    [Description("FileModule_pxjhTo[正式文件管理文件表]")]
    [PrimaryKey("id")]
    public  class FileModule_pxjhTo : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("ID")]
        public string id { get; set; }
        /// <summary>
        /// bid
        /// </summary>
        /// <returns></returns>
        [DisplayName("bid")]
        public string bid { get; set; }
        /// <summary>
        /// 培训课程ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("培训课程ID")]
        public string p_pskc { get; set; }
        /// <summary>
        /// 培训课程名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("培训课程名称")]
        public string p_pxkcmc { get; set; }
        /// <summary>
        /// 通过分数
        /// </summary>
        /// <returns></returns>
        [DisplayName("通过分数")]
        public string p_tgfs { get; set; }
        /// <summary>
        /// IP等级
        /// </summary>
        /// <returns></returns>
        [DisplayName("IP等级")]
        public string P_ipdj { get; set; }
        /// <summary>
        /// 培训课程描述
        /// </summary>
        /// <returns></returns>
        [DisplayName("培训课程描述")]
        public string P_pxkcms { get; set; }
        /// <summary>
        /// 培训时长
        /// </summary>
        /// <returns></returns>
        [DisplayName("培训时长")]
        public string p_pxsc { get; set; }
      
        #endregion
    }
}
