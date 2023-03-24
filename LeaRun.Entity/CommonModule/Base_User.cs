//=====================================================================================
// All Rights Reserved , Copyright @ Learun 2014
// Software Developers @ Learun 2014
//=====================================================================================

using LeaRun.DataAccess.Attributes;
using LeaRun.Utilities;
using System.Data;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;
using LeaRun.Repository;

namespace LeaRun.Entity
{

    /// <summary>
    /// 用户管理
    /// <author>
    ///		<name>she</name>
    ///		<date>2014.08.11 15:45</date>
    /// </author>
    /// </summary>
    [Description("用户管理")]
    [PrimaryKey("UserId")]
    public class Base_User : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 用户主键
        /// </summary>
        /// <returns></returns>
        [DisplayName("用户主键")]
        public string UserId { get; set; }
        /// <summary>
        /// 公司主键
        /// </summary>
        /// <returns></returns>
        [DisplayName("公司主键")]
        public string CompanyId { get; set; }
        /// <summary>
        /// 部门主键
        /// </summary>
        /// <returns></returns>
        [DisplayName("部门主键")]
        public string DepartmentId { get; set; }
        /// <summary>
        /// 部门名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("部门名称")]
        public string DepartmentName { get; set; }
        /// <summary>
        /// 内部用户
        /// </summary>
        /// <returns></returns>
        [DisplayName("内部用户")]
        public int? InnerUser { get; set; }
        /// <summary>
        /// 用户编码
        /// </summary>
        /// <returns></returns>
        [DisplayName("用户编码")]
        public string Code { get; set; }

        /// <summary>
        /// 登录密码
        /// </summary>
        /// <returns></returns>
        [DisplayName("登录密码")]
        public string Password { get; set; }
        /// <summary>
        /// 密码秘钥
        /// </summary>
        /// <returns></returns>
        [DisplayName("密码秘钥")]
        public string Secretkey { get; set; }

        /// <summary>
        /// 姓名拼音
        /// </summary>
        /// <returns></returns>
        [DisplayName("姓名拼音")]
        public string Spell { get; set; }



