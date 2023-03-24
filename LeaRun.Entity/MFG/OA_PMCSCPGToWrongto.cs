using LeaRun.DataAccess.Attributes;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace LeaRun.Entity.MFG
{


    /// <summary>
    /// "QA[设备状态 ]"
    /// <author>
    ///		<name>Jason Wei</name>
    ///		<date>2020.05.29</date>
    /// </author>
    /// </summary>
    [Description("MFG[设备状态 ]")]
    [PrimaryKey("id")]
    public class OA_PMCSCPGToWrongto : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// 备注保存时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("savetime")]
        public DateTime savetime { get; set; }
        /// <summary>
        /// 错误
        /// </summary>
        /// <returns></returns>
        [DisplayName("wrong")]
        public string wrong { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("starttime")]
        public string starttime { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("stoptime")]
        public string stoptime { get; set; }
        /// <summary>
        /// 零件名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("state")]
        public string state { get; set; }
        /// <summary>
        /// 批次号
        /// </summary>
        /// <returns></returns>
        [DisplayName("clbz")]
        public string clbz { get; set; }

  

        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            this.id = CommonHelper.GetGuid;
            this.savetime = DateTime.Now;
        }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {
            this.id = KeyValue;
           this.savetime = DateTime.Now;
            if (this.state=="否")
            {

            }

        }
        #endregion
    }

    #endregion

}
