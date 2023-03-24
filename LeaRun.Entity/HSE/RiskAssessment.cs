using LeaRun.DataAccess.Attributes;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace LeaRun.Entity.HSE
{
    [Description("RiskAssessment[RiskAssessment]")]
    [PrimaryKey("id")]
    public class RiskAssessment : BaseEntity
    {
        /// <summary>
        /// ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("Id")]
        public string Id { get; set; }
        /// <summary>
        /// 部门
        /// </summary>
        /// <returns></returns>
        [DisplayName("T_BM")]
        public string T_BM { get; set; }

        /// <summary>
        /// 风险识别小组成员
        /// </summary>
        /// <returns></returns>
        [DisplayName("T_SBXZ")]
        public string T_SBXZ { get; set; }

        /// <summary>
        /// HSE部门协同人员
        /// </summary>
        /// <returns></returns>
        [DisplayName("T_HSERy")]
        public string T_HSERy { get; set; }

        /// <summary>
        /// 岗位名称:
        /// </summary>
        /// <returns></returns>
        [DisplayName("T_GWMC")]
        public string T_GWMC { get; set; }

        /// <summary>
        /// 批准:
        /// </summary>
        /// <returns></returns>
        [DisplayName("T_PZR")]
        public string T_PZR { get; set; }

        /// <summary>
        /// 时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("T_TIME")]
        public string T_TIME { get; set; }

        /// <summary>
        /// Rev.# 版本号:
        /// </summary>
        /// <returns></returns>
        [DisplayName("T_BBH")]
        public string T_BBH { get; set; }

        /// <summary>
        /// 岗位描述:
        /// </summary>
        /// <returns></returns>
        [DisplayName("T_GWMS")]
        public string T_GWMS { get; set; }

        /// <summary>
        /// 修订原因（如有）:
        /// </summary>
        /// <returns></returns>
        [DisplayName("T_XGYY")]
        public string T_XGYY { get; set; }

        #region 扩展字段名
        [DisplayName("CreateDate")]
        public string CreateDate { get; set; }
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
        public string ModifyDate { get; set; }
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
            this.CreateDate = DateTime.Now.ToString("yyyy_MM-dd");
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
            this.ModifyDate = DateTime.Now.ToString("yyyy_MM-dd");
            this.ModifyUserId = ManageProvider.Provider.Current().UserId;
            this.ModifyUserName = ManageProvider.Provider.Current().UserName;
        }
        #endregion
    }
}
