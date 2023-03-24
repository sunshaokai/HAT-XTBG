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
    /// EM_InspectionResultItem[消防巡检-巡检结果]
   
    /// </summary>
    [Description("EM_InspectionResultItem[消防巡检-巡检结果]")]
    [PrimaryKey("id")]
    public class EM_InspectionResultItem : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// 巡检结果ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("巡检结果ID")]
        public string InspectionResultId { get; set; }
        /// <summary>
        /// 巡检项编码
        /// </summary>
        /// <returns></returns>
        [DisplayName("巡检项编码")]
        public string unqualifieditem { get; set; }
        /// <summary>
        /// 是否合格
        /// </summary>
        /// <returns></returns>
        [DisplayName("是否合格")]
        public bool checkresult { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("创建时间")]
        public DateTime? createdate { get; set; }
        /// <summary>
        /// 创建用户主键
        /// </summary>
        /// <returns></returns>
        [DisplayName("创建用户主键")]
        public string createuserid { get; set; }
        /// <summary>
        /// 创建用户
        /// </summary>
        /// <returns></returns>
        [DisplayName("创建用户")]
        public string createusername { get; set; }
        /// <summary>
        /// 修改时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("修改时间")]
        public DateTime? modifydate { get; set; }
        /// <summary>
        /// 修改用户主键
        /// </summary>
        /// <returns></returns>
        [DisplayName("修改用户主键")]
        public string modifyuserid { get; set; }
        /// <summary>
        /// 修改用户
        /// </summary>
        /// <returns></returns>
        [DisplayName("修改用户")]
        public string modifyusername { get; set; }
        #endregion

        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            this.id = CommonHelper.GetGuid;
            this.createdate = DateTime.Now;
            this.createuserid = ManageProvider.Provider.Current().UserId;
            this.createusername = ManageProvider.Provider.Current().UserName;
        }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {
            this.id = KeyValue;
            this.modifydate = DateTime.Now;
            this.modifyuserid = ManageProvider.Provider.Current().UserId;
            this.modifyusername = ManageProvider.Provider.Current().UserName;
        }
        #endregion
    }
}