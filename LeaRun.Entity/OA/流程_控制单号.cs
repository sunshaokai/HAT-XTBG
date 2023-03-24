using LeaRun.DataAccess.Attributes;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;

namespace LeaRun.Entity.OA
{
    /// <summary>
    /// PMC_WIP进出登记记录[销假流程]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2017.09.01 14:23</date>
    /// </author>
    /// </summary>
    [Description("流程_控制单号")]
    [PrimaryKey("控制单号ID")]
    public class 流程_控制单号 : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// 控制单号ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("控制单号ID")]
        public string 控制单号ID { get; set; }

        /// <summary>
        /// 控制单号
        /// </summary>
        /// <returns></returns>
        [DisplayName("控制单号")]
        public string 控制单号 { get; set; }

        /// <summary>
        /// 发货单号
        /// </summary>
        /// <returns></returns>
        [DisplayName("发货单号")]
        public string 发货单号 { get; set; }

        /// <summary>
        /// 形式发票号
        /// </summary>
        /// <returns></returns>
        [DisplayName("形式发票号")]
        public string 形式发票号 { get; set; }

        /// <summary>
        /// 箱单号
        /// </summary>
        /// <returns></returns>
        [DisplayName("箱单号")]
        public string 箱单号 { get; set; }


        /// <summary>
        /// 物流号
        /// </summary>
        /// <returns></returns>
        [DisplayName("物流号")]
        public string 物流号 { get; set; }

        /// <summary>
        /// WIP流水号
        /// </summary>
        /// <returns></returns>
        [DisplayName("WIP流水号")]
        public string WIP流水号 { get; set; }


        /// <summary>
        /// 创建时间
        /// </summary>
        /// <returns></returns>
        [DisplayName("创建时间")]
        public DateTime? 创建时间 { get; set; }

        #endregion

        #region 扩展操作
        /// <summary>
        /// 新增调用
        /// </summary>
        public override void Create()
        {
            this.控制单号ID = CommonHelper.GetGuid;
            this.创建时间 = DateTime.Now;
            this.控制单号 = Create控制单号();

        }
        /// <summary>
        /// 编辑调用
        /// </summary>
        /// <param name="KeyValue"></param>
        public override void Modify(string KeyValue)
        {
            this.控制单号ID = KeyValue;
        }

        public string Create控制单号()
        {
            string mmSQL = "SELECT * FROM 流程_控制单号 where  CONVERT(date,创建时间) = '" + DateTime.Now.ToShortDateString()+"' order by 创建时间 desc";
            DataTable mmDT = DataFactory.Database().FindTableBySql(mmSQL);
            if (!DataHelper.IsExistRows(mmDT))
            {
                return "K" + DateTime.Now.ToString("yyyyMMdd") + "001";
            }
            else
            {
                string mm最新控制单号 = mmDT.Rows[0]["控制单号"].ToString();
                string mmNumber = (Convert.ToInt32(mm最新控制单号.Substring(9, 3)) + 1).ToString();
                if (mmNumber.Length == 1)
                {
                    return "K" + DateTime.Now.ToString("yyyyMMdd") + "00" + mmNumber;
                }
                else if (mmNumber.Length == 2)
                {
                    return "K" + DateTime.Now.ToString("yyyyMMdd") + "0" + mmNumber;
                }
                else
                {
                    return "K" + DateTime.Now.ToString("yyyyMMdd") + mmNumber;
                }
            }
        }
        #endregion
    }
}
