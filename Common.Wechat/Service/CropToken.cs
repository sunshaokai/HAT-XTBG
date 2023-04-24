using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using Common.Wechat.Model;
using System.Configuration;
using Common.Util.Web;

namespace Common.Wechat.Service
{
    public class CropToken
    {
        /// <summary>
        /// Access Token,调用接口凭证
        /// </summary>
        public static readonly string AccessToken = GetAccessToken();
        public static readonly string AccessTokenTxl = GetAccessTokenTXL();
        public static readonly string AccessTokenDK = GetAccessTokenDK();
        public static readonly string AccessTokenSYS = GetAccessTokenSYS();
        public static readonly string AccessTokenGDZCSYS = GetAccessTokenGDZCSYS();
        public static readonly string AccessTokenXTXZS = GetAccessTokenXTXZS();



        /// <summary>
        /// 获取token,若token存在则返回当前值,若不存在则调用接口重新获取
        /// </summary>
        /// <returns></returns>
        private static string GetAccessToken()
        {
            if (string.IsNullOrEmpty(AccessToken))
            {
                //从配置文件获取corpid
                string corpid = WechatCommonPara.CorpId;
                //从配置文件获取corpsecret
                string corpsecret = WechatCommonPara.CorpSecret;
                string para = string.Format("corpid={0}&corpsecret={1}", corpid, corpsecret);
                //获取token
                string returnStr = CostomHttpRequest.HttpGet("https://qyapi.weixin.qq.com/cgi-bin/gettoken", para);
                //转换成Object
                CropTokenResult tokenResult = JsonConvert.DeserializeObject<CropTokenResult>(returnStr);
                //取token失败则抛出异常
                if (string.IsNullOrEmpty(tokenResult.access_token))
                {
                    throw new Exception(string.Format("errcode:{0},errmsg:{1}",
                        tokenResult.errcode, tokenResult.errmsg));
                }
                return tokenResult.access_token;
            }
            else
            {
                return AccessToken;
            }
        }

        /// <summary>
        /// 获取通讯录权限
        /// </summary>
        /// <returns></returns>
        private static string GetAccessTokenTXL()
        {
            if (string.IsNullOrEmpty(AccessTokenTxl))
            {
                //从配置文件获取corpid
                string corpid = WechatCommonPara.CorpId;
                //从配置文件获取corpsecret
                string corpsecret = WechatCommonPara.TXLSecret;
                string para = string.Format("corpid={0}&corpsecret={1}", corpid, corpsecret);
                //获取token
                string returnStr = CostomHttpRequest.HttpGet("https://qyapi.weixin.qq.com/cgi-bin/gettoken", para);
                //转换成Object
                CropTokenResult tokenResult = JsonConvert.DeserializeObject<CropTokenResult>(returnStr);
                //取token失败则抛出异常
                if (string.IsNullOrEmpty(tokenResult.access_token))
                {
                    throw new Exception(string.Format("errcode:{0},errmsg:{1}",
                        tokenResult.errcode, tokenResult.errmsg));
                }
                return tokenResult.access_token;
            }
            else
            {
                return AccessTokenTxl;
            }
        }
        /// <summary>
        /// 获取协同小助手权限
        /// </summary>
        /// <returns></returns>
        private static string GetAccessTokenXTXZS()
        {
            if (string.IsNullOrEmpty(AccessTokenXTXZS))
            {
                //从配置文件获取corpid
                string corpid = WechatCommonPara.CorpId;
                //从配置文件获取corpsecret
                string corpsecret = WechatCommonPara.XTXZSSecret;
                string para = string.Format("corpid={0}&corpsecret={1}", corpid, corpsecret);
                //获取token
                string returnStr = CostomHttpRequest.HttpGet("https://qyapi.weixin.qq.com/cgi-bin/gettoken", para);
                //转换成Object
                CropTokenResult tokenResult = JsonConvert.DeserializeObject<CropTokenResult>(returnStr);
                //取token失败则抛出异常
                if (string.IsNullOrEmpty(tokenResult.access_token))
                {
                    throw new Exception(string.Format("errcode:{0},errmsg:{1}",
                        tokenResult.errcode, tokenResult.errmsg));
                }
                return tokenResult.access_token;
            }
            else
            {
                return AccessTokenXTXZS;
            }
        }
        /// <summary>
        /// 获取打卡权限
        /// </summary>
        /// <returns></returns>
        private static string GetAccessTokenDK()
        {
            if (string.IsNullOrEmpty(AccessTokenDK))
            {
                //从配置文件获取corpid
                string corpid = WechatCommonPara.CorpId;
                //从配置文件获取corpsecret
                string corpsecret = WechatCommonPara.DKSecret;
                string para = string.Format("corpid={0}&corpsecret={1}", corpid, corpsecret);
                //获取token
                string returnStr = CostomHttpRequest.HttpGet("https://qyapi.weixin.qq.com/cgi-bin/gettoken", para);
                //转换成Object
                CropTokenResult tokenResult = JsonConvert.DeserializeObject<CropTokenResult>(returnStr);
                //取token失败则抛出异常
                if (string.IsNullOrEmpty(tokenResult.access_token))
                {
                    throw new Exception(string.Format("errcode:{0},errmsg:{1}",
                        tokenResult.errcode, tokenResult.errmsg));
                }
                return tokenResult.access_token;
            }
            else
            {
                return AccessTokenDK;
            }
        }