        /// <summary>
        /// 电话
        /// </summary>
        /// <returns></returns>
        [DisplayName("电话")]
        public string Telephone { get; set; }
        /// <summary>
        /// QQ号码
        /// </summary>
        /// <returns></returns>
        [DisplayName("QQ号码")]
        public string OICQ { get; set; }
        /// <summary>
        /// 电子邮件
        /// </summary>
        /// <returns></returns>
        [DisplayName("电子邮件")]
        public string Email { get; set; }
        /// <summary>
        /// 最后修改密码日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("最后修改密码日期")]
        public DateTime? ChangePasswordDate { get; set; }
        /// <summary>
        /// 单点登录标识
        /// </summary>
        /// <returns></returns>
        [DisplayName("单点登录标识")]
        public int? OpenId { get; set; }
        /// <summary>
        /// 登录次数
        /// </summary>
        /// <returns></returns>
        [DisplayName("登录次数")]
        public int? LogOnCount { get; set; }
        /// <summary>
        /// 第一次访问时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("第一次访问时间")]
        public DateTime? FirstVisit { get; set; }
        /// <summary>
        /// 上一次访问时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("上一次访问时间")]
        public DateTime? PreviousVisit { get; set; }
        /// <summary>
        /// 最后访问时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("最后访问时间")]
        public DateTime? LastVisit { get; set; }
        /// <summary>
        /// 审核状态
        /// </summary>
        /// <returns></returns>
        [DisplayName("审核状态")]
        public string AuditStatus { get; set; }
        /// <summary>
        /// 审核员主键
        /// </summary>
        /// <returns></returns>
        [DisplayName("审核员主键")]
        public string AuditUserId { get; set; }
        /// <summary>
        /// 审核员
        /// </summary>
        /// <returns></returns>
        [DisplayName("审核员")]
        public string AuditUserName { get; set; }
        /// <summary>
        /// 审核时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("审核时间")]
        public DateTime? AuditDateTime { get; set; }
        /// <summary>
        /// 是否在线
        /// </summary>
        /// <returns></returns>
        [DisplayName("是否在线")]
        public int? Online { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        /// <returns></returns>
        [DisplayName("备注")]
        public string Remark { get; set; }
        /// <summary>
        /// 有效
        /// </summary>
        /// <returns></returns>
        [DisplayName("有效")]
        public int? Enabled { get; set; }
        /// <summary>
        /// 排序码
        /// </summary>
        /// <returns></returns>
        [DisplayName("排序码")]
        public int? SortCode { get; set; }
        /// <summary>
        /// 删除标记
        /// </summary>
        /// <returns></returns>
        [DisplayName("删除标记")]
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
        /// <summary>
        /// 桌面窗口
        /// </summary>
        /// <returns></returns>
        [DisplayName("桌面窗口")]
        public string DeskTop { get; set; }
        /// <summary>
        /// SID
        /// </summary>
        /// <returns></returns>
        [DisplayName("SID")]
        public string SID { get; set; }
        /// <summary>
        /// 直属领导
        /// </summary>
        /// <returns></returns>
        [DisplayName("直属领导")]
        public string Leader { get; set; }
        #endregion
        /// <summary>
        /// 是否是固定日期
        [DisplayName("是否固定日期")]
        /// </summary>
        public int IsFixedDate { get; set; }
        [DisplayName("公积金账号")]
        /// <summary>
        /// 公积金账号
        /// </summary>
        /// 
        public string HousingFund { get; set; }
        /// <summary>
        /// 是否编辑薪资
        /// </summary>
        /// 
        public string ispay { get; set; }
        #region 人力资源配备字段
        /// <summary>
        /// 登录账户(人√)
        /// </summary>
        /// <returns></returns>
        [DisplayName("登录账户/工号")]
        public string Account { get; set; }
        /// <summary>
        /// 姓名(人√)
        /// </summary>
        /// <returns></returns>
        [DisplayName("姓名")]
        public string RealName { get; set; }
        ///// <summary>
        ///// 档案编号
        ///// </summary>
        //[DisplayName("档案编号")]
        //public string dabh { get; set; }
        ///// <summary>
        ///// 政治面貌
        ///// </summary>
        //[DisplayName("政治面貌")]
        //public string zzmm { get; set; }
        /// <summary>
        /// 手机（人 联系方式√）
        /// </summary>
        /// <returns></returns>
        [DisplayName("手机")]
        public string Mobile { get; set; }
        ///// <summary>
        ///// 编制归属
        ///// </summary>
        //[DisplayName("编制归属")]
        //public string bzgs { get; set; }
        ///// <summary>
        ///// 一级部门
        ///// </summary>
        //[DisplayName("一级部门")]
        //public string yjbm { get; set; }
        ///// <summary>
        ///// 二级部门
        ///// </summary>
        //[DisplayName("二级部门")]
        //public string ejbm { get; set; }
        ///// <summary>
        ///// 三级部门
        ///// </summary>
        //[DisplayName("三级部门")]
        //public string sjbm { get; set; }
        ///// <summary>
        ///// 职务
        ///// </summary>
        //[DisplayName("职务")]
        //public string zw { get; set; }
        ///// <summary>
        ///// 入职日期
        ///// </summary>
        //[DisplayName("入职日期")]
        //public DateTime? rzrq { get; set; }
        ///// <summary>
        ///// 入职年限
        ///// </summary>
        //[DisplayName("入职年限")]
        //public string rznx { get; set; }
        ///// <summary>
        ///// 身份证号
        ///// </summary>
        //[DisplayName("身份证号")]
        //public string sfzh { get; set; }
        /// <summary>
        /// 性别（人√）
        /// </summary>
        /// <returns></returns>
        [DisplayName("性别")]
        public string Gender { get; set; }
        /// <summary>
        /// 出生日期（人√）
        /// </summary>
        /// <returns></returns>
        [DisplayName("出生日期")]
        public DateTime? Birthday { get; set; }
        ///// <summary>
        ///// 年龄
        ///// </summary>
        //[DisplayName("年龄")]
        //public string age { get; set; }
        ///// <summary>
        ///// 婚姻状况
        ///// </summary>
        //[DisplayName("婚姻状况")]
        //public string hyzk { get; set; }
        ///// <summary>
        ///// 民族
        ///// </summary>
        //[DisplayName("民族")]
        //public string mz { get; set; }
        ///// <summary>
        ///// 籍贯
        ///// </summary>
        //[DisplayName("籍贯")]
        //public string jg { get; set; }
        ///// <summary>
        ///// 户口所在地
        ///// </summary>
        //[DisplayName("户口所在地")]
        //public string hkszd { get; set; }
        ///// <summary>
        ///// 户籍地址
        ///// </summary>
        //[DisplayName("户籍地址")]
        //public string hjdz { get; set; }
        ///// <summary>
        ///// 联系地址
        ///// </summary>
        //[DisplayName("联系地址")]
        //public string lxdz { get; set; }
        /// <summary>
        /// 紧急联系人
        /// </summary>
        [DisplayName("紧急联系人")]
        public string jjlxr { get; set; }
        /// <summary>
        /// 紧急联系人方式
        /// </summary>
        [DisplayName("紧急联系人方式")]
        public string jjlxrfs { get; set; }
        ///// <summary>
        ///// 学历
        ///// </summary>
        //[DisplayName("学历")]
        //public string xl { get; set; }
        ///// <summary>
        ///// 毕业院校
        ///// </summary>
        //[DisplayName("毕业院校")]
        //public string byyx { get; set; }
        ///// <summary>
        ///// 资格证书
        ///// </summary>
        //[DisplayName("资格证书")]
        //public string zgzs { get; set; }
        ///// <summary>
        ///// 合同签订情况
        ///// </summary>
        //[DisplayName("合同签订情况")]
        //public string htqdqk { get; set; }
        ///// <summary>
        ///// 合同主体
        ///// </summary>
        //[DisplayName("合同主体")]
        //public string htzt { get; set; }
        ///// <summary>
        ///// 个人社保号
        ///// </summary>
        //[DisplayName("个人社保号")]
        //public string grsbh { get; set; }
        ///// <summary>
        ///// 社保购买时间
        ///// </summary>
        //[DisplayName("社保购买时间")]
        //public DateTime? sbgmsj { get; set; }
        ///// <summary>
        ///// 公积金账号
        ///// </summary>
        //[DisplayName("公积金账号")]
        //public string gjjzh { get; set; }
        ///// <summary>
        ///// 公积金购买时间
        ///// </summary>
        //[DisplayName("公积金购买时间")]
        //public DateTime? gjjgmsj { get; set; }
        ///// <summary>
        ///// 参加工作时间
        ///// </summary>
        //[DisplayName("参加工作时间")]
        //public DateTime? cjgzsj { get; set; }
        ///// <summary>
        ///// 工龄
        ///// </summary>
        //[DisplayName("工龄")]
        //public string gl { get; set; }
        ///// <summary>
        ///// 上家公司名称
        ///// </summary>
        //[DisplayName("上家公司名称")]
        //public string sjgsmc { get; set; }
        ///// <summary>
        ///// 上家公司任职岗位
        ///// </summary>
        //[DisplayName("上家公司任职岗位")]
        //public string sjgsrzgw { get; set; }
        ///// <summary>
        ///// 招聘途径
        ///// </summary>
        //[DisplayName("招聘途径")]
        //public string zptj { get; set; }
        ///// <summary>
        ///// 试用期薪资
        ///// </summary>
        //[DisplayName("试用期薪资")]
        //public string syqxz { get; set; }
        ///// <summary>
        ///// 转正薪资
        ///// </summary>
        //[DisplayName("转正薪资")]
        //public string zzxz { get; set; }
        /// <summary>
        /// 现任职薪资
        /// </summary>
        [DisplayName("现任职薪资")]
        public string xrzxz { get; set; }
        ///// <summary>
        ///// 人员性质
        ///// </summary>
        //[DisplayName("人员性质")]
        //public string ryxz { get; set; }
        ///// <summary>
        ///// 农行卡号
        ///// </summary>
        //[DisplayName("农行卡号")]
        //public string nhkh { get; set; }
        ///// <summary>
        ///// 交行卡号
        ///// </summary>
        //[DisplayName("交行卡号")]
        //public string jhkh { get; set; }
        /// <summary>
        /// 头像照片
        /// </summary>
        [DisplayName("头像照片")]
        public string zp { get; set; }
        #endregion

        #region 汉捷人力资源系统配备字段
        /// <summary>
        /// 员工类型
        /// </summary>
        /// <returns></returns>
        [DisplayName("员工类型")]
        public string UserType { get; set; }
        /// <summary>
        /// 职位
        /// </summary>
        /// <returns></returns>
        [DisplayName("职位")]
        public string Position { get; set; }
        /// <summary>
        /// 头像
        /// </summary>
        /// <returns></returns>
        [DisplayName("头像")]
        public string Photo { get; set; }
        /// <summary>
        /// 民族
        /// </summary>
        /// <returns></returns>
        [DisplayName("民族")]
        public string Nation { get; set; }
        /// <summary>
        /// 婚姻状况
        /// </summary>
        /// <returns></returns>
        [DisplayName("婚姻状况")]
        public string MaritalStatus { get; set; }
        /// <summary>
        /// 身份证号
        /// </summary>
        /// <returns></returns>
        [DisplayName("身份证号")]
        public string IdentityCardNumber { get; set; }
        /// <summary>
        /// 籍贯
        /// </summary>
        /// <returns></returns>
        [DisplayName("籍贯")]
        public string NativePlace { get; set; }
        /// <summary>
        /// 居住地址
        /// </summary>
        /// <returns></returns>
        [DisplayName("居住地址")]
        public string Address { get; set; }
        /// <summary>
        /// 户口所在地
        /// </summary>
        /// <returns></returns>
        [DisplayName("户口所在地")]
        public string RegisteredResidence { get; set; }
        /// <summary>
        /// 健康状况
        /// </summary>
        /// <returns></returns>
        [DisplayName("健康状况")]
        public string Health { get; set; }
        /// <summary>
        /// 毕业学校
        /// </summary>
        /// <returns></returns>
        [DisplayName("毕业学校")]
        public string GraduateSchool { get; set; }
        /// <summary>
        /// 所学专业
        /// </summary>
        /// <returns></returns>
        [DisplayName("所学专业")]
        public string Professional { get; set; }
        /// <summary>
        /// 学历
        /// </summary>
        /// <returns></returns>
        [DisplayName("学历")]
        public string Education { get; set; }
        /// <summary>
        /// 学位
        /// </summary>
        /// <returns></returns>
        [DisplayName("学位")]
        public string Degree { get; set; }
        /// <summary>
        /// 入职时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("入职时间")]
        public DateTime? EntryTime { get; set; }
        /// <summary>
        /// 是否为负责人
        /// </summary>
        /// <returns></returns>
        [DisplayName("是否为负责人")]
        public int? IsHeader { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        /// <returns></returns>
        [DisplayName("状态")]
        public string State { get; set; }
        /// <summary>
        /// 转正时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("转正时间")]
        public DateTime? PositiveTime { get; set; }
        /// <summary>
        /// 离职时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("离职时间")]
        public DateTime? TurnoverTime { get; set; }
        /// <summary>
        /// 标识
        /// </summary>
        /// <returns></returns>
        [DisplayName("标识")]
        public byte? Marks { get; set; }
        /// <summary>
        /// 考勤编号
        /// </summary>
        /// <returns></returns>
        [DisplayName("考勤编号")]
        public string SignId { get; set; }
        /// <summary>
        /// 域用户名
        /// </summary>
        /// <returns></returns>
        [DisplayName("域用户名")]
        public string DomainUser { get; set; }
        /// <summary>
        /// 职位等级
        /// </summary>
        /// <returns></returns>
        [DisplayName("职位等级")]
        public string PositionClass { get; set; }
        /// <summary>
        /// 薪酬类型
        /// </summary>
        /// <returns></returns>
        [DisplayName("薪酬类型")]
        public string xctype { get; set; }
        /// <summary>
        /// 银行卡号
        /// </summary>
        /// <returns></returns>
        [DisplayName("银行卡号")]
        public string BankCard { get; set; }
        /// <summary>
        /// 毕业日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("毕业日期")]
        public DateTime? GraduateDate { get; set; }
        /// <summary>
        /// 合同开始日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("合同开始日期")]
        public DateTime? ContractStartDate { get; set; }
        /// <summary>
        /// 合同结束日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("合同结束日期")]
        public DateTime? ContractEndDate { get; set; }
        /// <summary>
        /// 门禁卡号
        /// </summary>
        /// <returns></returns>
        [DisplayName("门禁卡号")]
        public string ControlCode { get; set; }
        /// <summary>
        /// 成本中心
        /// </summary>
        /// <returns></returns>
        [DisplayName("成本中心")]
        public string CostCenter { get; set; }
        /// <summary>
        /// QAD账号
        /// </summary>
        /// <returns></returns>
        [DisplayName("QAD账号")]
        public string QADAccount { get; set; }
        /// <summary>
        /// 公司ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("公司ID")]
        public string jrCompanyId { get; set; }
        /// <summary>
        /// 公司名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("公司名称")]
        public string jrCompanyName { get; set; }
        /// <summary>
        /// 部门ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("部门ID")]
        public string jrDepartmentId { get; set; }
        /// <summary>
        /// 部门名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("部门名称")]
        public string jrDepartmentName { get; set; }
        /// <summary>
        /// 主管ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("主管ID")]
        public string jrLeader { get; set; }
        /// <summary>
        /// 主管姓名
        /// </summary>
        /// <returns></returns>
        [DisplayName("主管姓名")]
        public string jrLeaderName { get; set; }
        /// <summary>
        /// 成本中心
        /// </summary>
        /// <returns></returns>
        [DisplayName("成本中心")]
        public string jrCostCenter { get; set; }
        /// <summary>
        /// 岗位
        /// </summary>
        /// <returns></returns>
        [DisplayName("岗位")]
        public string PostName { get; set; }
        /// <summary>
        /// 岗位
        /// </summary>
        /// <returns></returns>
        [DisplayName("岗位")]
        public string jrPostName { get; set; }
        /// <summary>
        /// 车牌
        /// </summary>
        /// <returns></returns>
        [DisplayName("车牌")]
        public string CarId { get; set; }
        /// <summary>
        /// 车俩品牌
        /// </summary>
        /// <returns></returns>
        [DisplayName("车俩品牌")]
        public string CarPp { get; set; }
        /// <summary>
        /// 车俩颜色牌
        /// </summary>
        /// <returns></returns>
        [DisplayName("车俩颜色")] 
        public string CarColor { get; set; }
        /// <summary>
        /// 工作地点
        /// </summary>
        /// <returns></returns>
        [DisplayName("工作地点")]
        public string WorkPlace { get; set; }
        /// <summary>
        /// 累计年限
        /// </summary>
        /// <returns></returns>
        [DisplayName("累计年限")]
        public decimal? totalYear { get; set; }
        /// <summary>
        /// 英文名
        /// </summary>
        /// <returns></returns>
        [DisplayName("英文名")]
        public string EName{ get; set; }
        /// <summary>
        /// 个人电子邮箱
        /// </summary>
        /// <returns></returns>
        [DisplayName("个人电子邮箱")]
        public string ownEmail { get; set; }
        /// <summary>
        /// TimeCard
        /// </summary>
        /// <returns></returns>
        [DisplayName("TimeCard")]
        public string TimeCard { get; set; }
        /// <summary>
        /// 工作时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("工作时间")]
        public string workingtime { get; set; }
        /// <summary>
        /// 工作鞋码
        /// </summary>
        /// <returns></returns>
        [DisplayName("工作鞋码")]
        public string workingshoes { get; set; }
        /// <summary>
        /// 电脑类型
        /// </summary>
        /// <returns></returns>
        [DisplayName("电脑类型")]
        public string ComputerType { get; set; }
        /// <summary>
        /// 离职原因
        /// </summary>
        /// <returns></returns>
        [DisplayName("离职原因")]
        public string leavingReasons { get; set; }

        #endregion

        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            this.UserId = CommonHelper.GetGuid;
            this.CreateDate = DateTime.Now;
            this.CreateUserId = ManageProvider.Provider.Current().UserId;
            this.CreateUserName = ManageProvider.Provider.Current().UserName;
            this.Secretkey = Md5Helper.MD5(CommonHelper.CreateNo(), 16).ToLower();
            this.Password = Md5Helper.MD5(DESEncrypt.Encrypt(Md5Helper.MD5(this.Password == null ? "123456" : this.Password, 32).ToLower(), this.Secretkey).ToLower(), 32).ToLower();
        }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {
            this.UserId = KeyValue;
            this.ModifyDate = DateTime.Now;
            this.ModifyUserId = ManageProvider.Provider.Current().UserId;
            this.ModifyUserName = ManageProvider.Provider.Current().UserName;
            this.Password = null;
        }

        public override string ToString()
        {
            String DepartmentId = this.DepartmentId; String Company = this.CompanyId; String state = this.State; String gender = this.Gender; string workplace = this.WorkPlace;
            StringBuilder depart = new StringBuilder();
            depart.Append(@"select fullname from Base_Department where DepartmentId='" + this.DepartmentId + "'");
            DataTable DTdepart = DataFactory.Database().FindTableBySql(depart.ToString());
            if (DTdepart.Rows.Count > 0) { DepartmentId = (string)DTdepart.Rows[0][0]; };
            StringBuilder company = new StringBuilder();
            company.Append(@"select fullname from Base_Company where CompanyId='" + this.CompanyId + "'");
            DataTable DTCompany = DataFactory.Database().FindTableBySql(company.ToString());
            if (DTCompany.Rows.Count > 0) { Company = (string)DTCompany.Rows[0][0]; };
            string leader = this.Leader;
            if (!string.IsNullOrEmpty(leader) && !"null".Equals(Leader))
            {
                string sql = "select code from base_user where userID='"+ Leader + "'";
                DataTable dt = DataFactory.Database().FindTableBySql(sql);
                if (dt.Rows.Count > 0)
                {
                    sql = "select id from S_User where worknum='"+dt.Rows[0][0].ToString()+"'";
                    DataTable d2 = DataFactory.DatabaseMore("MYOA_SqlServer").FindTableBySql(sql);
                    if (d2.Rows.Count > 0)
                    {
                        leader = d2.Rows[0][0].ToString();
                    }
                }
            }
            if (this.WorkPlace == "老厂") { workplace = "1";  } else if (this.WorkPlace == "新厂") { workplace = "2"; }
            if (this.State == "正式") { state = "2"; } else if (this.State == "试用期") { state = "1"; } else if(this.State == "已离职") { state = "3"; } else if (this.State == "待入职") { state = "4"; };
            if (this.Gender == "男") { gender = "1"; }else if (this.Gender == "女") { gender = "2"; };
            return "\"" + this.UserId + "\",\"" + Company + "\",\"" + DepartmentId + "\",\"" + this.DepartmentName + "\",\"" + this.InnerUser + "\",\"" + this.Code + "\",\"" + this.Account + "\",\"" + this.Password + "\",\"" + this.Secretkey + "\",\"" + this.RealName + "\",\"" + this.Spell + "\",\"" + gender + "\",\"" + this.Birthday + "\",\"" + this.Mobile + "\",\"" + this.Telephone + "\",\"" + this.OICQ + "\",\"" + this.Email + "\",\"" + this.ChangePasswordDate + "\",\"" + this.OpenId + "\",\"" + this.LogOnCount + "\",\"" + this.FirstVisit + "\",\"" + this.PreviousVisit + "\",\"" + this.LastVisit + "\",\"" + this.AuditStatus + "\",\"" + this.AuditUserId + "\",\"" + this.AuditUserName + "\",\"" + this.AuditDateTime + "\",\"" + this.Online + "\",\"" + this.Remark + "\",\"" + this.Enabled + "\",\"" + this.SortCode + "\",\"" + this.DeleteMark + "\",\"" + this.CreateDate + "\",\"" + this.CreateUserId + "\",\"" + this.CreateUserName + "\",\"" + this.ModifyDate + "\",\"" + this.ModifyUserId + "\",\"" + this.ModifyUserName + "\",\"" + this.DeskTop + "\",\"" + this.SID + "\",\"" + leader + "\""
            //+ this.dabh + "\",\"" + this.zzmm + "\",\"" + this.bzgs + "\",\"" + this.yjbm + "\",\"" + this.ejbm + "\",\"" + this.sjbm + "\",\"" + this.zw + "\",\"" + this.rzrq + "\",\"" + this.rznx + "\",\"" + this.sfzh + "\",\"" + this.age + "\",\"" + this.hyzk + "\",\"" + this.mz + "\",\"" + this.jg + "\",\"" + this.hkszd + "\",\"" + this.hjdz + "\",\"" + this.lxdz + "\",\"" + this.jjlxr + "\",\"" + this.jjlxrfs + "\",\"" + this.xl + "\",\"" + this.byyx + "\",\"" + this.zgzs + "\",\"" + this.htqdqk + "\",\"" + this.htzt + "\",\"" + this.grsbh + "\",\"" + this.sbgmsj + "\",\"" + this.gjjzh + "\",\"" + this.gjjgmsj + "\",\"" + this.cjgzsj + "\",\"" + this.gl + "\",\"" + this.sjgsmc + "\",\"" + this.sjgsrzgw + "\",\"" + this.zptj + "\",\"" + this.syqxz + "\",\"" + this.zzxz + "\",\"" + this.xrzxz + "\",\"" + this.ryxz + "\",\"" + this.nhkh + "\",\"" + this.jhkh 
            + ",\"" + this.zp + "\",\"" + this.UserType + "\",\"" + this.Position + "\",\"" + this.Photo + "\",\"" + this.Nation + "\",\"" + this.MaritalStatus + "\",\"" + this.IdentityCardNumber + "\",\"" + this.NativePlace + "\",\"" + this.Address + "\",\"" + this.RegisteredResidence + "\",\"" + this.Health + "\",\"" + this.GraduateSchool + "\",\"" + this.Professional + "\",\"" + this.Education + "\",\"" + this.Degree + "\",\"" + this.EntryTime + "\",\"" + this.IsHeader + "\",\"" + state + "\",\"" + this.PositiveTime + "\",\"" + this.TurnoverTime + "\",\"" + this.Marks + "\",\"" + this.SignId + "\",\"" + this.DomainUser + "\",\"" + this.PositionClass + "\",\"" + this.BankCard + "\",\"" + this.GraduateDate + "\",\"" + this.ContractStartDate + "\",\"" + this.ContractEndDate + "\",\"" + this.ControlCode + "\",\"" + this.CostCenter + "\",\"" + this.QADAccount + "\",\"" + this.CarId + "\",\"" + workplace + "\",\"" + this.totalYear + "\",\"" + this.xrzxz + "\",\"" + this.EName + "\",\"" + this.ownEmail + "\",\"" + this.xctype + "\"";
        }
        #endregion
    }
}