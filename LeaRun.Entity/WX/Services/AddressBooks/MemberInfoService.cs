using Common.Wechat.Service;
using LeaRun.Entity.WX.Models;
using LeaRun.Utilities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;

/// <summary>
/// 通讯录管理
/// </summary>
namespace LeaRun.Entity.WX.Services.AddressBooks
{
    /// <summary>
    /// 成员管理
    /// </summary>
    public class MemberInfoService
    {
        public int? CreateMember(MemberInfo model, out string msg)
        {
            if (string.IsNullOrEmpty(model.userid) || string.IsNullOrEmpty(model.name))
            {
                msg = "userid和name不能为空";
                return null;
            }
            //设置传参类型为字节数组
            byte[] data = Encoding.UTF8.GetBytes(JsonHelper.ToJson(model));
            //获取access_Token
            string access_Token = CropToken.AccessTokenTxl;
            //设置请求地址
            string url = "https://qyapi.weixin.qq.com/cgi-bin/user/create?access_token=" + access_Token;
            //构建完整的http请求
            HttpWebRequest request = WebRequest.Create(url) as HttpWebRequest;
            CookieContainer cookieContainer = new CookieContainer();
            request.CookieContainer = cookieContainer;
            request.AllowAutoRedirect = true;
            request.Method = "POST";
            request.ContentType = "application/x-www-form-urlencoded";
            request.ContentLength = data.Length;
            Stream stream = request.GetRequestStream();//写入请求参数
            stream.Write(data, 0, data.Length);
            stream.Close();
            HttpWebResponse response = request.GetResponse() as HttpWebResponse;
            stream = response.GetResponseStream();//读取响应数据
            StreamReader streamReader = new StreamReader(stream, Encoding.UTF8);
            string responseDocument = streamReader.ReadToEnd();
            ExecuteNonQueryResponse nonQueryResponse = JsonConvert.DeserializeObject<ExecuteNonQueryResponse>(responseDocument);
            msg = nonQueryResponse.errmsg;
            return nonQueryResponse.errcode;//返回响应结果
        }


        public int? UpdateMember(MemberInfo model, out string msg)
        {
            if (string.IsNullOrEmpty(model.userid))
            {
                msg = "userid不能为空";
                return null;
            }
            byte[] data = Encoding.UTF8.GetBytes(JsonHelper.ToJson(model));
            string access_Token = CropToken.AccessTokenTxl;
            string url = "https://qyapi.weixin.qq.com/cgi-bin/user/update?access_token=" + access_Token;
            HttpWebRequest request = WebRequest.Create(url) as HttpWebRequest;
            request.CookieContainer = new CookieContainer();
            request.AllowAutoRedirect = true;
            request.Method = "POST";
            request.ContentType = "application/x-www-form-urlencoded";
            request.ContentLength = data.Length;
            Stream stream = request.GetRequestStream();
            stream.Write(data, 0, data.Length);
            stream.Close();
            HttpWebResponse response = request.GetResponse() as HttpWebResponse;
            stream = response.GetResponseStream();
            StreamReader streamReader = new StreamReader(stream, Encoding.UTF8);
            string responseDocument = streamReader.ReadToEnd();
            ExecuteNonQueryResponse nonQueryResponse = JsonConvert.DeserializeObject<ExecuteNonQueryResponse>(responseDocument);
            msg = nonQueryResponse.errmsg;
            return nonQueryResponse.errcode;

        }

        public int? DeleteMember(MemberInfo model, out string msg)
        {
            if (string.IsNullOrEmpty(model.userid))
            {
                msg = "userid不能为空";
                return null;
            }
            string access_token = CropToken.AccessTokenTxl;
            string url = "https://qyapi.weixin.qq.com/cgi-bin/user/delete?access_token="+access_token+"&userid="+model.userid;
            HttpWebRequest request = WebRequest.Create(url) as HttpWebRequest;
            request.CookieContainer = new CookieContainer();
            request.AllowAutoRedirect = true;
            request.Method = "GET";
            request.ContentType = "text/html";
            request.Headers.Add("charset", "utf-8");
            HttpWebResponse response = request.GetResponse() as HttpWebResponse;
            Stream stream = response.GetResponseStream();
            StreamReader streamReader = new StreamReader(stream, Encoding.UTF8);
            string responseDocument = streamReader.ReadToEnd();
            ExecuteNonQueryResponse nonQueryResponse = JsonConvert.DeserializeObject<ExecuteNonQueryResponse>(responseDocument);
            msg = nonQueryResponse.errmsg;
            return nonQueryResponse.errcode;
        }
    }
}
