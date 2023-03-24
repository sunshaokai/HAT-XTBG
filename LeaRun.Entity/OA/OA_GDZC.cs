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
    /// OA_GDZC[固定资产]
    /// <author>
    ///		<name>kyle.ji</name>
    ///		<date>2017.11.13 11:42</date>
    /// </author>
    /// </summary>
    [Description("OA_GDZC[固定资产]")]
    [PrimaryKey("id")]
    public class OA_GDZC : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// 资产编号
        /// </summary>
        /// <returns></returns>
        [DisplayName("资产编号")]
        public string assetnumber { get; set; }
        /// <summary>
        /// 电脑类型
        /// </summary>
        /// <returns></returns>
        [DisplayName("电脑类型")]
        public string computertype { get; set; }

        /// <summary>
        /// 寿命
        /// </summary>
        /// <returns></returns>
        [DisplayName("寿命")]
        public int? sm { get; set; }
        /// <summary>
        /// 是否报废
        /// </summary>
        /// <returns></returns>
        [DisplayName("是否报废")]
        public string isBf { get; set; }
        /// <summary>
        /// 计算机名
        /// </summary>
        /// <returns></returns>
        [DisplayName("计算机名")]
        public string pcname { get; set; }
        /// <summary>
        /// 服务编号
        /// </summary>
        /// <returns></returns>
        [DisplayName("服务编号")]
        public string servicenumber { get; set; }
        /// <summary>
        /// 快速服务代码
        /// </summary>
        /// <returns></returns>
        [DisplayName("快速服务代码")]
        public string quickservice { get; set; }
        /// <summary>
        /// 型号
        /// </summary>
        /// <returns></returns>
        [DisplayName("型号")]
        public string version { get; set; }

        /// <summary>
        /// 处理器
        /// </summary>
        /// <returns></returns>
        [DisplayName("处理器")]
        public string processor { get; set; }
        /// <summary>
        /// 内存
        /// </summary>
        /// <returns></returns>
        [DisplayName("内存")]
        public string memory { get; set; }
        /// <summary>
        /// 硬盘
        /// </summary>
        /// <returns></returns>
        [DisplayName("硬盘")]
        public string harddisk { get; set; }
        /// <summary>
        /// 操作系统
        /// </summary>
        /// <returns></returns>
        [DisplayName("操作系统")]
        public string os { get; set; }
        /// <summary>
        /// office软件
        /// </summary>
        /// <returns></returns>
        [DisplayName("office软件")]
        public string officesoftware { get; set; }
        /// <summary>
        /// 购入年月
        /// </summary>
        /// <returns></returns>
        [DisplayName("购入年月")]
        public DateTime? tobuytime { get; set; }
        /// <summary>
        /// 使用部门
        /// </summary>
        /// <returns></returns>
        [DisplayName("使用部门")]
        public string userdepartment { get; set; }
        /// <summary>
        /// 使用部门id
        /// </summary>
        /// <returns></returns>
        [DisplayName("使用部门id")]
        public string userdepartmentid { get; set; }
        /// <summary>
        /// 保管人
        /// </summary>
        /// <returns></returns>
        [DisplayName("保管人")]
        public string keeper { get; set; }

        /// <summary>
        /// 保管人id
        /// </summary>
        /// <returns></returns>
        [DisplayName("保管人id")]
        public string keeperid { get; set; }

        /// <summary>
        /// 健康状况
        /// </summary>
        [DisplayName("健康状况")]
        public string health { get; set; }

        /// <summary>
        /// 专用备注
        /// </summary>
        /// <returns></returns>
        [DisplayName("专用备注")]
        public string dedicatedcomment { get; set; }
        /// <summary>
        /// 最后使用人
        /// </summary>
        /// <returns></returns>
        [DisplayName("最后使用人")]
        public string finaluser { get; set; }
        /// <summary>
        /// 最后使用人id
        /// </summary>
        /// <returns></returns>
        [DisplayName("最后使用人id")]
        public string finaluserid { get; set; }
        /// <summary>
        /// 上网权限
        /// </summary>
        /// <returns></returns>
        [DisplayName("上网权限")]
        public string accessauthority { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        /// <returns></returns>
        
        [DisplayName("备注")]
        public string comment { get; set; }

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
        /// 显示器型号
        /// </summary>
        /// <returns></returns>
        [DisplayName("显示器型号")]
        public string displaymodel { get; set; }
        /// <summary>
        /// 显示器序列号
        /// </summary>
        /// <returns></returns>
        [DisplayName("显示器序列号")]
        public string displaynumber { get; set; }
        /// <summary>
        /// 显示器尺寸
        /// </summary>
        /// <returns></returns>
        [DisplayName("显示器尺寸")]
        public string displaysize { get; set; }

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