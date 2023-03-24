using LeaRun.DataAccess.Attributes;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace LeaRun.Entity.HSE
{
    [Description("RiskAssessment_to[RiskAssessment_to]")]
    [PrimaryKey("id")]
    public class RiskAssessment_to : BaseEntity
    {
        /// <summary>
        /// ID
        /// </summary>
        /// <returns></returns>
        [DisplayName("Id")]
        public string Id { get; set; }
        /// <summary>
        /// mianid
        /// </summary>
        /// <returns></returns>
        [DisplayName("Id")]
        public string manid { get; set; }
        /// <summary>
        /// 描述
        /// </summary>
        /// <returns></returns>
        [DisplayName("Y_MX")]
        public string Y_MX { get; set; }

        /// <summary>
        /// 类别
        /// </summary>
        /// <returns></returns>
        [DisplayName("Y_LB")]
        public string Y_LB { get; set; }

        /// <summary>
        /// 可能导致的事故或疾病
        /// </summary>
        /// <returns></returns>
        [DisplayName("Y_KNJB")]
        public string Y_KNJB { get; set; }

        /// <summary>
        /// 是非判断法:
        /// </summary>
        /// <returns></returns>
        [DisplayName("Y_SFBD")]
        public string Y_SFBD { get; set; }

        /// <summary>
        /// 控制措施:
        /// </summary>
        /// <returns></returns>
        [DisplayName("Y_KZCS")]
        public string Y_KZCS { get; set; }

        /// <summary>
        /// 可能性-L
        /// </summary>
        /// <returns></returns>
        [DisplayName("Y_KNX")]
        public string Y_KNX { get; set; }

        /// <summary>
        /// 频率-E
        /// </summary>
        /// <returns></returns>
        [DisplayName("Y_PL")]
        public string Y_PL { get; set; }

        /// <summary>
        /// 严重程度-C:
        /// </summary>
        /// <returns></returns>
        [DisplayName("Y_YZCD")]
        public string Y_YZCD { get; set; }

        /// <summary>
        /// 风险值:
        /// </summary>
        /// <returns></returns>
        [DisplayName("Y_FXZ")]
        public string Y_FXZ { get; set; }
        /// <summary>
        /// Risk level风险等级:
        /// </summary>
        /// <returns></returns>
        [DisplayName("Y_FXDJ")]
        public string Y_FXDJ { get; set; }
        /// <summary>
        /// 直接财产损失:
        /// </summary>
        /// <returns></returns>
        [DisplayName("Y_ZJCC")]
        public string Y_ZJCC { get; set; }
        /// <summary>
        /// 停产（车间）:
        /// </summary>
        /// <returns></returns>
        [DisplayName("Y_TCCJ")]
        public string Y_TCCJ { get; set; }
    }
}
