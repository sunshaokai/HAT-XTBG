//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2016
// Software Developers @ kyle.sun 2016
//=====================================================================================

using LeaRun.DataAccess;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;

namespace LeaRun.Business
{
    /// <summary>
    /// employee_room[楼层]
    /// </summary>
    public class employee_roomBll : RepositoryFactory<employee_room>
    {
        public int Insert(employee_room entity, string userid)
        {
            StringBuilder sql = new StringBuilder();
            Base_User user = DataFactory.Database().FindEntity<Base_User>("userid",userid);
            entity.department_name = "德龙集团-溧阳区域-" + user.DepartmentName;
            entity.position_name = user.PostName;
            room r = DataFactory.Database("Dorm_SqlServer").FindEntityBySql<room>("select * from room where id="+entity.room_id);
            
            floor f = DataFactory.Database("Dorm_SqlServer").FindEntityBySql<floor>("select * from floor where id="+r.floor_id);
            building b = DataFactory.Database("Dorm_SqlServer").FindEntityBySql<building>("select * from building where id=" + f.building_id);
            entity.building_id = b.id;
            entity.building_area_id = b.building_area_id;
            entity.floor_id = f.id;
            entity.IdentityCardNumber = user.IdentityCardNumber;
            entity.employee_number = user.Code;
            entity.work_shift = 1;
            entity.status= 1;
            //entity.check_in_at = DateTime.Now;
            entity.name = user.RealName;
            entity.gender = user.Gender == "男" ? 1 : 0;
            
            sql.Append("insert into employee_room values('" + entity.building_area_id + "','" + entity.building_id + "','" + entity.floor_id + "','" + entity.name + "','" + entity.employee_number + "','" + entity.IdentityCardNumber + "','" + entity.department_code + "','"+entity.department_name + "','"+entity.position_code + "','"+entity.position_name + "','"+entity.room_id + "','" + entity.work_shift + "','" + entity.check_in_at + "','" + entity.gender + "','" + entity.status + "','" + entity.handle_at + "','" + entity.handle_employee_number + "','"+entity.remark + "','"+entity.created_by + "','"+entity.created_at + "','"+entity.modify_by + "','"+entity.modify_at + "')");
            int isOk = DataFactory.Database("Dorm_SqlServer").ExecuteBySql(sql);
            List<employee_room> li = DataFactory.Database("Dorm_SqlServer").FindListBySql<employee_room>("select * from employee_room where status=1 and room_id=" + r.id);
            DataFactory.Database("Dorm_SqlServer").ExecuteBySql(new StringBuilder("update room set used=" + li.Count + " where id=" + r.id));
            return isOk;
        }

        /// <summary>
        /// 获取用户列表（用于住宿）
        /// </summary>
        /// <param name="keyword">模块查询</param>
        /// <param name="jqgridparam">分页条件</param>
        /// <returns></returns>
        public DataTable GetZSListDorm(string keyword,  ref LeaRun.DataAccess.JqGridParamDataAccess jqgridparam)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select e.id,a.name as qyname,b.name as ldname,c.name as lcname,d.name as rname,d.catalog,e.name,e.employee_number,u.Mobile,e.department_name,e.position_name,e.gender,e.check_in_at,e.handle_at,e.created_at,e.remark,e.status from building_area a
right join building b on a.id=b.building_area_id
right join floor c on b.id=c.building_id
right join room d on c.id=d.floor_id
right join employee_room e on d.id=e.room_id
left join DLManage.dbo.base_user u on e.employee_number=u.Code");
            if (!string.IsNullOrEmpty(keyword))
            {
                strSql.Append(@" AND (a.name LIKE @keyword
                                    OR b.name LIKE @keyword
                                    OR e.name LIKE @keyword
                                    OR e.position_name LIKE @keyword)");
                parameter.Add(DbFactory.CreateDbParameter("@keyword", '%' + keyword + '%'));
            }

            return DataFactory.Database("Dorm_SqlServer").FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }

        /// <summary>
        /// 获取提醒数据
        /// </summary>
        /// <param name="keyword">模块查询</param>
        /// <param name="jqgridparam">分页条件</param>
        /// <returns></returns>
        public DataTable GetTXListDorm(string keyword, string id, ref LeaRun.DataAccess.JqGridParamDataAccess jqgridparam)
        {
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"SELECT * FROM SYS_SMS WHERE 1=1 ");
            if (id == "1")
            {
                strSql.Append(@" AND emailcatalog='员工离职提醒' ");
            }
            else if (id == "2")
            {
                strSql.Append(@" AND emailcatalog='员工异动提醒' ");
            }
            if (!string.IsNullOrEmpty(keyword))
            {
                strSql.Append(@" AND (EmailCatalog LIKE @keyword
                                    OR EmailDoc LIKE @keyword)");
                parameter.Add(DbFactory.CreateDbParameter("@keyword", '%' + keyword + '%'));
            }
            return DataFactory.Database("Dorm_SqlServer").FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
    }
}