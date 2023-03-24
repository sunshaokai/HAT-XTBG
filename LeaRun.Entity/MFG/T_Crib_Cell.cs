using LeaRun.DataAccess.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LeaRun.Entity.MFG
{
    /// <summary>
    /// 库位表
    /// </summary>
    public class T_Crib_Cell : BaseEntity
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
        /// 库位编码
        /// </summary>
        public string CellCode
        {
            get;
            set;
        }
        /// <summary>
        /// 库位名称
        /// </summary>
        public string CellDescription
        {
            get;
            set;
        }
        /// <summary>
        /// 描述
        /// </summary>
        public string CellName
        {
            get;
            set;
        }
        /// <summary>
        /// 料号
        /// </summary>
        public string CellFormat
        {
            get;
            set;
        }
        /// <summary>
        /// 料号规格
        /// </summary>
        public string FormatSpecification
        {
            get;
            set;
        }
        /// <summary>
        /// 库存
        /// </summary>
        public int? TotalCount
        {
            get;
            set;
        }
        /// <summary>
        /// 计量单位
        /// </summary>
        public string Unit
        {
            get;
            set;
        }
        /// <summary>
        /// 启用状态
        /// </summary>
        public string UsedState
        {
            get;
            set;
        }

        /// <summary>
        /// 备注
        /// </summary>
        public string Comments
        {
            get;
            set;
        }

    }
}
