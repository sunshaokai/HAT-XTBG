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
    /// OA_SWJB[事务交办]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.10.27 10:28</date>
    /// </author>
    /// </summary>
    [Description("OA_SWJB[事务交办]")]
    [PrimaryKey("id")]
    public class OA_SWJB : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// 事务标题
        /// </summary>
        /// <returns></returns>
        [DisplayName("事务标题")]
        public string title { get; set; }
         /// <summary>
        /// mainid
        /// </summary>
        /// <returns></returns>
        [DisplayName("mainid")]
        public string mainid { get; set; }
        /// <summary>
        /// 交办内容
        /// </summary>
        /// <returns></returns>
        [DisplayName("交办内容")]
        public string jbnr { get; set; }
        /// <summary>
        /// 交办人id
        /// </summary>
        /// <returns></returns>
        [DisplayName("交办人id")]
        public string userid { get; set; }
        /// <summary>
        /// 交办人姓名
        /// </summary>
        /// <returns></returns>
        [DisplayName("交办人姓名")]
        public string username { get; set; }
       
        /// <summary>
        /// 紧急程度
        /// </summary>
        /// <returns></returns>
        [DisplayName("紧急程度")]
        public string jjcd { get; set; }
        /// <summary>
        /// 任务进度
        /// </summary>
        /// <returns></returns>
        [DisplayName("任务进度")]
        public string RWJD { get; set; }
        /// <summary>
        /// 任务进度
        /// </summary>
        /// <returns></returns>
        [DisplayName("任务进度")]
        public string RWJDX { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        /// <returns></returns>
        [DisplayName("状态")]
        public string state { get; set; }
        /// <summary>
        /// 开发单号
        /// </summary>
        /// <returns></returns>
        [DisplayName("开发单号")]
        public string Apn { get; set; }
        /// <summary>
        /// 事务发起人id
        /// </summary>
        /// <returns></returns>
        [DisplayName("事务发起人id")]
        public string jbrid { get; set; }
        /// <summary>
        /// 事务发起人
        /// </summary>
        /// <returns></returns>
        [DisplayName("事务发起人")]
        public string jbrname { get; set; }
        /// <summary>
        /// 需求人id
        /// </summary>
        /// <returns></returns>
        [DisplayName("需求人id")]
        public string xqruserid { get; set; }
        /// <summary>
        /// 需求人姓名
        /// </summary>
        /// <returns></returns>
        [DisplayName("需求人姓名")]
        public string xqrname { get; set; }
        /// <summary>
        /// 预期时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("预期时间")]
        public decimal? yqsj { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("结束时间")]
        public DateTime? jssj { get; set; }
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
        /// <summary>
        /// 完成质量
        /// </summary>
        /// <returns></returns>
        [DisplayName("完成质量")]
        public string wczl { get; set; }
        /// <summary>
        /// 是否发送邮件
        /// </summary>
        /// <returns></returns>
        [DisplayName("是否发送邮件")]
        public int isemail { get; set; }
        /// <summary>
        /// 结案原因
        /// </summary>
        /// <returns></returns>
        [DisplayName("结案原因")]
        public string JaReason { get; set; }
        /// <summary>
        /// 结案详细原因
        /// </summary>
        /// <returns></returns>
        [DisplayName("结案详细原因")]
        public string XiYan { get; set; }
        #endregion

        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            this.id = CommonHelper.GetGuid;
            this.CreateDate = DateTime.Now;
            this.CreateUserId = ManageProvider.Provider.Current().UserId;
            this.CreateUserName = ManageProvider.Provider.Current().UserName;
            //this.xqrid=ManageProvider.Provider.Current().
        }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {
            this.id = KeyValue;
            this.ModifyDate = DateTime.Now;
            this.ModifyUserId = ManageProvider.Provider.Current().UserId;
            this.ModifyUserName = ManageProvider.Provider.Current().UserName;
        }
        #endregion
    }
}