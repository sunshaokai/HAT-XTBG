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
    /// floor[Â¥²ã]
    /// </summary>
    public class floorBll : RepositoryFactory<floor>
    {
        public int Insert(floor entity)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("insert into floor values((select cast((replace(isnull(max(name),0),'Â¥','')+1) as varchar)+'Â¥' from floor where building_id='" + entity.building_id+ "' ),'" + entity.building_id+ "','" + entity.used+ "','" + entity.capacity+ "','" + entity.created_by+"','"+entity.created_at+"','"+entity.modify_by+"','"+entity.modify_at+"')");
            return DataFactory.Database("Dorm_SqlServer").ExecuteBySql(sql);
        }
    }
}