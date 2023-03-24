using LeaRun.DataAccess.Attributes;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace LeaRun.Entity
{
    /// <summary>
    ///
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.07.30 09:27</date>
    /// </author>
    /// </summary>
    [Description("HR_QBJL[HR_QBJL]")]
    [PrimaryKey("id")]
    public class HR_QBJL: BaseEntity
    {
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// startDate
        /// </summary>
        /// <returns></returns>
        [DisplayName("startDate")]
        public DateTime? startDate { get; set; }
        /// <summary>
        /// endDate
        /// </summary>
        /// <returns></returns>
        [DisplayName("endDate")]
        public DateTime? endDate { get; set; }
        /// <summary>
        /// 提醒人员
        /// </summary>
        /// <returns></returns>
        [DisplayName("提醒人员")]
        public string MessageUsers { get; set; }
     
        /// <summary>
        /// MessageUsersName
        /// </summary>
        /// <returns></returns>
        [DisplayName("MessageUsersName")]
        public string MessageUsersName { get; set; }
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
