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
    /// HR_YGDD[员工调动]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.11.18 09:08</date>
    /// </author>
    /// </summary>
    [Description("HR_YGDD[员工调动]")]
    [PrimaryKey("id")]
    public class HR_YGDD : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// 调动编号
        /// </summary>
        /// <returns></returns>
        [DisplayName("调动编号")]
        public string ddbh { get; set; }
        /// <summary>
        /// 调动时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("调动时间")]
        public DateTime? ddsj { get; set; }
        /// <summary>
        /// 职工id
        /// </summary>
        /// <returns></returns>
        [DisplayName("职工id")]
        public string userid { get; set; }
        /// <summary>
        /// 职工姓名
        /// </summary>
        /// <returns></returns>
        [DisplayName("职工姓名")]
        public string username { get; set; }
        /// <summary>
        /// 原公司id
        /// </summary>
        /// <returns></returns>
        [DisplayName("原公司id")]
        public string ycompanyid { get; set; }
        /// <summary>
        /// 原公司
        /// </summary>
        /// <returns></returns>
        [DisplayName("原公司")]
        public string ycompanyname { get; set; }
        /// <summary>
        /// 原部门id
        /// </summary>
        /// <returns></returns>
        [DisplayName("原部门id")]
        public string ybmid { get; set; }
        /// <summary>
        /// 原部门
        /// </summary>
        /// <returns></returns>
        [DisplayName("原部门")]
        public string ybmname { get; set; }
        /// <summary>
        /// 原岗位id
        /// </summary>
        /// <returns></returns>
        [DisplayName("原岗位id")]
        public string ygwid { get; set; }
        /// <summary>
        /// 原岗位
        /// </summary>
        /// <returns></returns>
        [DisplayName("原岗位")]
        public string ygwname { get; set; }
        /// <summary>
        /// 现公司id
        /// </summary>
        /// <returns></returns>
        [DisplayName("现公司id")]
        public string xcompanyid { get; set; }
        /// <summary>
        /// 现公司
        /// </summary>
        /// <returns></returns>
        [DisplayName("现公司")]
        public string xcompanyname { get; set; }
        /// <summary>
        /// 现部门id
        /// </summary>
        /// <returns></returns>
        [DisplayName("现部门id")]
        public string xbmid { get; set; }
        /// <summary>
        /// 现部门
        /// </summary>
        /// <returns></returns>
        [DisplayName("现部门")]
        public string xbmname { get; set; }
        /// <summary>
        /// 现岗位id
        /// </summary>
        /// <returns></returns>
        [DisplayName("现岗位id")]
        public string xgwid { get; set; }
        /// <summary>
        /// 现岗位
        /// </summary>
        /// <returns></returns>
        [DisplayName("现岗位")]
        public string xgwname { get; set; }
        /// <summary>
        /// 调动原因
        /// </summary>
        /// <returns></returns>
        [DisplayName("调动原因")]
        public string ddyy { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        /// <returns></returns>
        [DisplayName("备注")]
        public string remark { get; set; }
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