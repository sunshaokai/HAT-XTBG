using LeaRun.DataAccess.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace LeaRun.Entity.HR
{
    /// <summary>
    /// HR_AFPIP[HR_AFPIP]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.07.30 09:27</date>
    /// </author>
    /// </summary>
    [Description("Base_Kaoqingqueren[Base_Kaoqingqueren]")]
    [PrimaryKey("id")]
    public class Base_Kaoqingqueren: BaseEntity
    {
        /// <summary>
        /// id
        /// </summary>
        /// <returns></returns>
        [DisplayName("id")]
        public string id { get; set; }
        /// <summary>
        /// email
        /// </summary>
        /// <returns></returns>
        [DisplayName("email")]
        public string email { get; set; }
        /// <summary>
        /// departmentname
        /// </summary>
        /// <returns></returns>
        [DisplayName("departmentname")]
        public string departmentname { get; set; }
        /// <summary>
        /// realname
        /// </summary>
        /// <returns></returns>
        [DisplayName("realname")]
        public string realname { get; set; }
        /// <summary>
        /// xctype
        /// </summary>
        /// <returns></returns>
        [DisplayName("xctype")]
        public string xctype { get; set; }
        /// <summary>
        /// entrytime
        /// </summary>
        /// <returns></returns>
        [DisplayName("entrytime")]
        public string entrytime { get; set; }
        /// <summary>
        /// jxts
        /// </summary>
        /// <returns></returns>
        [DisplayName("jxts")]
        public string jxts { get; set; }
        /// <summary>
        /// gzts
        /// </summary>
        /// <returns></returns>
        [DisplayName("gzts")]
        public string gzts { get; set; }
        /// <summary>
        /// kcts
        /// </summary>
        /// <returns></returns>
        [DisplayName("kcts")]
        public string kcts { get; set; }
        /// <summary>
        /// sjts
        /// </summary>
        /// <returns></returns>
        [DisplayName("sjts")]
        public string sjts { get; set; }
        /// <summary>
        /// bjts
        /// </summary>
        /// <returns></returns>
        [DisplayName("bjts")]
        public string bjts { get; set; }
        /// <summary>
        /// cbts
        /// </summary>
        /// <returns></returns>
        [DisplayName("cbts")]
        public string cbts { get; set; }
        /// <summary>
        /// positivetime
        /// </summary>
        /// <returns></returns>
        [DisplayName("positivetime")]
        public string positivetime { get; set; }
        /// <summary>
        /// zzts
        /// </summary>
        /// <returns></returns>
        [DisplayName("zzts")]
        public string zzts { get; set; }
        /// <summary>
        /// dylz
        /// </summary>
        /// <returns></returns>
        [DisplayName("dylz")]
        public string dylz { get; set; }
        /// <summary>
        /// rzq
        /// </summary>
        /// <returns></returns>
        [DisplayName("rzq")]
        public string rzq { get; set; }
        /// <summary>
        /// lzh
        /// </summary>
        /// <returns></returns>
        [DisplayName("lzh")]
        public string lzh { get; set; }
        /// <summary>
        /// sjss
        /// </summary>
        /// <returns></returns>
        [DisplayName("sjss")]
        public string sjss { get; set; }
        /// <summary>
        /// bjss
        /// </summary>
        /// <returns></returns>
        [DisplayName("bjss")]
        public string bjss { get; set; }
        /// <summary>
        /// jbss
        /// </summary>
        /// <returns></returns>
        [DisplayName("jbss")]
        public string jbss { get; set; }
        /// <summary>
        /// zbcs
        /// </summary>
        /// <returns></returns>
        [DisplayName("zbcs")]
        public string zbcs { get; set; }
        /// <summary>
        /// wbcs
        /// </summary>
        /// <returns></returns>
        [DisplayName("wbcs")]
        public string wbcs { get; set; }
        /// <summary>
        /// dbbz
        /// </summary>
        /// <returns></returns>
        [DisplayName("dbbz")]
        public string dbbz { get; set; }
        /// <summary>
        /// ps
        /// </summary>
        /// <returns></returns>
        [DisplayName("ps")]
        public string ps { get; set; }
        /// <summary>
        /// zm
        /// </summary>
        /// <returns></returns>
        [DisplayName("zm")]
        public string zm { get; set; }
        /// <summary>
        /// fd
        /// </summary>
        /// <returns></returns>
        [DisplayName("fd")]
        public string fd { get; set; }
        /// <summary>
        /// jj
        /// </summary>
        /// <returns></returns>
        [DisplayName("jj")]
        public string jj { get; set; }
        /// <summary>
        /// identitycardnumber
        /// </summary>
        /// <returns></returns>
        [DisplayName("identitycardnumber")]
        public string identitycardnumber { get; set; }
        /// <summary>
        /// housingfund
        /// </summary>
        /// <returns></returns>
        [DisplayName("housingfund")]
        public string housingfund { get; set; }
        /// <summary>
        /// ownemail
        /// </summary>
        /// <returns></returns>
        [DisplayName("ownemail")]
        public string ownemail { get; set; }
        /// <summary>
        /// bankcard
        /// </summary>
        /// <returns></returns>
        [DisplayName("bankcard")]
        public string bankcard { get; set; }
        /// <summary>
        /// year
        /// </summary>
        /// <returns></returns>
        [DisplayName("year")]
        public string year { get; set; }
        /// <summary>
        /// mouth
        /// </summary>
        /// <returns></returns>
        [DisplayName("mouth")]
        public string mouth { get; set; }

    }
}
