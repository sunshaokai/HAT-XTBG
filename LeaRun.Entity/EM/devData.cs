//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2016
// Software Developers @ kyle.sun 2016
//=====================================================================================

using LeaRun.DataAccess.Attributes;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace LeaRun.Entity
{
    public class devData
    {
        /// <summary>
        /// 
        /// </summary>
        public string sbbh { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string blbh { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string ts { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public DateTime rq { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string zxygdnz { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string fxygdnz { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string zxygzzdxl { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string fxygzzdxl { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string zxygdnf { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string zxygdnp { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string zxygdng { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string fxygdnf { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string fxygdnp { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string fxygdng { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string zhwg1zdn { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string zhwg2zdn { get; set; }
        public string ssygzgl { get; set; }
    }

    public class devDataQF
    {
        public string startTime { get; set; }
        public string endTime { get; set; }
        public string nowValue { get; set; }
    }

    public class devDataList
    {
        public List<devData> rows { get; set; }
        public List<devDataQF> rowsLine { get; set; }

    }
}