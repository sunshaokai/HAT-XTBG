using LeaRun.DataAccess.Attributes;
using LeaRun.Utilities;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace LeaRun.Entity
{
    /// <summary>
    /// FileModule_file[正式文件管理文件表]
    /// </summary>
    [Description("FileModule_file[正式文件管理文件表]")]
    [PrimaryKey("id")]
    public class FileModule_file : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("ID")]
        public int? id { get; set; }
        /// <summary>
        /// 文档主键
        /// </summary>
        /// <returns></returns>
        [DisplayName("文档主键")]
        public string FileId { get; set; }
        /// <summary>
        /// 文档名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("文档名称")]
        public string Name { get; set; }
        /// <summary>
        /// 文件夹主键
        /// </summary>
        /// <returns></returns>
        [DisplayName("文件夹主键")]
        public string FolderId { get; set; }
        /// <summary>
        /// 审批状态
        /// </summary>
        /// <returns></returns>
        [DisplayName("审批状态")]
        public int? Status { get; set; }
        /// <summary>
        /// 培训时长
        /// </summary>
        /// <returns></returns>
        [DisplayName("培训时长")]
        public int? FileTime { get; set; }
        /// <summary>
        /// 流程实例ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("流程实例ID")]
        public int? WorkID { get; set; }
        /// <summary>
        /// 版本
        /// </summary>
        /// <returns></returns>
        [DisplayName("版本")]
        public string Version { get; set; }
        /// <summary>
        /// 版本说明
        /// </summary>
        /// <returns></returns>
        [DisplayName("版本说明")]
        public string VersionMark { get; set; }
        /// <summary>
        /// 当前版本
        /// </summary>
        /// <returns></returns>
        [DisplayName("当前版本")]
        public int? CurrentMark { get; set; }
        /// <summary>
        /// 关联目标数据
        /// </summary>
        /// <returns></returns>
        [DisplayName("关联目标数据")]
        public string TargetId { get; set; }
        /// <summary>
        /// 关联目标数据名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("关联目标数据名称")]
        public string TargetName { get; set; }
        /// <summary>
        /// 文件名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("文件名称")]
        public string FileName { get; set; }
        /// <summary>
        /// 文件路径
        /// </summary>
        /// <returns></returns>
        [DisplayName("文件路径")]
        public string FilePath { get; set; }
        /// <summary>
        /// 文件大小
        /// </summary>
        /// <returns></returns>
        [DisplayName("文件大小")]
        public string FileSize { get; set; }
        /// <summary>
        /// 文件后缀名
        /// </summary>
        /// <returns></returns>
        [DisplayName("文件后缀名")]
        public string FileExtensions { get; set; }
        /// <summary>
        /// 文件类型
        /// </summary>
        /// <returns></returns>
        [DisplayName("文件类型")]
        public string FileType { get; set; }
        /// <summary>
        /// 图标
        /// </summary>
        /// <returns></returns>
        [DisplayName("图标")]
        public string Icon { get; set; }
        /// <summary>
        /// IP审批
        /// </summary>
        /// <returns></returns>
        [DisplayName("IP备注")]
        public string IPContext { get; set; }
        /// <summary>
        /// CEO备注
        /// </summary>
        /// <returns></returns>
        [DisplayName("CEO备注")]
        public string CEOContext { get; set; }
        /// <summary>
        /// IP审批
        /// </summary>
        /// <returns></returns>
        [DisplayName("IP审批")]
        public string IPState { get; set; }
        /// <summary>
        /// CEO审批
        /// </summary>
        /// <returns></returns>
        [DisplayName("CEO审批")]
        public string CEOState { get; set; }
        /// <summary>
        /// 级别
        /// </summary>
        /// <returns></returns>
        [DisplayName("级别")]
        public string opit { get; set; }
        /// <summary>
        /// 文件共享
        /// </summary>
        /// <returns></returns>
        [DisplayName("文件共享")]
        public int? Sharing { get; set; }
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
        /// 审批时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("审批时间")]
        public DateTime? ApproveDate { get; set; }
        /// <summary>
        /// 审批用户主键
        /// </summary>
        /// <returns></returns>
        [DisplayName("审批用户主键")]
        public string ApproveUserId { get; set; }
        /// <summary>
        /// 审批用户
        /// </summary>
        /// <returns></returns>
        [DisplayName("审批用户")]
        public string ApproveUserName { get; set; }
        /// <summary>
        /// 所属项目
        /// </summary>
        /// <returns></returns>
        [DisplayName("所属项目")]
        public string ptid { get; set; }
        /// <summary>
        /// 所属部门
        /// </summary>
        /// <returns></returns>
        [DisplayName("所属部门")]
        public string DepartmentId { get; set; }
        /// <summary>
        /// 所属公司
        /// </summary>
        /// <returns></returns>
        [DisplayName("所属公司")]
        public string CompanyId { get; set; }
        /// <summary>
        /// 文件描述
        /// </summary>
        /// <returns></returns>
        [DisplayName("文件描述")]
        public string FileDetail { get; set; }
        /// <summary>
        /// 组别
        /// </summary>
        /// <returns></returns>
        [DisplayName("组别")]
        public string groups { get; set; }
        /// <summary>
        /// 任务1
        /// </summary>
        /// <returns></returns>
        [DisplayName("任务1")]
        public string task1 { get; set; }
        /// <summary>
        /// 任务2
        /// </summary>
        /// <returns></returns>
        [DisplayName("任务2")]
        public string task2 { get; set; }
        /// <summary>
        /// ip
        /// </summary>
        /// <returns></returns>
        [DisplayName("ip")]
        public string ip { get; set; }
        /// <summary>
        /// 内容简介
        /// </summary>
        /// <returns></returns>
        [DisplayName("内容简介")]
        public string abstracts { get; set; }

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
        }
        #endregion
    }
}