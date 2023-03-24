//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2019
// Software Developers @ kyle.sun 2019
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
    /// OA_weeklyGL[OA_weeklyGL]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2019.01.15 10:17</date>
    /// </author>
    /// </summary>
    [Description("OA_weeklyGL[OA_weeklyGL]")]
    [PrimaryKey("id")]
    public class OA_weeklyGL : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// 部门ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("部门ID")]
        public string DepartmentId { get; set; }
        /// <summary>
        /// 部门
        /// </summary>
        /// <returns></returns>
        [DisplayName("部门")]
        public string DepartmentName { get; set; }
        /// <summary>
        /// 第几周
        /// </summary>
        /// <returns></returns>
        [DisplayName("第几周")]
        public string Week { get; set; }
        /// <summary>
        /// 周报
        /// </summary>
        /// <returns></returns>
        [DisplayName("周报")]
        public string Weekly { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        /// <returns></returns>
        [DisplayName("状态")]
        public string state { get; set; }
        /// <summary>
        /// CreateDate
        /// </summary>
        /// <returns></returns>
        [DisplayName("CreateDate")]
        public DateTime? CreateDate { get; set; }
        /// <summary>
        /// CreateUserId
        /// </summary>
        /// <returns></returns>
        [DisplayName("CreateUserId")]
        public string CreateUserId { get; set; }
        /// <summary>
        /// CreateUserName
        /// </summary>
        /// <returns></returns>
        [DisplayName("CreateUserName")]
        public string CreateUserName { get; set; }
        /// <summary>
        /// ModyfiDate
        /// </summary>
        /// <returns></returns>
        [DisplayName("ModyfiDate")]
        public DateTime? ModyfiDate { get; set; }
        /// <summary>
        /// ModifyId
        /// </summary>
        /// <returns></returns>
        [DisplayName("ModifyId")]
        public string ModifyId { get; set; }
        /// <summary>
        /// ModifyName
        /// </summary>
        /// <returns></returns>
        [DisplayName("ModifyName")]
        public string ModifyName { get; set; }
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
                                            }
        #endregion
    }
}