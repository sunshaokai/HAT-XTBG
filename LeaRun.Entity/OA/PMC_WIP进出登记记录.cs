//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2017
// Software Developers @ kyle.sun 2017
//=====================================================================================

using LeaRun.DataAccess.Attributes;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Text;

namespace LeaRun.Entity
{
    /// <summary>
    /// PMC_WIP进出登记记录[销假流程]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2017.09.01 14:23</date>
    /// </author>
    /// </summary>
    [Description("PMC_WIP进出登记记录[销假流程]")]
    [PrimaryKey("登记记录ID")]
    public class PMC_WIP进出登记记录 : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 登记记录ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("登记记录ID")]
        public string 登记记录ID { get; set; }
        /// <summary>
        /// 生产计划ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("生产计划ID")]
        public string 生产计划ID { get; set; }
        /// <summary>
        /// 登记时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("登记时间")]
        public DateTime? 登记时间 { get; set; }
        /// <summary>
        /// 登记类型
        /// </summary>
        /// <returns></returns>
        [DisplayName("登记类型")]
        public string 登记类型 { get; set; }
        /// <summary>
        /// 进出数量
        /// </summary>
        /// <returns></returns>
        [DisplayName("进出数量")]
        public int? 进出数量 { get; set; }

        /// <summary>
        /// 经手人
        /// </summary>
        /// <returns></returns>
        [DisplayName("经手人")]
        public string 经手人 { get; set; }


        /// <summary>
        /// 尾盘
        /// </summary>
        /// <returns></returns>
        [DisplayName("尾盘")]
        public string 尾盘 { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        /// <returns></returns>
        [DisplayName("备注")]
        public string 备注 { get; set; }

        /// <summary>
        /// 是否已生成工序流转卡
        /// </summary>
        /// <returns></returns>
        [DisplayName("是否已生成工序流转卡")]
        public bool? 是否已生成工序流转卡 { get; set; }


        // <summary>
        /// WIP流水号
        /// </summary>
        /// <returns></returns>
        [DisplayName("WIP流水号")]
        public string WIP流水号 { get; set; }

        // <summary>
        /// 物料类型
        /// </summary>
        /// <returns></returns>
        [DisplayName("物料类型")]
        public string 物料类型 { get; set; }
        // <summary>
        /// 库位类型
        /// </summary>
        /// <returns></returns>
        [DisplayName("库位类型")]
        public string 库位类型 { get; set; }
        // <summary>
        /// 设备编号
        /// </summary>
        /// <returns></returns>
        [DisplayName("设备编号")]
        public string 设备编号 { get; set; }
        // <summary>
        /// 控制单号
        /// </summary>
        /// <returns></returns>
        [DisplayName("控制单号")]
        public string 控制单号 { get; set; }
        // <summary>
        /// 班次
        /// </summary>
        /// <returns></returns>
        [DisplayName("班次")]
        public string 班次 { get; set; }


        // <summary>
        /// 批次号
        /// </summary>
        /// <returns></returns>
        [DisplayName("批次号")]
        public string 批次号 { get; set; }


        // <summary>
        /// 颜色
        /// </summary>
        /// <returns></returns>
        [DisplayName("颜色")]
        public string 颜色 { get; set; }

        
        // <summary>
        /// 开始
        /// </summary>
        /// <returns></returns>
        [DisplayName("开始")]
        public string 开始 { get; set; }
        
        // <summary>
        /// 暂停
        /// </summary>
        /// <returns></returns>
        [DisplayName("暂停")]
        public string 暂停 { get; set; }

        // <summary>
        /// CreateDate
        /// </summary>
        /// <returns></returns>
        [DisplayName("CreateDate")]
        public string CreateDate { get; set; }
        // <summary>
        /// CreateUserName
        /// </summary>
        /// <returns></returns>
        [DisplayName("CreateUserName")]
        public string CreateUserName { get; set; }
        // <summary>
        /// ModifyDate
        /// </summary>
        /// <returns></returns>
        [DisplayName("ModifyDate")]
        public string ModifyDate { get; set; }
        // <summary>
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
            this.登记记录ID = CommonHelper.GetGuid;
            this.登记时间 = DateTime.Now;
            this.WIP流水号 = CraetMoveWaterNumber();
        }

        /// <summary>
        /// 创建WIP流水号
        /// </summary>
        public string CraetMoveWaterNumber()
        {
            string mmSQL = @"SELECT * FROM PMC_WIP进出登记记录 WHERE CONVERT(DATE,登记时间) = '" + DateTime.Now.ToShortDateString() + "' AND WIP流水号 IS NOT NULL  and WIP流水号 <>'' and WIP流水号<>'&nbsp;' ORDER BY 登记时间 DESC ";
            DataTable mmDT = DataFactory.Database().FindTableBySql(mmSQL);
            if (!DataHelper.IsExistRows(mmDT))
            {
                return "WIP" + DateTime.Now.ToString("yyyyMMdd") + "001";
            }
            else
            {
                string mm最新流水号 = mmDT.Rows[0]["WIP流水号"].ToString();
                if (mm最新流水号 != "")
                {
                    string mmNumber = (Convert.ToInt32(mm最新流水号.Substring(11, 3)) + 1).ToString();
                    if (mmNumber.Length == 1)
                    {
                        return "WIP" + DateTime.Now.ToString("yyyyMMdd") + "00" + mmNumber;
                    }
                    else if (mmNumber.Length == 2)
                    {
                        return "WIP" + DateTime.Now.ToString("yyyyMMdd") + "0" + mmNumber;
                    }
                    else
                    {
                        return "WIP" + DateTime.Now.ToString("yyyyMMdd") + mmNumber;
                    }
                }
                else
                {
                    return "WIP" + DateTime.Now.ToString("yyyyMMdd") +"001";
                }
            }
        }

        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {
            this.登记记录ID = KeyValue;
        }
        #endregion
    }
}