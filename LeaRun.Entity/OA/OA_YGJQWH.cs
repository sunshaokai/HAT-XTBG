//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2017
// Software Developers @ kyle.sun 2017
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
    /// OA_YGJQWH[员工假期维护]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2017.08.18 10:32</date>
    /// </author>
    /// </summary>
    [Description("OA_YGJQWH[员工假期维护]")]
    [PrimaryKey("id")]
    public class OA_YGJQWH : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [DisplayName("")]
        public string id { get; set; }
        /// <summary>
        /// 年度
        /// </summary>
        /// <returns></returns>
        [DisplayName("年度")]
        public string year { get; set; }
        /// <summary>
        /// 员工id
        /// </summary>
        /// <returns></returns>
        [DisplayName("员工id")]
        public string userid { get; set; }
        /// <summary>
        /// 员工姓名
        /// </summary>
        /// <returns></returns>
        [DisplayName("员工姓名")]
        public string username { get; set; }
        /// <summary>
        /// 年休假
        /// </summary>
        /// <returns></returns>
        [DisplayName("年休假")]
        public string nxj { get; set; }
        /// <summary>
        /// 调休
        /// </summary>
        /// <returns></returns>
        [DisplayName("调休")]
        public string tx { get; set; }
        /// <summary>
        /// 事假
        /// </summary>
        /// <returns></returns>
        [DisplayName("事假")]
        public string sj { get; set; }
        /// <summary>
        /// 婚假
        /// </summary>
        /// <returns></returns>
        [DisplayName("婚假")]
        public string hj { get; set; }
        /// <summary>
        /// 丧假
        /// </summary>
        /// <returns></returns>
        [DisplayName("丧假")]
        public string sjq { get; set; }
        /// <summary>
        /// 病假
        /// </summary>
        /// <returns></returns>
        [DisplayName("病假")]
        public string bj { get; set; }
        /// <summary>
        /// 公休
        /// </summary>
        /// <returns></returns>
        [DisplayName("公休")]
        public string gx { get; set; }
        /// <summary>
        /// 工伤假
        /// </summary>
        /// <returns></returns>
        [DisplayName("工伤假")]
        public string gs { get; set; }
        /// <summary>
        /// 孕产假
        /// </summary>
        /// <returns></returns>
        [DisplayName("孕产假")]
        public string ycj { get; set; }
        /// <summary>
        /// 其他
        /// </summary>
        /// <returns></returns>
        [DisplayName("其他")]
        public string qt { get; set; }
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
            this.id = CommonHelper.GetGuid;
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
            this.id = KeyValue;
            this.ModifyDate = DateTime.Now;
            this.ModifyUserId = ManageProvider.Provider.Current().UserId;
            this.ModifyUserName = ManageProvider.Provider.Current().UserName;
        }
        #endregion
    }
}