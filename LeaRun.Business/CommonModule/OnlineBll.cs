//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2017
// Software Developers @ kyle.sun 2017
//=====================================================================================

using LeaRun.DataAccess;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;

namespace LeaRun.Business
{
    /// <summary>
    /// CHART[CHART]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2017.11.21 12:31</date>
    /// </author>
    /// </summary>
    public class OnlineBll : RepositoryFactory<CHART>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="library"></param>
        /// <param name="table"></param>
        /// <param name="returnField"></param>
        /// <returns></returns>
        public List<DataTable> FindRoleField(string library, string table, List<string> returnField)
        {
            StringBuilder sb = new StringBuilder();
            //sb.Append(@"select DataDictionaryDetailId,FullName from Base_DataDictionaryDetail where DataDictionaryId='0092ae9c-6e51-48a3-9597-d8c5430e2b23'");
            sb.Append(@"select id as DataDictionaryDetailId,zj+' '+zw as FullName from OA_ZWDJ");
            DataTable dt1 = DataFactory.Database().FindTableBySql(sb.ToString());
            StringBuilder str = new StringBuilder();
            str.Append(@"select DepartmentId,fullname from Base_Department");
            DataTable dt3= DataFactory.Database().FindTableBySql(str.ToString());
            sb.Clear();
            sb.Append(@"select  ");
            foreach (var i in returnField)
            {
                sb.Append(i + ",");
            }
            String s = sb.ToString();
            if (s.Length > 0)
            {
                s = s.Substring(0, s.Length - 1);
                sb.Clear();
                sb.Append(s);
            }
            sb.Append(@" from " + table + "");
            sb.Replace("\"","'");
            DataTable dt2 = DataFactory.DatabaseMore(library).FindTableBySql(sb.ToString());
            List<DataTable> list = new List<DataTable>(); list.Add(dt1); list.Add(dt2);list.Add(dt3);
            return list;
        }
        /// <summary>
        /// 保存所选组合
        /// </summary>
        /// <param name="showData">类型</param>
        /// <param name="listData">数据ID搭配</param>
        /// <returns></returns>
        public int SaveGroup(string showData, List<string> listData, string library)
        {
            int count = 0;
            StringBuilder sb = new StringBuilder();
            if ("职位".Equals(showData))
            {
                foreach (var i in listData)
                {
                    sb.Append(@"insert into RoleRelation values ('" + i.Split(new char[] { ',' })[0] + "','" + i.Split(new char[] { ',' })[1] + "','职位','"+library+"')");
                    int k = DataFactory.Database().ExecuteBySql(sb);
                    sb.Clear();
                    count = count + k;
                }
                return count;
            }
            return 0;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="type">类型</param>
        /// <param name="library">库</param>
        /// <param name="table">表</param>
        /// <param name="correspondingTable">对应表</param>
        /// <returns></returns>
        public DataTable FindFieldValue(string type,string correspondingTable)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(@"select mainRoleID,childRoleID from RoleRelation where type='"+type+"' and system='"+correspondingTable+"'");
            DataTable dt=DataFactory.Database().FindTableBySql(sb.ToString());
            return dt;
        }
        public int DelAll(string type, string correspondingTable)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(@"delete RoleRelation where type='"+type+ "' and system='" + correspondingTable + "'");
            int i=DataFactory.Database().ExecuteBySql(sb);
            if (i > 0)
            {
                return i;
            }
            else
            {
                return i;
            }
        }
        public int DelData(string mID, string cID) {
            StringBuilder sb = new StringBuilder();
            sb.Append(@"delete RoleRelation where mainRoleID='"+mID+ "' and childRoleID='"+cID+"'");
            int row=DataFactory.Database().ExecuteBySql(sb);
            return row;
        }
    }
}