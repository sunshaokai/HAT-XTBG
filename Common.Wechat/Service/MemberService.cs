using Common.Wechat.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;

namespace Common.Wechat.Service
{
    /// <summary>
    /// 企业微信成员管理
    /// </summary>
    public class MemberService
    {
        /// <summary>
        /// 同步本地库中用户到企业微信中的成员列表
        /// </summary>
        /// <param name="baseUsers">本地库中所有正式与试用期的员工</param>
        public void NonAsyncUser(List<BaseUser> baseUsers)
        {
            object outObj = null;//用于接受数组中当前对象
            Member member = new Member();

            object[] baseArray = baseUsers.ToArray();
            List<Member> wechatList = GetUserList();//企业微信成员列表
            foreach (Member item in wechatList)
            {
                outObj = null;
                bool? result = baseArray.ContiansObj(item, out outObj);
                if (result == null)
                {
                    DeleteUser(item);//本地库中没有该用户 则删除企业微信中该成员
                }
                if (result == false)
                {
                    UpdateUser(item.MemberEqualsOn(outObj) as Member); //企业微信中与本地库中信息不一致的则修改该成员
                }
            }


            object[] memberArray = wechatList.ToArray();
            foreach (BaseUser item in baseUsers)
            {
                outObj = null;
                bool? result = memberArray.ContiansObj(item, out outObj);
                if (result == null)
                {
                    CreateUser(member.MemberEqualsOn(item) as Member);//企业微信中没有该成员则添加该成员
                }
            }
        }

        /// <summary>
        /// 获取所有人员
        /// </summary>
        /// <returns></returns>
        public List<Member> GetUserList()
        {
            string access_token = WechatBase.token_member;
            string url = string.Format("https://qyapi.weixin.qq.com/cgi-bin/user/list?access_token={0}&department_id=1&fetch_child=1", access_token);
            string returnStr = WeChatHelper.HttpGet(url);
            MemberList userList = JsonConvert.DeserializeObject<MemberList>(returnStr);
            if (!WechatBase.CheckErrCode(userList.errcode))
            {
                return null;
            }
            return userList.userlist;
        }

        /// <summary>
        /// 添加成员
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public bool CreateUser(Member entity)
        {
            string access_token = WechatBase.token_member;
            entity.department = new int[] { 1 };
            string para = JsonConvert.SerializeObject(entity);
            string url = string.Format("https://qyapi.weixin.qq.com/cgi-bin/user/create?access_token={0}", access_token);
            string returnStr = WeChatHelper.HttpPost(url, para);
            ErrorCode errorCode = JsonConvert.DeserializeObject<ErrorCode>(returnStr);
            return WechatBase.CheckErrCode(errorCode);
        }

        
        /// <summary>
        /// 删除成员
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public bool DeleteUser(Member entity)
        {
            string access_token = WechatBase.token_member;
            string url = string.Format("https://qyapi.weixin.qq.com/cgi-bin/user/delete?access_token={0}&userid={1}", access_token, entity.userid);
            string returnStr = WeChatHelper.HttpGet(url);
            ErrorCode errorCode = JsonConvert.DeserializeObject<ErrorCode>(returnStr);
            return WechatBase.CheckErrCode(errorCode);
        }

        /// <summary>
        /// 修改成员
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public bool UpdateUser(Member entity)
        {
            string access_token = WechatBase.token_member;
            string para = JsonConvert.SerializeObject(entity);
            string url = string.Format("https://qyapi.weixin.qq.com/cgi-bin/user/update?access_token={0}", access_token);
            string returnStr = WeChatHelper.HttpPost(url, para);
            ErrorCode errorCode = JsonConvert.DeserializeObject<ErrorCode>(returnStr);
            return WechatBase.CheckErrCode(errorCode);
        }

        public List<Department> GetDepartmentList()
        {
            string access_token = WechatBase.token_member;
            string url = string.Format(@"https://qyapi.weixin.qq.com/cgi-bin/department/list?access_token={0}", access_token);
            string returnStr = WeChatHelper.HttpGet(url);
            DepartmentList departmentList = JsonConvert.DeserializeObject<DepartmentList>(returnStr);
            if (!WechatBase.CheckErrCode(departmentList.errcode))
            {
                return null;
            }
            return departmentList.department;
        }
    }
}
