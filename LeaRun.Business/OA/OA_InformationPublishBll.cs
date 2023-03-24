//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2016
// Software Developers @ kyle.sun 2016
//=====================================================================================

using System;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;
using LeaRun.DataAccess;

namespace LeaRun.Business
{
    /// <summary>
    /// OA_InformationPublish[OA_InformationPublish]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2016.03.30 14:31</date>
    /// </author>
    /// </summary>
    public class OA_InformationPublishBll : RepositoryFactory<OA_InformationPublish>
    {
        Sys_SMSBll sys_SMSBll = new Sys_SMSBll();
        public int SaveInformationAndFile(string KeyValue, OA_InformationPublish oa_InformationPublish, List<OA_InformationAccessory> AccessoryList)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            try
            {
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    oa_InformationPublish.Modify(KeyValue);
                    database.Update(oa_InformationPublish, isOpenTrans);
                    database.Delete<OA_InformationAccessory>("InformationID", KeyValue, isOpenTrans);
                }
                else
                {
                    oa_InformationPublish.Create();
                    database.Insert(oa_InformationPublish, isOpenTrans);
                }

                foreach (OA_InformationAccessory informationaccessory in AccessoryList)
                {
                    informationaccessory.Create();
                    informationaccessory.InformationID = oa_InformationPublish.InformationID;
                    informationaccessory.FileType = informationaccessory.FileName.Substring(informationaccessory.FileName.IndexOf("."));
                    database.Insert(informationaccessory, isOpenTrans);
                }
                database.Commit();
                //给所有人发送通知公告
                //List<Base_User> bu = DataFactory.Database().FindList<Base_User>();
                //for (int i = 0; i < bu.Count; i++)
                //{
                //    int successCount = sys_SMSBll.InsertSysMessage(ManageProvider.Provider.Current().Account, bu[i].Account, "最新公告", ManageProvider.Provider.Current().DepartmentName+"部门的"+ ManageProvider.Provider.Current().UserName+ "在"+ oa_InformationPublish.CreateDate + "时间发起了"+ oa_InformationPublish.Subject + "的通知公告！", "Self");

                //}

