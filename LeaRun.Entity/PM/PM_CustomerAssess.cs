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
    /// 参建方考评
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2015.04.09 14:25</date>
    /// </author>
    /// </summary>
    [Description("参建方考评")]
    [PrimaryKey("kpid")]
    public class PM_CustomerAssess : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 考评ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("考评ID")]
        public string kpid { get; set; }
        /// <summary>
        /// 参建方ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("参建方ID")]
        public string cid { get; set; }
        /// <summary>
        /// 年度
        /// </summary>
        /// <returns></returns>
        [DisplayName("年度")]
        public int? cayear { get; set; }
        /// <summary>
        /// 考评模板ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("考评模板ID")]
        public string atid { get; set; }
        /// <summary>
        /// 评价和意见
        /// </summary>
        /// <returns></returns>
        [DisplayName("评价和意见")]
        public string casuggestion { get; set; }
        /// <summary>
        /// 合计得分
        /// </summary>
        /// <returns></returns>
        [DisplayName("合计得分")]
        public int? cascore { get; set; }
        /// <summary>
        /// 评价结论
        /// </summary>
        /// <returns></returns>
        [DisplayName("评价结论")]
        public string caconclusion { get; set; }
        /// <summary>
        /// 评价人ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("评价人ID")]
        public string userid { get; set; }
        /// <summary>
        /// 评价日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("评价日期")]
        public DateTime? catime { get; set; }
        /// <summary>
        /// 删除标志
        /// </summary>
        /// <returns></returns>
        [DisplayName("删除标志")]
        public int? DeleteMark { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("创建时间")]
        public DateTime? CreateDate { get; set; }
        /// <summary>
        /// 创建用户主键
        /// </summary>
        /// <returns></returns>
        [DisplayName("创建用户主键")]
        public string CreateUserId { get; set; }
        /// <summary>
        /// 创建用户
        /// </summary>
        /// <returns></returns>
        [DisplayName("创建用户")]
        public string CreateUserName { get; set; }
        /// <summary>
        /// 修改时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("修改时间")]
        public DateTime? ModifyDate { get; set; }
        /// <summary>
        /// 修改用户主键
        /// </summary>
        /// <returns></returns>
        [DisplayName("修改用户主键")]
        public string ModifyUserId { get; set; }
        /// <summary>
        /// 修改用户
        /// </summary>
        /// <returns></returns>
        [DisplayName("修改用户")]
        public string ModifyUserName { get; set; }
        #endregion

        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            this.kpid = CommonHelper.GetGuid;
            this.CreateDate = DateTime.Now;
            this.CreateUserId = ManageProvider.Provider.Current().UserId;
            this.CreateUserName = ManageProvider.Provider.Current().UserName;
        }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {
            this.kpid = KeyValue;
            this.ModifyDate = DateTime.Now;
            this.ModifyUserId = ManageProvider.Provider.Current().UserId;
            this.ModifyUserName = ManageProvider.Provider.Current().UserName;
        }
        #endregion
    }
}