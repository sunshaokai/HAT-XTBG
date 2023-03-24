using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;

namespace Common.Wechat.Service
{
    public class WeChatHelper
    {
        public static string HttpGet(string url)
        {
            return HttpGet(url, string.Empty);
        }

        /// <summary>
        /// GET请求，编码格式UTF-8
        /// </summary>
        /// <param name="url">请求地址</param>
        /// <param name="paras">参数字符串</param>
        /// <returns></returns>
        public static string HttpGet(string url, string para)
        {
            //第一步，创建HttpWebRequest对象，由父类WebRequest的Create方法，默认参数为 string类型的URL地址 可以拼接参数
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url + (para == "" ? "" : "?") + para);
            //设置request对象的属性
            request.Method = "GET";
            request.ContentType = "text/html;charset=UTF-8";
            //第二步，获取HttpWebResponse类型对象，根据HttpWebRequest类的GetResponse方法获取
            HttpWebResponse response = (HttpWebResponse)request.GetResponse();
            //获取流对象 因为响应方式通过流的方式并传递响应结果
            Stream responseStream = response.GetResponseStream();
            //获取流读取对象 需要参数 流对象 和 编码方式
            StreamReader streamReader = new StreamReader(responseStream, Encoding.GetEncoding("utf-8"));
            //使用ReadToEnd()方法读取的结果是string类型
            string returnStr = streamReader.ReadToEnd();
            streamReader.Close();//关闭流读取对象
            responseStream.Close();//关闭流对象
            return returnStr;
        }


        public static string HttpPost(string url)
        {
            return HttpPost(url, string.Empty);
        }

        /// <summary>
        /// POST请求，编码格式UTF-8
        /// </summary>
        /// <param name="url">请求地址</param>
        /// <param name="para">携带参数</param>
        /// <returns></returns>
        public static string HttpPost(string url, string para)
        {
            //第一步创建HttpWebRequest对象
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            //设置request属性
            request.Method = "POST";
            request.ContentType = "application/x-www-form-urlencoded";
            byte[] bytes = Encoding.UTF8.GetBytes(para);//参数转换成utf-8格式的二进制数组格式
            request.ContentLength = bytes.Length;
            //写入参数
            Stream requestStream = request.GetRequestStream();//创建流
            requestStream.Write(bytes, 0, bytes.Length);//写入流
            requestStream.Close();//关闭流
            //第二步获取HttpWebResponse对象
            HttpWebResponse response = (HttpWebResponse)request.GetResponse();
            //获取响应流对象
            Stream responseStream = response.GetResponseStream();
            //获取流读取器
            StreamReader streamReader = new StreamReader(responseStream, Encoding.Default);
            string returnStr = streamReader.ReadToEnd();//读取结果string类型结果
            streamReader.Close();//关闭流读取器
            responseStream.Close();//关闭响应流
            return returnStr;
        }
    }
}