                return 1;
            }
            catch
            {
                database.Rollback();
                return -1;
            }
        }

        public int SaveInformationAndFilePublish(string KeyValue, OA_InformationPublish oa_InformationPublish, List<OA_InformationAddressee> AddresseeList, List<OA_InformationAccessory> AccessoryList, ref string informationId)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            try
            {
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    oa_InformationPublish.Modify(KeyValue);
                    database.Update(oa_InformationPublish, isOpenTrans);
                    database.Delete<OA_InformationAddressee>("InformationID", KeyValue, isOpenTrans);
                    database.Delete<OA_InformationAccessory>("InformationID", KeyValue, isOpenTrans);
                }
                else
                {
                    oa_InformationPublish.Create();
                    informationId = oa_InformationPublish.InformationID;
                    database.Insert(oa_InformationPublish, isOpenTrans);
                }
                foreach (OA_InformationAddressee informationaddressee in AddresseeList)
                {
                    informationaddressee.Create();
                    informationaddressee.InformationAddresseeId = CommonHelper.GetGuid;
                    informationaddressee.InformationId = oa_InformationPublish.InformationID;
                    informationaddressee.AddresseeIdState = 0;
                    database.Insert(informationaddressee, isOpenTrans);
                }
                foreach (OA_InformationAccessory informationaccessory in AccessoryList)
                {
                    informationaccessory.Create();
                    informationaccessory.InformationID = oa_InformationPublish.InformationID;
                    informationaccessory.FileType = informationaccessory.FileName.Substring(informationaccessory.FileName.IndexOf("."));
                    database.Insert(informationaccessory, isOpenTrans);
                }
                database.Commit();
                return 1;
            }
            catch
            {
                database.Rollback();
                return -1;
            }
        }

        public List<OA_InformationAccessory> InformationAccessoryList(string InformationID)
        {
            return DataFactory.Database().FindList<OA_InformationAccessory>("InformationID", InformationID);
        }
        public List<OA_InformationAddressee> InformationAddresseeList(string InformationID)
        {
            return DataFactory.Database().FindList<OA_InformationAddressee>("InformationID", InformationID);
        }
        public DataTable GetPageList(string keyword, string newsType, string StartTime, string EndTime, string SelType, ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select a.*,b.FullName as PublishDepartmentName from OA_InformationPublish as a left join Base_Department as b on b.DepartmentId=a.PublishDepartmentId
 where NewsType='" + newsType + "' ");
            if (!string.IsNullOrEmpty(StartTime) && StartTime != "")
            {
                strSql.Append(@" AND a.PublishDate>= '" + StartTime + "'");
            }
            if (!string.IsNullOrEmpty(EndTime) && EndTime != " 23:59:59")
            {
                strSql.Append(@" AND a.PublishDate<= '" + EndTime + "'");
            }
            if (!string.IsNullOrEmpty(keyword))
            {
                strSql.Append(@" AND ( b.FullName like '%" + keyword + "%' or a.Subject like '%" + keyword + "%' or a.Content like '%" + keyword + "%' or  a.Publisher like '%" + keyword + "%') ");
            }
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }

        /// <summary>
        /// 获取公司网站数据
        /// </summary>
        /// <param name="keyword"></param>
        /// <param name="Category"></param>
        /// <param name="StartTime"></param>
        /// <param name="EndTime"></param>
        /// <param name="SelType"></param>
        /// <param name="jqgridparam"></param>
        /// <returns></returns>
        public DataTable GetPageListCompany(string keyword, string Category, string StartTime, string EndTime)
        {
            //string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select a.*,b.FullName as PublishDepartmentName from OA_InformationPublish as a left join Base_Department as b on b.DepartmentId=a.PublishDepartmentId
 where 1=1 and Category in (select a.Code from Base_DataDictionaryDetail a left join Base_DataDictionary b
on a.DataDictionaryId = b.DataDictionaryId
where b.Code='公司简介')");
            if (!string.IsNullOrEmpty(StartTime) && StartTime != "")
            {
                strSql.Append(@" AND a.PublishDate>= '" + StartTime + "'");
            }
            if (!string.IsNullOrEmpty(EndTime) && EndTime != " 23:59:59")
            {
                strSql.Append(@" AND a.PublishDate<= '" + EndTime + "'");
            }
            if (!string.IsNullOrEmpty(Category))
            {
                strSql.Append(@" AND Category='" + Category + "'");
            }
            if (!string.IsNullOrEmpty(keyword))
            {
                strSql.Append(@" AND ( b.FullName like '%" + keyword + "%' or a.Subject like '%" + keyword + "%' or a.Content like '%" + keyword + "%' or  a.Publisher like '%" + keyword + "%') ");
            }
            return Repository().FindTableBySql(strSql.ToString());
        }
        /// <summary>
        /// 获取公司网站数据
        /// </summary>
        /// <param name="keyword"></param>
        /// <param name="Category"></param>
        /// <param name="StartTime"></param>
        /// <param name="EndTime"></param>
        /// <param name="SelType"></param>
        /// <param name="jqgridparam"></param>
        /// <returns></returns>
        public DataTable GetPageListNews(string keyword, string Category, string StartTime, string EndTime)
        {
            //string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select a.*,b.FullName as PublishDepartmentName from OA_InformationPublish as a left join Base_Department as b on b.DepartmentId=a.PublishDepartmentId
 where 1=1 and Category in (select a.Code from Base_DataDictionaryDetail a left join Base_DataDictionary b
on a.DataDictionaryId = b.DataDictionaryId
where b.Code='新闻分类')");
            if (!string.IsNullOrEmpty(StartTime) && StartTime != "")
            {
                strSql.Append(@" AND a.PublishDate>= '" + StartTime + "'");
            }
            if (!string.IsNullOrEmpty(EndTime) && EndTime != " 23:59:59")
            {
                strSql.Append(@" AND a.PublishDate<= '" + EndTime + "'");
            }
            if (!string.IsNullOrEmpty(Category))
            {
                strSql.Append(@" AND Category='" + Category + "'");
            }
            if (!string.IsNullOrEmpty(keyword))
            {
                strSql.Append(@" AND ( b.FullName like '%" + keyword + "%' or a.Subject like '%" + keyword + "%' or a.Content like '%" + keyword + "%' or  a.Publisher like '%" + keyword + "%') ");
            }
            strSql.Append(@" order by createdate desc");
            return Repository().FindTableBySql(strSql.ToString());
        }
        /// <summary>
        /// 获取公司网站数据
        /// </summary>
        /// <param name="keyword"></param>
        /// <param name="Category"></param>
        /// <param name="StartTime"></param>
        /// <param name="EndTime"></param>
        /// <param name="SelType"></param>
        /// <param name="jqgridparam"></param>
        /// <returns></returns>
        public DataTable GetPageListJob(string keyword, string Category, string StartTime, string EndTime)
        {
            //string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select a.*,b.FullName as PublishDepartmentName from OA_InformationPublish as a left join Base_Department as b on b.DepartmentId=a.PublishDepartmentId
 where 1=1 and Category in (select a.Code from Base_DataDictionaryDetail a left join Base_DataDictionary b
on a.DataDictionaryId = b.DataDictionaryId
where b.Code='招聘类别')");
            if (!string.IsNullOrEmpty(StartTime) && StartTime != "")
            {
                strSql.Append(@" AND a.PublishDate>= '" + StartTime + "'");
            }
            if (!string.IsNullOrEmpty(EndTime) && EndTime != " 23:59:59")
            {
                strSql.Append(@" AND a.PublishDate<= '" + EndTime + "'");
            }
            if (!string.IsNullOrEmpty(Category))
            {
                strSql.Append(@" AND Category='" + Category + "'");
            }
            if (!string.IsNullOrEmpty(keyword))
            {
                strSql.Append(@" AND ( b.FullName like '%" + keyword + "%' or a.Subject like '%" + keyword + "%' or a.Content like '%" + keyword + "%' or  a.Publisher like '%" + keyword + "%') ");
            }
            return Repository().FindTableBySql(strSql.ToString());
        }
        /// <summary>
        /// 获取公司网站数据
        /// </summary>
        /// <param name="keyword"></param>
        /// <param name="Category"></param>
        /// <param name="StartTime"></param>
        /// <param name="EndTime"></param>
        /// <param name="SelType"></param>
        /// <param name="jqgridparam"></param>
        /// <returns></returns>
        public DataTable GetPageListProducts(string keyword, string Category, string StartTime, string EndTime)
        {
            //string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select a.*,b.FullName as PublishDepartmentName from OA_InformationPublish as a left join Base_Department as b on b.DepartmentId=a.PublishDepartmentId
 where 1=1 and Category in (select a.Code from Base_DataDictionaryDetail a left join Base_DataDictionary b
on a.DataDictionaryId = b.DataDictionaryId
where b.Code='公司网站产品分类')");
            if (!string.IsNullOrEmpty(StartTime) && StartTime != "")
            {
                strSql.Append(@" AND a.PublishDate>= '" + StartTime + "'");
            }
            if (!string.IsNullOrEmpty(EndTime) && EndTime != " 23:59:59")
            {
                strSql.Append(@" AND a.PublishDate<= '" + EndTime + "'");
            }
            if (!string.IsNullOrEmpty(Category))
            {
                strSql.Append(@" AND Category='" + Category + "'");
            }
            if (!string.IsNullOrEmpty(keyword))
            {
                strSql.Append(@" AND ( b.FullName like '%" + keyword + "%' or a.Subject like '%" + keyword + "%' or a.Content like '%" + keyword + "%' or  a.Publisher like '%" + keyword + "%') ");
            }
            return Repository().FindTableBySql(strSql.ToString());
        }

        /// <summary>
        /// 获取产品数据，包含附件中的图片地址
        /// </summary>
        /// <param name="Category"></param>
        /// <param name="jqgridparam"></param>
        /// <returns></returns>
        public DataTable GetCategoryProduct(string Category)
        {
            //string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            strSql.Append(@"select a.*,b.FullName as PublishDepartmentName,PicPath=isnull((select top 1 FilePath from OA_InformationAccessory where InformationID=a.InformationID order by CreateDate desc),'~/Resource/Document/InformationPublish/20170828/gy.jpg') from OA_InformationPublish as a left join Base_Department as b on b.DepartmentId=a.PublishDepartmentId
 where 1=1  and Category in (select a.Code from Base_DataDictionaryDetail a left join Base_DataDictionary b
on a.DataDictionaryId = b.DataDictionaryId
where b.Code='公司网站产品分类')");
           
            if (!string.IsNullOrEmpty(Category))
            {
                strSql.Append(@" AND Category='" + Category + "'");
            }
           
            return Repository().FindTableBySql(strSql.ToString());
        }
        #region  通知
        public DataTable GetPageListPubish(string keyword, string category, string StartTime, string EndTime, ref JqGridParam jqgridparam)
        {
            //string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select * from OA_InformationPublish where Category='" + category + "' and PublishDate>='" + StartTime + "' and PublishDate<='" + EndTime + "'");

            if (!string.IsNullOrEmpty(keyword))
            {
                strSql.Append(@" AND ( PublishDepartment like '%" + keyword + "%' or Subject like '%" + keyword + "%' or Content like '%" + keyword + "%' or  Publisher like '%" + keyword + "%') ");
            }
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
        #endregion

    }
}