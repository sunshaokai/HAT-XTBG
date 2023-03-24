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
    [Description("MFG[上下岗数据]")]
    [PrimaryKey("id")]
    public class OA_DeviceUserInfo : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }

        /// <summary>
        /// 机台
        /// </summary>
        /// <returns></returns>
        [DisplayName("device")]
        public string device { get; set; }

        
        /// <summary>
        /// 工单号
        /// </summary>
        /// <returns></returns>
        [DisplayName("工单号")]
        public string gdh { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("lasttime")]
        public string lasttime { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("stoptime")]
        public string stoptime { get; set; }


        /// <summary>
        /// 机台
        /// </summary>
        /// <returns></returns>
        [DisplayName("controlcode")]
        public string controlcode { get; set; }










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












    #endregion






}
