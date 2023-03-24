//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2016
// Software Developers @ kyle.sun 2016
//=====================================================================================

using LeaRun.DataAccess.Attributes;
using LeaRun.Utilities;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace LeaRun.Entity
{
    /// <summary>
    /// OA_Driver[OA_Driver]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.04.05 11:12</date>
    /// </author>
    /// </summary>
    [Description("OA_Driver[OA_Driver]")]
    [PrimaryKey("DriverId")]
    public class OA_Driver : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 驾驶员编号
        /// </summary>
        /// <returns></returns>
        [DisplayName("驾驶员编号")]
        public string DriverId { get; set; }
        /// <summary>
        /// 人员表编号
        /// </summary>
        /// <returns></returns>
        [DisplayName("人员表编号")]
        public string Base_UserId { get; set; }
        /// <summary>
        /// 驾驶员姓名
        /// </summary>
        /// <returns></returns>
        [DisplayName("驾驶员姓名")]
        public string DriverName { get; set; }

        /// <summary>
        /// 证号
        /// </summary>
        /// <returns></returns>
        [DisplayName("证号")]
        public string DriverZH { get; set; }

        /// <summary>
        /// 领证日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("领证日期")]
        public DateTime? LZRQ { get; set; }

        /// <summary>
        /// 准驾车型
        /// </summary>
        /// <returns></returns>
        [DisplayName("准驾车型")]
        public string ZJCX { get; set; }
        #endregion

        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            this.DriverId = CommonHelper.GetGuid;
                                            }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {
            this.DriverId = KeyValue;
                                            }
        #endregion
    }
}