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
    /// room[Â¥²ã]
    /// </summary>
    public class roomBll : RepositoryFactory<room>
    {
        public int Insert(room entity)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("insert into room values('" + entity.name+ "','" + entity.catalog+ "','" + entity.capacity+ "','" + entity.used+ "','" + entity.floor_id+ "','" + entity.created_by+"','"+entity.created_at+"','"+entity.modify_by+"','"+entity.modify_at+"','')");
            return DataFactory.Database("Dorm_SqlServer").ExecuteBySql(sql);
        }
    }
}