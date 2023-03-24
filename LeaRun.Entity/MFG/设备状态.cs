using LeaRun.DataAccess.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using LeaRun.Utilities;
using System.Data;

namespace LeaRun.Entity.MFG
{

    [Description("MFG[设备状态]")]
    [PrimaryKey("id")]
    public class 设备状态 : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// 设备名称
        /// </summary>
        /// <returns></returns>
        [DisplayName("设备名称")]
        public string 设备名称 { get; set; }
        /// <summary>
        /// 设备编码
        /// </summary>
        /// <returns></returns>
        [DisplayName("设备编码")]
        public string 设备编码 { get; set; }
        /// <summary>
        /// x
        /// </summary>
        /// <returns></returns>
        [DisplayName("XPoint")]
        public string XPoint { get; set; }


        /// <summary>
        /// y
        /// </summary>
        /// <returns></returns>
        [DisplayName("YPoint")]
        public string YPoint { get; set; }





        /// <summary>
        /// y
        /// </summary>
        /// <returns></returns>
        [DisplayName("PTsize")]
        public string PTsize { get; set; }




        /// <summary>
        /// y
        /// </summary>
        /// <returns></returns>
        [DisplayName("PTColor")]
        public string PTColor { get; set; }



        /// <summary>
        /// 添加日期
        /// </summary>
        /// <returns></returns>
        [DisplayName("添加日期")]
        public DateTime? 添加日期 { get; set; }






        #endregion

        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
           
            this.添加日期 = DateTime.Now;
            //this.CreateUserId = ManageProvider.Provider.Current().UserId;
            //this.CreateUserName = ManageProvider.Provider.Current().UserName;
        }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {
            this.id = KeyValue;
            this.添加日期 = DateTime.Now;
            //this.ModifyUserId = ManageProvider.Provider.Current().UserId;
            //this.ModifyUserName = ManageProvider.Provider.Current().UserName;
        }

     
        #endregion
    }
}
