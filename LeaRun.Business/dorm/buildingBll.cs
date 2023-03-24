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
    /// building[ÇøÓò±í]
    /// </summary>
    public class buildingBll : RepositoryFactory<building>
    {
        public int Insert(building entity)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("insert into building values('" + entity.name+ "','" + entity.building_area_id+ "','" + entity.created_by+"','"+entity.created_at+"','"+entity.modify_by+"','"+entity.modify_at+"')");
            return DataFactory.Database("Dorm_SqlServer").ExecuteBySql(sql);
        }
    }
}