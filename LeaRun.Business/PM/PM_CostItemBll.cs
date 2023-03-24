//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2015
// Software Developers @ kyle.sun 2015
//=====================================================================================

using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace LeaRun.Business
{
    /// <summary>
    /// 项目成本科目设置
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2015.05.08 14:27</date>
    /// </author>
    /// </summary>
    public class PM_CostItemBll : RepositoryFactory<PM_CostItem>
    {
        public bool ImportSave(string citid, string ptid)
        {
            
            return false;
        }
        public List<PM_CostItem> GetList(string id)
        {
            StringBuilder WhereSql = new StringBuilder();
            WhereSql.Append(@"and ptid='" + id + "' ORDER BY orderid ASC");
            return Repository().FindList(WhereSql.ToString());
        }
    
    }
}