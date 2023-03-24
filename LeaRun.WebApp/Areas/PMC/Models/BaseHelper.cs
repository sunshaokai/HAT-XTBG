namespace LeaRun.WebApp.Areas.PMC.Models
{
    /// <summary>
    /// 辅助基类
    /// </summary>
    public class BaseHelper
    {
        #region 属性

        /// <summary>
        /// AppId
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// ApiKey
        /// </summary>
        public string ApiKey { get; set; }

        /// <summary>
        /// SecretKey
        /// </summary>
        public string SecretKey { get; set; }

        #endregion

        #region 构造函数

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="apiKey">apiKey</param>
        /// <param name="secretKey">secretKey</param>
        /// <param name="timeOut">timeOut</param>
        /// <param name="appId">appId</param>
        public BaseHelper(string apiKey, string secretKey, int timeOut, string appId = "")
        {
            AppId = appId;
            ApiKey = apiKey;
            SecretKey = secretKey;
        }

        #endregion
    }
}
