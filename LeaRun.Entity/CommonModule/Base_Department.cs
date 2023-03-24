//=====================================================================================
// All Rights Reserved , Copyright @ Learun 2014
// Software Developers @ Learun 2014
//=====================================================================================

using LeaRun.DataAccess.Attributes;
using LeaRun.Utilities;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Data;
using LeaRun.Repository;


namespace LeaRun.Entity
{
    /// <summary>
    /// 部门管理
    /// <author>
    ///		<name>she</name>
    ///		<date>2014.08.07 12:36</date>
    /// </author>
    /// </summary>
    [Description("部门管理")]
    [PrimaryKey("DepartmentId")]
    public class Base_Department : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 部门主键
        /// </summary>
        /// <returns></returns>
        [DisplayName("部门主键")]
        public string DepartmentId { get; set; }
        /// <summary>
        /// 公司主键
        /// </summary>
        /// <returns></returns>
        [DisplayName("公司主键")]
        public string CompanyId { get; set; }
        /// <summary>
        /// 父级主键
        /// </summary>
        /// <returns></returns>
        [DisplayName("父级主键")]
        public string ParentId { get; set; }
        /// <summary>
        /// 编码
        /// </summary>
        /// <returns></returns>
        [DisplayName("编码")]
        public string Code { get; set; }
        /// <summary>
        /// 名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("名称")]
        public string FullName { get; set; }
        /// <summary>
        /// 简称
        /// </summary>
        /// <returns></returns>
        [DisplayName("简称")]
        public string ShortName { get; set; }
        /// <summary>
        /// 性质
        /// </summary>
        /// <returns></returns>
        [DisplayName("性质")]
        public string Nature { get; set; }
        /// <summary>
        /// 负责人
        /// </summary>
        /// <returns></returns>
        [DisplayName("负责人")]
        public string Manager { get; set; }
        /// <summary>
        /// 联系电话
        /// </summary>
        /// <returns></returns>
        [DisplayName("联系电话")]
        public string Phone { get; set; }
        /// <summary>
        /// 传真
        /// </summary>
        /// <returns></returns>
        [DisplayName("传真")]
        public string Fax { get; set; }
        /// <summary>
        /// 电子邮件
        /// </summary>
        /// <returns></returns>
        [DisplayName("电子邮件")]
        public string Email { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        /// <returns></returns>
        [DisplayName("备注")]
        public string Remark { get; set; }
        /// <summary>
        /// 有效
        /// </summary>
        /// <returns></returns>
        [DisplayName("有效")]
        public int? Enabled { get; set; }
        /// <summary>
        /// 排序码
        /// </summary>
        /// <returns></returns>
        [DisplayName("排序码")]
        public int? SortCode { get; set; }
        /// <summary>
        /// 删除标记
        /// </summary>
        /// <returns></returns>
        [DisplayName("删除标记")]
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
            this.DepartmentId = CommonHelper.GetGuid;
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
            this.DepartmentId = KeyValue;
            this.ModifyDate = DateTime.Now;
            this.ModifyUserId = ManageProvider.Provider.Current().UserId;
            this.ModifyUserName = ManageProvider.Provider.Current().UserName;
        }

        public override string ToString()
        {
            String Company = this.CompanyId;
            StringBuilder company = new StringBuilder();
            company.Append(@"select fullname from Base_Company where CompanyId='" + this.CompanyId + "'");
            DataTable DTCompany = DataFactory.Database().FindTableBySql(company.ToString());
            if (DTCompany.Rows.Count > 0) { Company = (string)DTCompany.Rows[0][0]; } else {
                company.Clear();company.Append("select distinct based2.FullName as FullName,based2.Code as Code from Base_Department based1,Base_Department based2 where based1.CompanyId=based2.DepartmentId and based1.CompanyId='" + this.CompanyId+"'");
                DataTable based2Data= DataFactory.Database().FindTableBySql(company.ToString());
                if (based2Data.Rows.Count > 0)
                {
                    Company = (string)based2Data.Rows[0]["FullName"];
                }
            };

            return "\""+this.DepartmentId+ "\",\""+ Company + "\",\""+this.ParentId+"\",\""+this.Code+"\",\""+this.FullName+"\",\""+this.ShortName+"\",\""+this.Nature+"\",\""+this.Manager+"\",\""+this.Phone+"\",\""+this.Fax+"\",\""+this.Email+"\",\""+this.Remark+"\",\""+this.Enabled+"\",\""+this.SortCode+"\",\""+this.DeleteMark+"\",\""+this.CreateDate+"\",\""+this.CreateUserId+"\",\""+this.CreateUserName+"\",\""+this.ModifyDate+"\",\""+this.ModifyUserId+"\",\""+this.ModifyUserName+"\"";
        }

        #endregion
    }
}