        /// <summary>
        /// 获取扫一扫权限
        /// </summary>
        /// <returns></returns>
        private static string GetAccessTokenSYS()
        {
            if (string.IsNullOrEmpty(AccessTokenSYS))
            {
                //从配置文件获取corpid
                string corpid = WechatCommonPara.CorpId;
                //从配置文件获取corpsecret
                string corpsecret = WechatCommonPara.SYSSecret;
                string para = string.Format("corpid={0}&corpsecret={1}", corpid, corpsecret);
                //获取token
                string returnStr = CostomHttpRequest.HttpGet("https://qyapi.weixin.qq.com/cgi-bin/gettoken", para);
                //转换成Object
                CropTokenResult tokenResult = JsonConvert.DeserializeObject<CropTokenResult>(returnStr);
                //取token失败则抛出异常
                if (string.IsNullOrEmpty(tokenResult.access_token))
                {
                    //throw new Exception(string.Format("errcode:{0},errmsg:{1}",
                    //    tokenResult.errcode, tokenResult.errmsg));
                }
                return tokenResult.access_token;
            }
            else
            {
                return AccessTokenSYS;
            }
        }

        /// <summary>
        /// 获取扫一扫权限
        /// </summary>
        /// <returns></returns>
        private static string GetAccessTokenGDZCSYS()
        {
            if (string.IsNullOrEmpty(AccessTokenGDZCSYS))
            {
                //从配置文件获取corpid
                string corpid = WechatCommonPara.CorpId;
                //从配置文件获取corpsecret
                string corpsecret = WechatCommonPara.GDZCSYSSecret;
                string para = string.Format("corpid={0}&corpsecret={1}", corpid, corpsecret);
                //获取token
                string returnStr = CostomHttpRequest.HttpGet("https://qyapi.weixin.qq.com/cgi-bin/gettoken", para);
                //转换成Object
                CropTokenResult tokenResult = JsonConvert.DeserializeObject<CropTokenResult>(returnStr);
                //取token失败则抛出异常
                if (string.IsNullOrEmpty(tokenResult.access_token))
                {
                    //throw new Exception(string.Format("errcode:{0},errmsg:{1}",
                    //    tokenResult.errcode, tokenResult.errmsg));
                }
                return tokenResult.access_token;
            }
            else
            {
                return AccessTokenGDZCSYS;
            }
        }
    }
}
