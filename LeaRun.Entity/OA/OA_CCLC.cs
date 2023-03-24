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
    /// OA_CCLC[出差流程]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2017.09.04 14:00</date>
    /// </author>
    /// </summary>
    [Description("OA_CCLC[出差流程]")]
    [PrimaryKey("id")]
    public class OA_CCLC : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// 申请单号
        /// </summary>
        /// <returns></returns>
        [DisplayName("申请单号")]
        public string sqdh { get; set; }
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
        /// 填表人id
        /// </summary>
        /// <returns></returns>
        [DisplayName("填表人id")]
        public string tbruserid { get; set; }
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
        /// 申请人职位
        /// </summary>
        /// <returns></returns>
        [DisplayName("申请人职位")]
        public string sqrzw { get; set; }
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
        /// 申请人电话
        /// </summary>
        /// <returns></returns>
        [DisplayName("申请人电话")]
        public string sqrmobile { get; set; }
        /// <summary>
        /// 成本中心归属
        /// </summary>
        /// <returns></returns>
        [DisplayName("成本中心归属")]
        public string cbzxgs { get; set; }
        /// <summary>
        /// 出差开始时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("出差开始时间")]
        public DateTime? starttime { get; set; }
        /// <summary>
        /// 出差结束时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("出差结束时间")]
        public DateTime? endtime { get; set; }
        /// <summary>
        /// 境内出差地点
        /// </summary>
        /// <returns></returns>
        [DisplayName("境内出差地点")]
        public string jnccdd { get; set; }
        /// <summary>
        /// 境外出差地点
        /// </summary>
        /// <returns></returns>
        [DisplayName("境外出差地点")]
        public string jwccdd { get; set; }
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
        /// 出差期间工作安排
        /// </summary>
        /// <returns></returns>
        [DisplayName("出差期间工作安排")]
        public string ccqjgzap { get; set; }
        /// <summary>
        /// 出差办理事项简述
        /// </summary>
        /// <returns></returns>
        [DisplayName("出差办理事项简述")]
        public string ccblsxjs { get; set; }
        /// <summary>
        /// 出差经费预支
        /// </summary>
        /// <returns></returns>
        [DisplayName("出差经费预支")]
        public string ccjfyz { get; set; }
        /// <summary>
        /// 预借金额
        /// </summary>
        /// <returns></returns>
        [DisplayName("预借金额")]
        public decimal? yjje { get; set; }
        /// <summary>
        /// 往返交通费
        /// </summary>
        /// <returns></returns>
        [DisplayName("往返交通费")]
        public decimal? wfjtf { get; set; }
        /// <summary>
        /// 住宿费
        /// </summary>
        /// <returns></returns>
        [DisplayName("住宿费")]
        public decimal? zsf { get; set; }
        /// <summary>
        /// 市交通费
        /// </summary>
        /// <returns></returns>
        [DisplayName("市交通费")]
        public decimal? sjtf { get; set; }
        /// <summary>
        /// 伙食补贴
        /// </summary>
        /// <returns></returns>
        [DisplayName("伙食补贴")]
        public decimal? hsbt { get; set; }
        /// <summary>
        /// 其他费用
        /// </summary>
        /// <returns></returns>
        [DisplayName("其他费用")]
        public decimal? qtfy { get; set; }
        /// <summary>
        /// 合计
        /// </summary>
        /// <returns></returns>
        [DisplayName("合计")]
        public decimal? hj { get; set; }
        /// <summary>
        /// 开户行名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("开户行名称")]
        public string khhmc { get; set; }
        /// <summary>
        /// 开户行地址
        /// </summary>
        /// <returns></returns>
        [DisplayName("开户行地址")]
        public string khhdz { get; set; }
        /// <summary>
        /// 银行卡账号
        /// </summary>
        /// <returns></returns>
        [DisplayName("银行卡账号")]
        public string yhkzh { get; set; }
        /// <summary>
        /// 开户人姓名
        /// </summary>
        /// <returns></returns>
        [DisplayName("开户人姓名")]
        public string khrxm { get; set; }
        /// <summary>
        /// 交通工具
        /// </summary>
        /// <returns></returns>
        [DisplayName("交通工具")]
        public string jtgj { get; set; }
        /// <summary>
        /// 身份证号码（境内）
        /// </summary>
        /// <returns></returns>
        [DisplayName("身份证号码（境内）")]
        public string sfzhmjn { get; set; }
        /// <summary>
        /// 护照号码（境外）
        /// </summary>
        /// <returns></returns>
        [DisplayName("护照号码（境外）")]
        public string hzhm { get; set; }
        /// <summary>
        /// 是否公司派车
        /// </summary>
        /// <returns></returns>
        [DisplayName("是否公司派车")]
        public string sfgspc { get; set; }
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