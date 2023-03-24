using System;
using System.Collections.Generic;
using System.IO;
using Baidu.Aip.Ocr;
using System.Text;
using System.Net;
using System.Web;
using System.Net.Http;

namespace LeaRun.WebApp.Areas.PMC.Models
{
    /// <summary>
    /// 百度人工智能Helper
    /// </summary>
    public partial class BaiduAi : BaseHelper
    {
        #region 属性

        /// <summary>
        /// ocr文字
        /// </summary>
        private Ocr Ocr { get; }

        #endregion

        #region 构造函数

        /// <summary>
        /// 初始化构造函数
        /// </summary>
        public BaiduAi(string apiKey, string secretKey, int timeOut) : base(apiKey, secretKey, timeOut)
        {
            Ocr = new Ocr(apiKey, SecretKey) { Timeout = timeOut };
        }

        #endregion

        #region 物理图片

        /// <summary>
        /// 物理图片
        /// </summary>
        public string GeneralBasic(string filePath)
        {
            var image = File.ReadAllBytes(filePath);
            // 调用通用文字, 图片参数为本地图片，可能会抛出网络等异常，请使用try/catch捕获
            var result = Ocr.GeneralBasic(image);
            Console.WriteLine(result);
            // 如果有可选参数
            var options = new Dictionary<string, object>
            {
                {"language_type", "CHN_ENG"},
                {"detect_direction", "true"},
                {"detect_language", "true"},
                {"probability", "true"}
            };
            // 带参数调用通用文字, 图片参数为本地图片
            result = Ocr.GeneralBasic(image, options);
            return result.ToString();
        }

        /// <summary>
        /// 高精度
        /// </summary>
        public string AccurateBasic(string filePath)
        {
            var image = File.ReadAllBytes(filePath);
            // 调用通用文字（高精度），可能会抛出网络等异常，请使用try/catch捕获
            //var result = Ocr.AccurateBasic(image);
            //Console.WriteLine(result);
            // 如果有可选参数
            var options = new Dictionary<string, object>
            {
                {"detect_direction", "true"},
                {"probability", "true"}
            };
            // 带参数调用通用文字（高精度）
            var result = Ocr.AccurateBasic(image, options);
            return result.ToString();
        }
        public string CustomDemo(string filePath)
        {
            var image = File.ReadAllBytes(filePath);
            var templateSign = "922bef9479723daea1960ec42c40a8d6";

            // 调用自定义模板文字识别，可能会抛出网络等异常，请使用try/catch捕获
            var result = Ocr.Custom(image, templateSign);
            return result.ToString();
        }

        public string CustomDemo2(string filePath)
        {
            var image = File.ReadAllBytes(filePath);
            var templateSign = "eb0df4fe1fddd098963e865e9a19c0b2";

            // 调用自定义模板文字识别，可能会抛出网络等异常，请使用try/catch捕获
            var result = Ocr.Custom(image, templateSign);
            return result.ToString();
        }
        public string CustomDemo3(string filePath)
        {
            var image = File.ReadAllBytes(filePath);
            var templateSign = "cbee62941e376773e277e80b86f6208e";

            // 调用自定义模板文字识别，可能会抛出网络等异常，请使用try/catch捕获
            var result = Ocr.Custom(image, templateSign);
            return result.ToString();
        }
        public string CustomDemo4(string filePath)
        {
            var image = File.ReadAllBytes(filePath);
            var templateSign = "f503b268dd48e6645fe70a3876a2228c";

            // 调用自定义模板文字识别，可能会抛出网络等异常，请使用try/catch捕获
            var result = Ocr.Custom(image, templateSign);
            return result.ToString();
        }
        public string CustomDemo5(string filePath)
        {
            var image = File.ReadAllBytes(filePath);
            var templateSign = "45471f3dadea4917d890548709d15b04";

            // 调用自定义模板文字识别，可能会抛出网络等异常，请使用try/catch捕获
            var result = Ocr.Custom(image, templateSign);
            return result.ToString();
        }
        #endregion

        #region 网络图片

        /// <summary>
        /// 网络图片
        /// </summary>
        public string GeneralBasicUrl(Ocr ocr, string imgUrl)
        {
            //var url = "https//www.x.com/sample.jpg";
            // 调用通用文字, 图片参数为远程url图片，可能会抛出网络等异常，请使用try/catch捕获
            var result = ocr.GeneralBasicUrl(imgUrl);
            Console.WriteLine(result);
            // 如果有可选参数
            var options = new Dictionary<string, object>
            {
                {"language_type", "CHN_ENG"},
                {"detect_direction", "true"},
                {"detect_language", "true"},
                {"probability", "true"}
            };
            // 带参数调用通用文字, 图片参数为远程url图片
            result = ocr.GeneralBasicUrl(imgUrl, options);
            return result.ToString();
        }

        #endregion

        #region 通用图片（包含文字位置）

