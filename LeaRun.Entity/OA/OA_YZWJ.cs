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
    /// OA_YZWJ[印章外借]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.10.20 09:09</date>
    /// </author>
    /// </summary>
    [Description("OA_YZWJ[印章外借]")]
    [PrimaryKey("id")]
    public class OA_YZWJ : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// 申请日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("申请日期")]
        public DateTime? sqrq { get; set; }
        /// <summary>
        /// 借出时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("借出时间")]
        public DateTime? jcsj { get; set; }
        /// <summary>
        /// 归还时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("归还时间")]
        public DateTime? ghsj { get; set; }
        /// <summary>
        /// 公司编码
        /// </summary>
        /// <returns></returns>
        [DisplayName("公司编码")]
        public string companyid { get; set; }
        /// <summary>
        /// 公司名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("公司名称")]
        public string companyname { get; set; }
        /// <summary>
        /// 流程类别
        /// </summary>
        /// <returns></returns>
        [DisplayName("流程类别")]
        public string lclb { get; set; }
        /// <summary>
        /// 重要程度
        /// </summary>
        /// <returns></returns>
        [DisplayName("重要程度")]
        public string zycd { get; set; }
        /// <summary>
        /// 部门编码
        /// </summary>
        /// <returns></returns>
        [DisplayName("部门编码")]
        public string departid { get; set; }
        /// <summary>
        /// 申请人id
        /// </summary>
        /// <returns></returns>
        [DisplayName("申请人id")]
        public string userid { get; set; }
        /// <summary>
        /// 申请人
        /// </summary>
        /// <returns></returns>
        [DisplayName("申请人")]
        public string username { get; set; }
        /// <summary>
        /// 盖章份数
        /// </summary>
        /// <returns></returns>
        [DisplayName("盖章份数")]
        public string gzfs { get; set; }
        /// <summary>
        /// 印章类别
        /// </summary>
        /// <returns></returns>
        [DisplayName("印章类别")]
        public string yzlb { get; set; }
        /// <summary>
        /// 申请事由
        /// </summary>
        /// <returns></returns>
        [DisplayName("申请事由")]
        public string sqsy { get; set; }
        /// <summary>
        /// 部门负责人id
        /// </summary>
        /// <returns></returns>
        [DisplayName("部门负责人id")]
        public string bmfzrid { get; set; }
        /// <summary>
        /// 部门负责人
        /// </summary>
        /// <returns></returns>
        [DisplayName("部门负责人")]
        public string bmfzr { get; set; }
        /// <summary>
        /// 分管领导id
        /// </summary>
        /// <returns></returns>
        [DisplayName("分管领导id")]
        public string fgldid { get; set; }
        /// <summary>
        /// 分管领导
        /// </summary>
        /// <returns></returns>
        [DisplayName("分管领导")]
        public string fgld { get; set; }
        /// <summary>
        /// 主要领导id
        /// </summary>
        /// <returns></returns>
        [DisplayName("主要领导id")]
        public string zyldid { get; set; }
        /// <summary>
        /// 主要领导
        /// </summary>
        /// <returns></returns>
        [DisplayName("主要领导")]
        public string zyld { get; set; }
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