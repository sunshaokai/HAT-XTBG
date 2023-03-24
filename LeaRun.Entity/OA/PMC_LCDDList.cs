using LeaRun.DataAccess.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace LeaRun.Entity.FileModule
{
    [Description("PMC_LCDDList")]
    [PrimaryKey("id")]
    public  class PMC_LCDDList : BaseEntity
    {
        #region 获取/设置 字段值
        /// <summary>
        /// ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("ID")]
        public string Id { get; set; }
        /// <summary>
        /// ghd
        /// </summary>
        /// <returns></returns>
        [DisplayName("ghd")]
        public string ghd { get; set; }
        /// <summary>
        /// cpjm
        /// </summary>
        /// <returns></returns>
        [DisplayName("cpjm")]
        public string cpjm { get; set; }
        /// <summary>
        /// qgbg
        /// </summary>
        /// <returns></returns>
        [DisplayName("qgbg")]
        public string qgbg { get; set; }
        /// <summary>
        /// hsl
        /// </summary>
        /// <returns></returns>
        [DisplayName("hsl")]
        public string hsl { get; set; }
        /// <summary>
        /// gjqgl
        /// </summary>
        /// <returns></returns>
        [DisplayName("gjqgl")]
        public string gjqgl { get; set; }
        /// <summary>
        /// op04lj
        /// </summary>
        /// <returns></returns>
        [DisplayName("op04lj")]
        public string op04lj { get; set; }
        /// <summary>
        /// op04df
        /// </summary>
        /// <returns></returns>
        [DisplayName("op04df")]
        public string op04df { get; set; }
        /// <summary>
        /// sjyqgl
        /// </summary>
        /// <returns></returns>
        [DisplayName("sjyqgl")]
        public string sjyqgl { get; set; }
        /// <summary>
        /// ccl
        /// </summary>
        /// <returns></returns>
        [DisplayName("ccl")]
        public string ccl { get; set; }
        /// <summary>
        /// ych
        /// </summary>
        /// <returns></returns>
        [DisplayName("ych")]
        public string ych { get; set; }
        /// <summary>
        /// op05zz
        /// </summary>
        /// <returns></returns>
        [DisplayName("op05zz")]
        public string op05zz { get; set; }
        /// <summary>
        /// op05df
        /// </summary>
        /// <returns></returns>
        [DisplayName("op05df")]
        public string op05df { get; set; }
        /// <summary>
        /// op05dz
        /// </summary>
        /// <returns></returns>
        [DisplayName("op05dz")]
        public string op05dz { get; set; }
        /// <summary>
        /// op05ts
        /// </summary>
        /// <returns></returns>
        [DisplayName("op05ts")]
        public string op05ts { get; set; }
        /// <summary>
        /// op05ky
        /// </summary>
        /// <returns></returns>
        [DisplayName("op05ky")]
        public string op05ky { get; set; }
        /// <summary>
        /// op05bhg
        /// </summary>
        /// <returns></returns>
        [DisplayName("op05bhg")]
        public string op05bhg { get; set; }
        /// <summary>
        /// op10zz
        /// </summary>
        /// <returns></returns>
        [DisplayName("op10zz")]
        public string op10zz { get; set; }
        /// <summary>
        /// op10df
        /// </summary>
        /// <returns></returns>
        [DisplayName("op10df")]
        public string op10df { get; set; }
        /// <summary>
        /// op10dz
        /// </summary>
        /// <returns></returns>
        [DisplayName("op10dz")]
        public string op10dz { get; set; }
        /// <summary>
        /// op10ts
        /// </summary>
        /// <returns></returns>
        [DisplayName("op10ts")]
        public string op10ts { get; set; }
        /// <summary>
        /// op10ky
        /// </summary>
        /// <returns></returns>
        [DisplayName("op10ky")]
        public string op10ky { get; set; }
        /// <summary>
        /// op10bhg
        /// </summary>
        /// <returns></returns>
        [DisplayName("op10bhg")]
        public string op10bhg { get; set; }
        /// <summary>
        /// op20zz
        /// </summary>
        /// <returns></returns>
        [DisplayName("op20zz")]
        public string op20zz { get; set; }
        /// <summary>
        /// op20df
        /// </summary>
        /// <returns></returns>
        [DisplayName("op20df")]
        public string op20df { get; set; }
        /// <summary>
        /// op20dz
        /// </summary>
        /// <returns></returns>
        [DisplayName("op20dz")]
        public string op20dz { get; set; }
        /// <summary>
        /// op20ts
        /// </summary>
        /// <returns></returns>
        [DisplayName("op20ts")]
        public string op20ts { get; set; }
        /// <summary>
        /// op20ky
        /// </summary>
        /// <returns></returns>
        [DisplayName("op20ky")]
        public string op20ky { get; set; }
        /// <summary>
        /// op20bhg
        /// </summary>
        /// <returns></returns>
        [DisplayName("op20bhg")]
        public string op20bhg { get; set; }
        /// <summary>
        /// op30zz
        /// </summary>
        /// <returns></returns>
        [DisplayName("op30zz")]
        public string op30zz { get; set; }
        /// <summary>
        /// op30df
        /// </summary>
        /// <returns></returns>
        [DisplayName("op30df")]
        public string op30df { get; set; }
        /// <summary>
        /// op30dz
        /// </summary>
        /// <returns></returns>
        [DisplayName("op30dz")]
        public string op30dz { get; set; }
        /// <summary>
        /// op30ts
        /// </summary>
        /// <returns></returns>
        [DisplayName("op30ts")]
        public string op30ts { get; set; }
        /// <summary>
        /// op30ky
        /// </summary>
        /// <returns></returns>
        [DisplayName("op30ky")]
        public string op30ky { get; set; }
        /// <summary>
        /// op30bhg
        /// </summary>
        /// <returns></returns>
        [DisplayName("op30bhg")]
        public string op30bhg { get; set; }
        /// <summary>
        /// op40zz
        /// </summary>
        /// <returns></returns>
        [DisplayName("op40zz")]
        public string op40zz { get; set; }
        /// <summary>
        /// op40df
        /// </summary>
        /// <returns></returns>
        [DisplayName("op40df")]
        public string op40df { get; set; }
        /// <summary>
        /// op40dz
        /// </summary>
        /// <returns></returns>
        [DisplayName("op40dz")]
        public string op40dz { get; set; }
        /// <summary>
        /// op40ts
        /// </summary>
        /// <returns></returns>
        [DisplayName("op40ts")]
        public string op40ts { get; set; }
        /// <summary>
        /// op40ky
        /// </summary>
        /// <returns></returns>
        [DisplayName("op40ky")]
        public string op40ky { get; set; }


        /// <summary>
        /// op40bhg
        /// </summary>
        /// <returns></returns>
        [DisplayName("op40bhg")]
        public string op40bhg { get; set; }
        /// <summary>
        /// op50zz
        /// </summary>
        /// <returns></returns>
        [DisplayName("op50zz")]
        public string op50zz { get; set; }
        /// <summary>
        /// op50df
        /// </summary>
        /// <returns></returns>
        [DisplayName("op50df")]
        public string op50df { get; set; }
        /// <summary>
        /// op50dz
        /// </summary>
        /// <returns></returns>
        [DisplayName("op50dz")]
        public string op50dz { get; set; }
        /// <summary>
        /// op50ts
        /// </summary>
        /// <returns></returns>
        [DisplayName("op50ts")]
        public string op50ts { get; set; }
        /// <summary>
        /// op50ky
        /// </summary>
        /// <returns></returns>
        [DisplayName("op50ky")]
        public string op50ky { get; set; }
        /// <summary>
        /// op50bhg
        /// </summary>
        /// <returns></returns>
        [DisplayName("op50bhg")]
        public string op50bhg { get; set; }
        /// <summary>
        /// time
        /// </summary>
        /// <returns></returns>
        [DisplayName("time")]
        public string time { get; set; }
        /// <summary>
        /// name
        /// </summary>
        /// <returns></returns>
        [DisplayName("name")]
        public string name { get; set; }

        #endregion
    }
}
