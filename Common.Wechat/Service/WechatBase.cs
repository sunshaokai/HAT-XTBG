using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Common.Wechat.Service
{
    public class WechatBase
    {
        const string corpid = "wwa3834040cbb42f23";
        const string corpsecret_member = "X0urNZXHqtZr3JV0IVvAuAgYTr1abR5TojlpWh23fSg";
        
        /// <summary>
        /// 返回码 等于0或者等于null表示成功
        /// </summary>
        /// <param name="errorCode"></param>
        /// <returns></returns>
        public static bool CheckErrCode(ErrorCode errorCode)
        {
            if (errorCode.errcode != 0 && errorCode.errcode != null)
            {
                return false;        
            }
            return true;
        }

        /// <summary>
        /// 返回码 等于0或者等于null表示成功
        /// </summary>
        /// <param name="errcode"></param>
        /// <returns></returns>
        public static bool CheckErrCode(int? errcode)
        {
            if (errcode != 0 && errcode != null)
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// the token of Member
        /// </summary>
        private static string _token_member = null;
        public static string token_member
        {
            get
            {
                if (string.IsNullOrEmpty(_token_member))
                {
                    string paras = string.Format("corpid={0}&corpsecret={1}", corpid, corpsecret_member);
                    //获取token
                    string returnStr = WeChatHelper.HttpGet("https://qyapi.weixin.qq.com/cgi-bin/gettoken", paras);
                    //转换成Object
                    AccessToken tokenResult = JsonConvert.DeserializeObject<AccessToken>(returnStr);
                    //取token失败则抛出异常
                    if (string.IsNullOrEmpty(tokenResult.access_token))
                    {
                        throw new Exception(string.Format("errcode:{0},errmsg:{1}",
                            tokenResult.errcode, tokenResult.errmsg));
                    }
                    _token_member = tokenResult.access_token;
                }
                return _token_member;
            }
        }
    }
}
