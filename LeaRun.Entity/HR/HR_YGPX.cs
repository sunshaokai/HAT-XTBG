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
    /// HR_YGPX[员工培训记录]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.10.18 10:50</date>
    /// </author>
    /// </summary>
    [Description("HR_YGPX[员工培训记录]")]
    [PrimaryKey("id")]
    public class HR_YGPX : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// 年份
        /// </summary>
        /// <returns></returns>
        [DisplayName("年份")]
        public int? year { get; set; }
        /// <summary>
        /// 月份
        /// </summary>
        /// <returns></returns>
        [DisplayName("月份")]
        public int? month { get; set; }
        /// <summary>
        /// 培训项目
        /// </summary>
        /// <returns></returns>
        [DisplayName("培训项目")]
        public string pxxm { get; set; }
        /// <summary>
        /// 培训内容
        /// </summary>
        /// <returns></returns>
        [DisplayName("培训内容")]
        public string pxnr { get; set; }
        /// <summary>
        /// 培训对象
        /// </summary>
        /// <returns></returns>
        [DisplayName("培训对象")]
        public string pxdx { get; set; }
        /// <summary>
        /// 人数
        /// </summary>
        /// <returns></returns>
        [DisplayName("人数")]
        public int? rs { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("开始时间")]
        public DateTime? kssj { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("结束时间")]
        public DateTime? jssj { get; set; }
        /// <summary>
        /// 地点
        /// </summary>
        /// <returns></returns>
        [DisplayName("地点")]
        public string dd { get; set; }
        /// <summary>
        /// 培训形式
        /// </summary>
        /// <returns></returns>
        [DisplayName("培训形式")]
        public string pxxs { get; set; }
        /// <summary>
        /// 教师
        /// </summary>
        /// <returns></returns>
        [DisplayName("教师")]
        public string teacher { get; set; }
        /// <summary>
        /// 费用
        /// </summary>
        /// <returns></returns>
        [DisplayName("费用")]
        public decimal? cost { get; set; }
        /// <summary>
        /// 负责人
        /// </summary>
        /// <returns></returns>
        [DisplayName("负责人")]
        public string fzr { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        /// <returns></returns>
        [DisplayName("备注")]
        public string bz { get; set; }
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