        /// <summary>
        /// 通用图片（包含文字位置）
        /// </summary>
        public string General(string filePath)
        {
            var image = File.ReadAllBytes(filePath);
            // 调用通用文字（含位置信息）, 图片参数为本地图片，可能会抛出网络等异常，请使用try/catch捕获
            var result = Ocr.General(image);
            Console.WriteLine(result);
            // 如果有可选参数
            var options = new Dictionary<string, object>
            {
                {"recognize_granularity", "big"},
                {"language_type", "CHN_ENG"},
                {"detect_direction", "true"},
                {"detect_language", "true"},
                {"vertexes_location", "true"},
                {"probability", "true"}
            };
            // 带参数调用通用文字（含位置信息）, 图片参数为本地图片
            result = Ocr.General(image, options);
            return result.ToString();
        }

        /// <summary>
        /// 通用图片（包含文字位置）
        /// </summary>
        public string GeneralUrl(string imgUrl)
        {
            // 调用通用文字（含位置信息）, 图片参数为远程url图片，可能会抛出网络等异常，请使用try/catch捕获
            var result = Ocr.GeneralUrl(imgUrl);
            Console.WriteLine(result);
            // 如果有可选参数
            var options = new Dictionary<string, object>
            {
                {"recognize_granularity", "big"},
                {"language_type", "CHN_ENG"},
                {"detect_direction", "true"},
                {"detect_language", "true"},
                {"vertexes_location", "true"},
                {"probability", "true"}
            };
            // 带参数调用通用文字（含位置信息）, 图片参数为远程url图片
            result = Ocr.GeneralUrl(imgUrl, options);
            return result.ToString();
        }

        /// <summary>
        /// 高精度通用图片（包含文字位置）
        /// </summary>
        public string Accurate(string filePath)
        {
            var image = File.ReadAllBytes(filePath);
            // 调用通用文字（含位置高精度），可能会抛出网络等异常，请使用try/catch捕获
            var result = Ocr.Accurate(image);
            Console.WriteLine(result);
            // 如果有可选参数
            var options = new Dictionary<string, object>
            {
                {"recognize_granularity", "big"},
                {"detect_direction", "true"},
                {"vertexes_location", "true"},
                {"probability", "true"}
            };
            // 带参数调用通用文字（含位置高精度）
            result = Ocr.Accurate(image, options);
            return result.ToString();
        }

        #endregion

        #region 通用文字（含生僻字）

        /// <summary>
        /// 通用文字（含生僻字）
        /// </summary>
        public string GeneralEnhanced(string filePath)
        {
            var image = File.ReadAllBytes(filePath);
            // 调用通用文字（含生僻字）, 图片参数为本地图片，可能会抛出网络等异常，请使用try/catch捕获
            var result = Ocr.GeneralEnhanced(image);
            Console.WriteLine(result);
            // 如果有可选参数
            var options = new Dictionary<string, object>
            {
                {"language_type", "CHN_ENG"},
                {"detect_direction", "true"},
                {"detect_language", "true"},
                {"probability", "true"}
            };
            // 带参数调用通用文字（含生僻字）, 图片参数为本地图片
            result = Ocr.GeneralEnhanced(image, options);
            return result.ToString();
        }

        /// <summary>
        /// 通用文字（含生僻字）
        /// </summary>
        public string GeneralEnhancedUrl(string imgUrl)
        {
            // 调用通用文字（含生僻字）, 图片参数为远程url图片，可能会抛出网络等异常，请使用try/catch捕获
            var result = Ocr.GeneralEnhancedUrl(imgUrl);
            Console.WriteLine(result);
            // 如果有可选参数
            var options = new Dictionary<string, object>
            {
                {"language_type", "CHN_ENG"},
                {"detect_direction", "true"},
                {"detect_language", "true"},
                {"probability", "true"}
            };
            // 带参数调用通用文字（含生僻字）, 图片参数为远程url图片
            result = Ocr.GeneralEnhancedUrl(imgUrl, options);
            return result.ToString();
        }

        #endregion

        #region 身份证

        /// <summary>
        /// 身份证
        /// </summary>
        public string Idcard(string filePath)
        {
            var image = File.ReadAllBytes(filePath);
            var idCardSide = "back";

            // 调用身份证，可能会抛出网络等异常，请使用try/catch捕获
            var result = Ocr.Idcard(image, idCardSide);
            Console.WriteLine(result);
            // 如果有可选参数
            var options = new Dictionary<string, object>
            {
                {"detect_direction", "true"},
                {"detect_risk", "false"}
            };
            // 带参数调用身份证
            result = Ocr.Idcard(image, idCardSide, options);
            return result.ToString();
        }

        #endregion

        #region 银行卡

        /// <summary>
        /// 银行卡
        /// </summary>
        public string Bankcard(string filePath)
        {
            var image = File.ReadAllBytes(filePath);
            // 调用银行卡，可能会抛出网络等异常，请使用try/catch捕获
            var result = Ocr.Bankcard(image);
            return result.ToString();
        }

        #endregion

        #region 驾驶证

