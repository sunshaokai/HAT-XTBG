using LeaRun.DataAccess.Attributes;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace LeaRun.Entity.OA
{
    [Description("SalesOrderMonitoring[SalesOrderMonitoring]")]
    [PrimaryKey("ID")]
    public class SalesOrderMonitoring: BaseEntity
    {
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("ID")]
        public string ID { get; set; }
        /// <summary>
        /// 销售订单号
        /// </summary>
        /// <returns></returns>
        [DisplayName("销售订单号")]
        public string SalesOrNumber { get; set; }
        /// <summary>
        /// 汉捷件码
        /// </summary>
        /// <returns></returns>
        [DisplayName("汉捷件码")]
        public string PartCode { get; set; }/// <summary>
        /// 客户名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("客户名称")]
        public string CustomerShortName { get; set; }
        /// 物件名
        /// </summary>
        /// <returns></returns>
        [DisplayName("物件名")]
        public string ObjectName { get; set; }
        /// 交期
        /// </summary>
        /// <returns></returns>
        [DisplayName("交期")]
        public string LeadTime { get; set; }
        /// <summary>
        /// 订单评审开始时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("订单评审开始时间")]
        public string StartingTime { get; set; }


        /// <summary>
        /// 尺寸报告
        /// </summary>
        /// <returns></returns>
        [DisplayName("尺寸报告")]
        public string CCBG { get; set; }
        /// <summary>
        /// 材质报告
        /// </summary>
        /// <returns></returns>
        [DisplayName("材质报告")]
        public string CZBG { get; set; }
        /// <summary>
        /// 扫描报告
        /// </summary>
        /// <returns></returns>
        [DisplayName("扫描报告")]
        public string SMBG { get; set; }

        /// <summary>
        /// 订单评审结束时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("订单评审结束时间")]
        public string ClosingTime { get; set; }

        /// <summary>
        /// 客户问题
        /// </summary>
        /// <returns></returns>
        [DisplayName("CKHWNT")]
        public string CKHWNT { get; set; }
        /// <summary>
        /// 是否发送
        /// </summary>
        /// <returns></returns>
        [DisplayName("State")]
        public string State { get; set; }

        /// <summary>
        /// 是否上传
        /// </summary>
        /// <returns></returns>
        [DisplayName("sfsc")]
        public string sfsc { get; set; }
        /// <summary>
        /// 销售时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("销售时间")]
        public string SalesApproveTime { get; set; }
        /// <summary>
        /// 财务订单进入QAD时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("财务订单进入QAD时间")]
        public string FinanRuleTime { get; set; }
        [DisplayName("订单下发时间")]
        public string OrderTime { get; set; }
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
