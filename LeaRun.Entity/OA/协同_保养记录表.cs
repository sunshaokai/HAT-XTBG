
using LeaRun.DataAccess.Attributes;
using LeaRun.Utilities;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace LeaRun.Entity
{
    [Description("协同_保养记录表[协同_保养记录表]")]
    [PrimaryKey("id")]
    public class 协同_保养记录表 : BaseEntity
    {
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        public string bid { get; set; }
        public string 登记时间 { get; set; }
        public string 保养时间 { get; set; }
        public string 经理审核 { get; set; }
        public string 参与人员 { get; set; }
        public string 保养级别 { get; set; }
        public string 检查主轴润滑油液位补充添加1 { get; set; }
        public string 检查切削液传感器1 { get; set; }
        public string 检查切削液传感器2 { get; set; }
        public string 检查润滑脂是否添加1 { get; set; }
        public string 检查润滑管道是否有裂纹1 { get; set; }
        public string 检查润滑管道接头是否漏油1 { get; set; }
        public string 空气滤芯清理1 { get; set; }
        public string 检查空气接头1 { get; set; }
        public string 检查空气管道1 { get; set; }
        public string 排屑器清理1 { get; set; }
        public string 过滤网清理1 { get; set; }
        public string 冷却液更换1 { get; set; }
        public string 检查水箱滤纸情况手动排屑1 { get; set; }
        public string 检查过滤纸是否更换1 { get; set; }
        public string 检查电器元器件是否老化1 { get; set; }
        public string 清理电气箱1 { get; set; }
        public string 操作台清洁1 { get; set; }
        public string 主轴清洁1 { get; set; }
        public string 床身清洁1 { get; set; }
        public string 检查电气箱是否有异常声音1 { get; set; }
        public string 检查排屑器运转是否正常1 { get; set; }
        public string 检查主轴传感器1 { get; set; }
        public string 检查主轴润滑油液位补充添加2 { get; set; }
        public string 检查润滑脂是否添加2 { get; set; }
        public string 检查润滑管道是否有裂纹2 { get; set; }

        public string 检查润滑管道接头是否漏油2 { get; set; }
        public string 空气滤芯清理2 { get; set; }
        public string 检查空气接头2 { get; set; }
        public string 检查空气管道2 { get; set; }
        public string 排屑器清理2 { get; set; }
        public string 过滤网清理2 { get; set; }
        public string 冷却液更换2 { get; set; }
        public string 检查水箱滤纸情况手动排屑2 { get; set; }
        public string 检查过滤纸是否更换2 { get; set; }
        public string 检查电器元器件是否老化2 { get; set; }
        public string 清理电气箱2 { get; set; }
        public string 操作台清洁2 { get; set; }
        public string 主轴清洁2 { get; set; }
        public string 床身清洁2 { get; set; }
        public string 检查电气箱是否有异常声音2 { get; set; }
        public string 检查排屑器运转是否正常2 { get; set; }
        public string 检查主轴传感器2 { get; set; }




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
    }

}
