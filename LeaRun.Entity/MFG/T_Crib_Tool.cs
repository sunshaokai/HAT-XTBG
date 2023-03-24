using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LeaRun.Entity.MFG
{
    /// <summary>
    /// 夹具表
    /// </summary>
    public class T_Crib_Tool
    {
        /// <summary>
        /// 主键
        /// </summary>
        public string ID
        {
            get;
            set;
        }
        /// <summary>
        /// 设备编码
        /// </summary>
        public string ToolCode
        {
            get;
            set;
        }
        /// <summary>
        /// 所属库位
        /// </summary>
        public string CellId
        {
            get;
            set;
        }
        
        /// <summary>
        /// PR号
        /// </summary>
        public string PRnumber
        {
            get;
            set;
        }
        /// <summary>
        /// 供应商名称
        /// </summary>
        public string Suppname
        {
            get;
            set;
        }
        /// <summary>
        /// 理论寿命(件)
        /// </summary>
        public virtual int? TheoryTime
        {
            get;
            set;
        }
        /// <summary>
        /// 标准状态(是否为标准件)
        /// </summary>
        public virtual string StandardState
        {
            get;
            set;
        }
        /// <summary>
        /// 单价
        /// </summary>
        public virtual decimal? Price
        {
            get;
            set;
        }
        /// <summary>
        /// 货币类型
        /// </summary>
        public virtual string CurrencyType
        {
            get;
            set;
        }
        /// <summary>
        /// 采购原因
        /// </summary>
        public virtual string PurchaseReason
        {
            get;
            set;
        }
        /// <summary>
        /// 供应商名称
        /// </summary>
        public virtual string toolDetail_tool
        {
            get;
            set;
        }
        
       
        
        
        /// <summary>
        /// 备注
        /// </summary>
        public virtual string Comments
        {
            get;
            set;
        }

        
        
        /// <summary>
        /// 使用总件数
        /// </summary>
        public virtual string SySm
        {
            get;
            set;
        }
        
       
    }
}
