//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2015
// Software Developers @ kyle.sun 2015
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
    /// 项目参建方
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2015.10.12 15:48</date>
    /// </author>
    /// </summary>
    [Description("项目参建方")]
    [PrimaryKey("pcid")]
    public class PM_ProjectCustomer : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 主键
        /// </summary>
        /// <returns></returns>
        [DisplayName("主键")]
        public string pcid { get; set; }
        /// <summary>
        /// 项目id
        /// </summary>
        /// <returns></returns>
        [DisplayName("项目id")]
        public string ptid { get; set; }
        /// <summary>
        /// 参建方id
        /// </summary>
        /// <returns></returns>
        [DisplayName("参建方id")]
        public string cid { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        /// <returns></returns>
        [DisplayName("备注")]
        public string remark { get; set; }
        #endregion

        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            this.pcid = CommonHelper.GetGuid;
                                            }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {
            this.pcid = KeyValue;
                                            }
        #endregion
    }
}