        /// <summary>
        /// 驾驶证
        /// </summary>
        public string DrivingLicense(string filePath)
        {
            var image = File.ReadAllBytes(filePath);
            // 调用驾驶证，可能会抛出网络等异常，请使用try/catch捕获
            var result = Ocr.DrivingLicense(image);
            Console.WriteLine(result);
            // 如果有可选参数
            var options = new Dictionary<string, object>
            {
                {"detect_direction", "true"}
            };
            // 带参数调用驾驶证
            result = Ocr.DrivingLicense(image, options);
            return result.ToString();
        }

        #endregion

        #region 行驶证

        /// <summary>
        /// 行驶证
        /// </summary>
        public string VehicleLicense(string filePath)
        {
            var image = File.ReadAllBytes(filePath);
            // 调用行驶证，可能会抛出网络等异常，请使用try/catch捕获
            var result = Ocr.VehicleLicense(image);
            Console.WriteLine(result);
            // 如果有可选参数
            var options = new Dictionary<string, object>
            {
                {"detect_direction", "true"},
                {"accuracy", "normal"}
            };
            // 带参数调用行驶证
            result = Ocr.VehicleLicense(image, options);
            return result.ToString();
        }

        #endregion

        #region 车牌

        /// <summary>
        /// 车牌
        /// </summary>
        public string LicensePlate(string filePath)
        {
            var image = File.ReadAllBytes(filePath);
            // 调用车牌，可能会抛出网络等异常，请使用try/catch捕获
            var result = Ocr.LicensePlate(image);
            Console.WriteLine(result);
            // 如果有可选参数
            var options = new Dictionary<string, object>
            {
                {"multi_detect", "true"}
            };
            // 带参数调用车牌
            result = Ocr.LicensePlate(image, options);
            return result.ToString();
        }

        #endregion

        #region 营业执照

        public string BusinessLicense(string filePath)
        {
            var image = File.ReadAllBytes(filePath);
            // 调用营业执照，可能会抛出网络等异常，请使用try/catch捕获
            var result = Ocr.BusinessLicense(image);
            return result.ToString();
        }

        #endregion

        #region 通用票据

        /// <summary>
        /// 通用票据
        /// </summary>
        public string Receipt(string filePath)
        {
            var image = File.ReadAllBytes(filePath);
            // 调用通用票据识别，可能会抛出网络等异常，请使用try/catch捕获
            var result = Ocr.Receipt(image);
            Console.WriteLine(result);
            // 如果有可选参数
            var options = new Dictionary<string, object>
            {
                {"recognize_granularity", "big"},
                {"probability", "true"},
                {"accuracy", "normal"},
                {"detect_direction", "true"}
            };
            // 带参数调用通用票据识别
            result = Ocr.Receipt(image, options);
            return result.ToString();
        }
        // 增值税发票识别
        public  string vatInvoice(string path)
        {
            string token = getAccessToken();
            string host = "https://aip.baidubce.com/rest/2.0/ocr/v1/vat_invoice?access_token=" + token;
            Encoding encoding = Encoding.Default;
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(host);
            request.Method = "post";
            request.KeepAlive = true;
            // 图片的base64编码
            string base64 = getFileBase64(path);
            String str = "image=" + HttpUtility.UrlEncode(base64);
            byte[] buffer = encoding.GetBytes(str);
            request.ContentLength = buffer.Length;
            request.GetRequestStream().Write(buffer, 0, buffer.Length);
            HttpWebResponse response = (HttpWebResponse)request.GetResponse();
            StreamReader reader = new StreamReader(response.GetResponseStream(), Encoding.Default);
            string result = reader.ReadToEnd();
            Console.WriteLine("增值税发票识别:");
            Console.WriteLine(result);
            return result;
        }

        public static String getFileBase64(String fileName)
        {
            FileStream filestream = new FileStream(fileName, FileMode.Open);
            byte[] arr = new byte[filestream.Length];
            filestream.Read(arr, 0, (int)filestream.Length);
            string baser64 = Convert.ToBase64String(arr);
            filestream.Close();
            return baser64;
        }
        #endregion


        // 调用getAccessToken()获取的 access_token建议根据expires_in 时间 设置缓存
        // 百度云中开通对应服务应用的 API Key 建议开通应用的时候多选服务
        private static String clientId = "yaG5pCq2kKtNmV7A0mn0QFAY";
        // 百度云中开通对应服务应用的 Secret Key
        private static String clientSecret = "RcbQLofaroNOnCnMY8ohEHRtTZLP0Ijy";
        public static String getAccessToken()
        {
            String authHost = "https://aip.baidubce.com/oauth/2.0/token";
            HttpClient client = new HttpClient();
            List<KeyValuePair<String, String>> paraList = new List<KeyValuePair<string, string>>();
            paraList.Add(new KeyValuePair<string, string>("grant_type", "client_credentials"));
            paraList.Add(new KeyValuePair<string, string>("client_id", clientId));
            paraList.Add(new KeyValuePair<string, string>("client_secret", clientSecret));

            HttpResponseMessage response = client.PostAsync(authHost, new FormUrlEncodedContent(paraList)).Result;
            String result = response.Content.ReadAsStringAsync().Result;
            Console.WriteLine(result);
            return result;
        }
    }
}
