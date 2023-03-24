using LeaRun.DataAccess.Attributes;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace LeaRun.Entity.HR
{
    [Description("HR_DBCZ[HR_DBCZ]")]
    [PrimaryKey("id")]
    public class HR_DBCZ : BaseEntity
    {

        /// <summary>
        /// 员工姓名
        /// </summary>
        /// <returns></returns>
        [DisplayName("ITEM1")]
        public string ITEM1 { get; set; }
        /// <summary>
        /// 工号
        /// </summary>
        /// <returns></returns>
        [DisplayName("ITEM2")]
        public string ITEM2 { get; set; }
        /// <summary>
        /// 部门/职位
        /// </summary>
        /// <returns></returns>
        [DisplayName("ITEM3")]
        public string ITEM3 { get; set; }
        /// <summary>
        /// 成本中心
        /// </summary>
        /// <returns></returns>
        [DisplayName("ITEM9")]
        public string ITEM9 { get; set; }
        /// <summary>
        /// 调休指定时间起
        /// </summary>
        /// <returns></returns>
        [DisplayName("ITEM18")]
        public string ITEM18 { get; set; }
        /// <summary>
        /// 调休指定时间止
        /// </summary>
        /// <returns></returns>
        [DisplayName("ITEM19")]
        public string ITEM19 { get; set; }
        /// <summary>
        /// 原班次
        /// </summary>
        /// <returns></returns>
        [DisplayName("ITEM11")]
        public string ITEM11 { get; set; }
        /// <summary>
        /// 现班次
        /// </summary>
        /// <returns></returns>
        [DisplayName("ITEM21")]
        public string ITEM21 { get; set; }
        /// <summary>
        /// 原上班时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("ITEM20")]
        public string ITEM20 { get; set; }
        /// <summary>
        /// 调班补助
        /// </summary>
        /// <returns></returns>
        [DisplayName("ITEM14")]
        public string ITEM14 { get; set; }
        
        #region 扩展字段名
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
        /// ModifyDate
        /// </summary>
        /// <returns></returns>
        [DisplayName("ModifyDate")]
        public DateTime? ModifyDate { get; set; }
        /// <summary>
        /// ModifyUserId
        /// </summary>
        /// <returns></returns>
        [DisplayName("ModifyUserId")]
        public string ModifyUserId { get; set; }
        /// <summary>
        /// ModifyUserName
        /// </summary>
        /// <returns></returns>
        [DisplayName("ModifyUserName")]
        public string ModifyUserName { get; set; }

        #endregion
        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            //this.id = CommonHelper.GetGuid;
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
            //this.id = KeyValue;
            this.ModifyDate = DateTime.Now;
            this.ModifyUserId = ManageProvider.Provider.Current().UserId;
            this.ModifyUserName = ManageProvider.Provider.Current().UserName;
        }
        #endregion
    }
}
