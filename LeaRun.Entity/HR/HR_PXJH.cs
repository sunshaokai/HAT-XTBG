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
    /// 培训计划
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.10.18 10:48</date>
    /// </author>
    /// </summary>
    [Description("培训计划")]
    [PrimaryKey("id")]
    public class HR_PXJH : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// 年度
        /// </summary>
        /// <returns></returns>
        [DisplayName("年度")]
        public int? year { get; set; }
        /// <summary>
        /// 培训类别
        /// </summary>
        /// <returns></returns>
        [DisplayName("培训类别")]
        public string pxlb { get; set; }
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
        /// 培训形式
        /// </summary>
        /// <returns></returns>
        [DisplayName("培训形式")]
        public string pxxs { get; set; }
        /// <summary>
        /// 参加人员
        /// </summary>
        /// <returns></returns>
        [DisplayName("参加人员")]
        public string cjry { get; set; }
        /// <summary>
        /// 讲师
        /// </summary>
        /// <returns></returns>
        [DisplayName("讲师")]
        public string js { get; set; }
        /// <summary>
        /// 培训时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("培训时间")]
        public int? pxsj { get; set; }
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