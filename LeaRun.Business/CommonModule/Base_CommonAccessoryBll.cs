//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2016
// Software Developers @ kyle.sun 2016
//=====================================================================================

using LeaRun.DataAccess;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Collections;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;

namespace LeaRun.Business
{
    /// <summary>
    /// Base_CommonAccessory[Base_CommonAccessory]
    /// </summary>
    public class Base_CommonAccessoryBll : RepositoryFactory<Base_CommonAccessory>
    {
        public void SaveAccessoryCommon(string KeyValue, List<Base_CommonAccessory> AccessoryList)

        {
            try
            {
                IDatabase database = DataFactory.Database();
                DbTransaction isOpenTrans = database.BeginTrans();
                database.Delete<Base_CommonAccessory>("CommonId", KeyValue, isOpenTrans);
                foreach (Base_CommonAccessory commonaccessory in AccessoryList)
                {
                    if (commonaccessory.FileName != null)
                    {
                        commonaccessory.Create();
                        commonaccessory.CommonId = KeyValue;
                        commonaccessory.FileType = commonaccessory.FileName.Substring(commonaccessory.FileName.IndexOf("."));
                        database.Insert(commonaccessory, isOpenTrans);
                        database.Commit();
                    }
                   
                }
                database.Commit();
            }
            catch (System.Exception ex)
            {

                throw ex;
            }
           
        }

        /// <summary>
        /// 根据现有的数据重新创建附件保存，区别于编辑页面保存
        /// </summary>
        /// <param name="KeyValue"></param>
        /// <param name="AccessoryList"></param>
        public void SaveAccessoryCommonEntity(string KeyValue, List<Base_CommonAccessory> AccessoryList)
        {
            IDatabase database = DataFactory.Database();
            DbTransaction isOpenTrans = database.BeginTrans();
            database.Delete<Base_CommonAccessory>("CommonId", KeyValue, isOpenTrans);
            foreach (Base_CommonAccessory commonaccessory in AccessoryList)
            {
                commonaccessory.Create();
                commonaccessory.CommonId = KeyValue;
                commonaccessory.FileType = commonaccessory.FileName.Substring(commonaccessory.FileName.IndexOf("."));
                database.Insert(commonaccessory, isOpenTrans);
            }
            database.Commit();
        }

        /// <summary>
        /// 附件列表
        /// </summary>
        /// <param name="CommonId">附件主键</param>
        /// <returns></returns>
        public List<Base_CommonAccessory> CommonAccessoryList(string CommonId)
        {
            return DataFactory.Database().FindList<Base_CommonAccessory>("CommonId", CommonId);
        }
    }
}