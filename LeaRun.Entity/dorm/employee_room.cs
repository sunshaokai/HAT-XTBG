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
    /// employee_room[人员入住表]
    /// </summary>
    [Description("employee_room[人员入住表]")]
    [PrimaryKey("id")]
    public class employee_room : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public int id { get; set; }
       
        public int building_area_id { get; set; }
        public int building_id { get; set; }
        public int floor_id { get; set; }
     
        public string name { get; set; }
        public string IdentityCardNumber { get; set; }

        public string employee_number { get; set; }
   
        public string department_code { get; set; }
      
        public string department_name { get; set; }
        public string position_code { get; set; }
        public string position_name { get; set;}
        public int room_id { get; set; }
        public int work_shift { get; set; }
        public DateTime? check_in_at { get; set; }
        public int gender { get; set; }
        public int status { get; set; }

        public DateTime? handle_at { get; set; }
        public string handle_employee_number { get; set; }
        public string remark { get; set; }
      
        /// <summary>
        /// 创建人
        /// </summary>
        /// <returns></returns>
        [DisplayName("创建人")]
        public string created_by { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("创建时间")]
        public DateTime? created_at { get; set; }
        /// <summary>
        /// 修改人
        /// </summary>
        /// <returns></returns>
        [DisplayName("修改人")]
        public string modify_by { get; set; }
        /// <summary>
        /// 修改时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("修改时间")]
        public DateTime? modify_at { get; set; }
        #endregion

        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            this.created_at = DateTime.Now;
            this.created_by = ManageProvider.Provider.Current().UserId;
        }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public void Modify(int KeyValue)
        {
            this.id = KeyValue;
            this.modify_at = DateTime.Now;
            this.modify_by = ManageProvider.Provider.Current().UserId;
        }
        #endregion
    }
}