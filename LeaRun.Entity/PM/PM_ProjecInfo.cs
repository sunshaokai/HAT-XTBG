//=====================================================================================
// All Rights Reserved , Copyright @ Learun 2015
// Software Developers @ Learun 2015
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
    /// 项目信息表
    /// <author>
    ///		<name>she</name>
    ///		<date>2015.01.31 10:44</date>
    /// </author>
    /// </summary>
    [Description("项目信息表")]
    [PrimaryKey("ptid")]
    public class PM_ProjecInfo : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 项目ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("项目ID")]
        public string ptid { get; set; }
        /// <summary>
        /// 项目名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("项目名称")]
        public string pname { get; set; }
        /// <summary>
        /// 项目编号
        /// </summary>
        /// <returns></returns>
        [DisplayName("项目编号")]
        public string pcode { get; set; }
        /// <summary>
        /// 建设单位
        /// </summary>
        /// <returns></returns>
        [DisplayName("建设单位")]
        public string prowner { get; set; }
        /// <summary>
        /// 工程类别
        /// </summary>
        /// <returns></returns>
        [DisplayName("工程类别")]
        public string pcategory { get; set; }
        /// <summary>
        /// 结构类型
        /// </summary>
        /// <returns></returns>
        [DisplayName("结构类型")]
        public string structurecategory { get; set; }
        /// <summary>
        /// 建筑面积
        /// </summary>
        /// <returns></returns>
        [DisplayName("建筑面积")]
        public decimal? parea { get; set; }
        /// <summary>
        /// 建筑面积
        /// </summary>
        /// <returns></returns>
        [DisplayName("用地面积")]
        public decimal? landarea { get; set; }
        /// <summary>
        /// 建筑面积
        /// </summary>
        /// <returns></returns>
        [DisplayName("容积率")]
        public decimal? floorarearatio { get; set; }
        /// <summary>
        /// 工程造价
        /// </summary>
        /// <returns></returns>
        [DisplayName("工程造价")]
        public decimal? pcost { get; set; }
        /// <summary>
        /// 工程地点
        /// </summary>
        /// <returns></returns>
        [DisplayName("工程地点")]
        public string plocation { get; set; }
        /// <summary>
        /// 项目经理
        /// </summary>
        /// <returns></returns>
        [DisplayName("项目经理")]
        public string pmanager { get; set; }
        /// <summary>
        /// 计划开工时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("计划开工时间")]
        public DateTime? planbegintime { get; set; }
        /// <summary>
        /// 计划竣工时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("计划竣工时间")]
        public DateTime? planendtime { get; set; }
        /// <summary>
        /// 计划工期
        /// </summary>
        /// <returns></returns>
        [DisplayName("计划工期")]
        public int? plandatelimit { get; set; }
        /// <summary>
        /// 实际开工时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("实际开工时间")]
        public DateTime? actualbegintime { get; set; }
        /// <summary>
        /// 公司id
        /// </summary>
        /// <returns></returns>
        [DisplayName("项目所属公司")]
        public string CompanyId { get; set; }
        /// <summary>
        /// 项目所属项目部ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("项目所属项目部")]
        public string DepartmentId { get; set; }
        /// <summary>
        /// 项目概况
        /// </summary>
        /// <returns></returns>
        [DisplayName("项目概况")]
        public string pintroduce { get; set; }
        /// <summary>
        /// 项目经度
        /// </summary>
        /// <returns></returns>
        [DisplayName("项目经度")]
        public Single? longitude { get; set; }
        /// <summary>
        /// 项目纬度
        /// </summary>
        /// <returns></returns>
        [DisplayName("项目纬度")]
        public Single? latitude { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        /// <returns></returns>
        [DisplayName("备注")]
        public string remark { get; set; }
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
            this.ptid = CommonHelper.GetGuid;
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
            this.ptid = KeyValue;
            this.ModifyDate = DateTime.Now;
            this.ModifyUserId = ManageProvider.Provider.Current().UserId;
            this.ModifyUserName = ManageProvider.Provider.Current().UserName;
        }
        #endregion
    }
}