//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2016
// Software Developers @ kyle.sun 2016
//=====================================================================================

using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;

namespace LeaRun.Business
{
    /// <summary>
    /// building_area[ÇøÓò±í]
    /// </summary>
    public class building_areaBll : RepositoryFactory<building_area>
    {
        public DataTable GetPageList()
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append(@"select * from building_area");
            return Repository().FindTableBySql(strSql.ToString());
        }

        public int Insert(building_area entity)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("insert into building_area values('"+entity.name+ "','"+entity.created_by+"','"+entity.created_at+"','"+entity.modify_by+"','"+entity.modify_at+"')");
            return DataFactory.Database("Dorm_SqlServer").ExecuteBySql(sql);
        }

     
    }
}