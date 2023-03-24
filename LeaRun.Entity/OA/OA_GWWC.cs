//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2017
// Software Developers @ kyle.sun 2017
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
    /// OA_GWWC[公务外出]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2017.08.31 09:57</date>
    /// </author>
    /// </summary>
    [Description("OA_GWWC[公务外出]")]
    [PrimaryKey("id")]
    public class OA_GWWC : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [DisplayName("")]
        public string id { get; set; }
        /// <summary>
        /// 申请单号
        /// </summary>
        /// <returns></returns>
        [DisplayName("申请单号")]
        public string sqdh { get; set; }
        /// <summary>
        /// 填表日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("填表日期")]
        public DateTime? tbrq { get; set; }
        /// <summary>
        /// 填表人部门
        /// </summary>
        /// <returns></returns>
        [DisplayName("填表人部门")]
        public string tbrbm { get; set; }
        /// <summary>
        /// 填表人工号
        /// </summary>
        /// <returns></returns>
        [DisplayName("填表人工号")]
        public string tbrgh { get; set; }
        /// <summary>
        /// 填表人姓名
        /// </summary>
        /// <returns></returns>
        [DisplayName("填表人姓名")]
        public string tbrxm { get; set; }
        /// <summary>
        /// 填表人职位
        /// </summary>
        /// <returns></returns>
        [DisplayName("填表人职位")]
        public string tbrzw { get; set; }
        /// <summary>
        /// 申请人id
        /// </summary>
        /// <returns></returns>
        [DisplayName("申请人id")]
        public string sqruserid { get; set; }
        /// <summary>
        /// 申请人姓名
        /// </summary>
        /// <returns></returns>
        [DisplayName("申请人姓名")]
        public string sqrusername { get; set; }
        /// <summary>
        /// 申请人工号
        /// </summary>
        /// <returns></returns>
        [DisplayName("申请人工号")]
        public string sqrcode { get; set; }
        /// <summary>
        /// 申请人职位
        /// </summary>
        /// <returns></returns>
        [DisplayName("申请人职位")]
        public string sqrzw { get; set; }
        /// <summary>
        /// 成本中心
        /// </summary>
        /// <returns></returns>
        [DisplayName("成本中心")]
        public string cbzx { get; set; }
        /// <summary>
        /// 外出城市
        /// </summary>
        /// <returns></returns>
        [DisplayName("外出城市")]
        public string wccs { get; set; }
        /// <summary>
        /// 随行人员
        /// </summary>
        /// <returns></returns>
        [DisplayName("随行人员")]
        public string sxry { get; set; }
        /// <summary>
        /// 外出起始时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("外出起始时间")]
        public DateTime? wcksrq { get; set; }
        /// <summary>
        /// 外出截止时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("外出截止时间")]
        public DateTime? wcjssj { get; set; }
        /// <summary>
        /// 共计（小时）
        /// </summary>
        /// <returns></returns>
        [DisplayName("共计（小时）")]
        public decimal? gj { get; set; }
        /// <summary>
        /// 拜访公司名称和详细地址
        /// </summary>
        /// <returns></returns>
        [DisplayName("拜访公司名称和详细地址")]
        public string bfgsmchxxdz { get; set; }
        /// <summary>
        /// 外出类型
        /// </summary>
        /// <returns></returns>
        [DisplayName("外出类型")]
        public string wclx { get; set; }
        /// <summary>
        /// 预计来回里程（公里）
        /// </summary>
        /// <returns></returns>
        [DisplayName("预计来回里程（公里）")]
        public decimal? yjlhlc { get; set; }
        /// <summary>
        /// 返回地点
        /// </summary>
        /// <returns></returns>
        [DisplayName("返回地点")]
        public string fhdd { get; set; }
        /// <summary>
        /// 需订公司当日午餐
        /// </summary>
        /// <returns></returns>
        [DisplayName("需订公司当日午餐")]
        public string xdgsdrwc { get; set; }
        /// <summary>
        /// 预使用的交通工具
        /// </summary>
        /// <returns></returns>
        [DisplayName("预使用的交通工具")]
        public string ysydjtgj { get; set; }
        /// <summary>
        /// 外出事项说明
        /// </summary>
        /// <returns></returns>
        [DisplayName("外出事项说明")]
        public string wcsxsm { get; set; }
        /// <summary>
        /// 代理部门id
        /// </summary>
        /// <returns></returns>
        [DisplayName("代理部门id")]
        public string dlbmdeptid { get; set; }
        /// <summary>
        /// 代理部门名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("代理部门名称")]
        public string dlbmdeptname { get; set; }
        /// <summary>
        /// 代理人id
        /// </summary>
        /// <returns></returns>
        [DisplayName("代理人id")]
        public string dlruserid { get; set; }
        /// <summary>
        /// 代理人姓名
        /// </summary>
        /// <returns></returns>
        [DisplayName("代理人姓名")]
        public string dlrusername { get; set; }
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