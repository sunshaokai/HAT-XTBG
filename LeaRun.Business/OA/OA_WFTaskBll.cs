using System;
using System.Collections.Generic;
using System.Collections;
using System.Data;
using System.IO;
using System.Text;
using BP.WF;
using BP.DA;
using BP.WF.Template;
using BP.WF.Data;
using BP.Sys;
using LeaRun.Utilities;
using System.Data.Common;
using LeaRun.Repository;

namespace LeaRun.Business.OA
{
    public class OA_WFTaskBll
    {
        
        #region 获取当前操作员的共享工作包括状态和标题
        /// <summary>
        /// 获取车辆申请当前人员待处理的工作
        /// </summary>
        /// <param name="fk_flow">流程编号</param>
        /// <returns>共享工作列表</returns>
        public DataTable DB_GenerEmpWorksOfDataTableCar(string userNo, string fk_flow)
        {
            // 转化成编号.
            fk_flow = BP.WF.Dev2Interface.TurnFlowMarkToFlowNo(fk_flow);

            Paras ps = new Paras();
            string dbstr = BP.Sys.SystemConfig.AppCenterDBVarStr;
            if (BP.WF.Glo.IsEnableTaskPool == true)
                ps.SQL = "SELECT A.*, C.Title AS HYTITLE,B.wfsta FROM WF_EmpWorks A LEFT JOIN ND" + fk_flow + "Rpt B ON A.WorkID = B.OID LEFT JOIN OA_ApplicationCar C ON B.keyvalue=C.AcId WHERE A.FK_Emp=" + dbstr + "FK_Emp AND A.TaskSta=0 AND A.FK_Flow=" + dbstr + "FK_Flow  AND A.WFState!=" + (int)BP.WF.WFState.Batch + " ORDER BY  A.ADT DESC ";
            else
                ps.SQL = "SELECT * FROM WF_EmpWorks WHERE FK_Emp=" + dbstr + "FK_Emp AND FK_Flow=" + dbstr + "FK_Flow  AND WFState!=" + (int)BP.WF.WFState.Batch + " ORDER BY  ADT DESC ";

            ps.Add("FK_Flow", fk_flow);
            ps.Add("FK_Emp", userNo);
            return BP.DA.DBAccess.RunSQLReturnTable(ps);
        }
        /// <summary>
        /// 会议申请
        /// </summary>
        /// <param name="userNo"></param>
        /// <param name="fk_flow"></param>
        /// <returns></returns>
        public DataTable DB_GenerEmpWorksOfDataTableMeet(string userNo, string fk_flow)
        {
            // 转化成编号.
            fk_flow = BP.WF.Dev2Interface.TurnFlowMarkToFlowNo(fk_flow);

            Paras ps = new Paras();
            string dbstr = BP.Sys.SystemConfig.AppCenterDBVarStr;
            if (BP.WF.Glo.IsEnableTaskPool == true)
                ps.SQL = "SELECT A.*, C.MeetingName AS HYTITLE,B.wfsta FROM WF_EmpWorks A LEFT JOIN ND" + fk_flow + "Rpt B ON A.WorkID = B.OID LEFT JOIN OA_MeetingArrange C ON B.keyvalue=C.hyId WHERE A.FK_Emp=" + dbstr + "FK_Emp AND A.TaskSta=0 AND A.FK_Flow=" + dbstr + "FK_Flow  AND A.WFState!=" + (int)BP.WF.WFState.Batch + " ORDER BY  A.ADT DESC ";
            else
                ps.SQL = "SELECT * FROM WF_EmpWorks WHERE FK_Emp=" + dbstr + "FK_Emp AND FK_Flow=" + dbstr + "FK_Flow  AND WFState!=" + (int)BP.WF.WFState.Batch + " ORDER BY  ADT DESC ";

            ps.Add("FK_Flow", fk_flow);
            ps.Add("FK_Emp", userNo);
            return BP.DA.DBAccess.RunSQLReturnTable(ps);
        }
        /// <summary>
        /// 费用申请
        /// </summary>
        /// <param name="userNo"></param>
        /// <param name="fk_flow"></param>
        /// <returns></returns>
        public DataTable DB_GenerEmpWorksOfDataTableCost(string userNo, string fk_flow)
        {
            // 转化成编号.
            fk_flow = BP.WF.Dev2Interface.TurnFlowMarkToFlowNo(fk_flow);

            Paras ps = new Paras();
            string dbstr = BP.Sys.SystemConfig.AppCenterDBVarStr;
            if (BP.WF.Glo.IsEnableTaskPool == true)
                ps.SQL = "SELECT A.*, C.Remark AS HYTITLE,B.wfsta FROM WF_EmpWorks A LEFT JOIN ND" + fk_flow + "Rpt B ON A.WorkID = B.OID LEFT JOIN OA_CostManager C ON B.keyvalue=C.CostId WHERE A.FK_Emp=" + dbstr + "FK_Emp AND A.TaskSta=0 AND A.FK_Flow=" + dbstr + "FK_Flow  AND A.WFState!=" + (int)BP.WF.WFState.Batch + " ORDER BY  A.ADT DESC ";
            else
                ps.SQL = "SELECT * FROM WF_EmpWorks WHERE FK_Emp=" + dbstr + "FK_Emp AND FK_Flow=" + dbstr + "FK_Flow  AND WFState!=" + (int)BP.WF.WFState.Batch + " ORDER BY  ADT DESC ";

            ps.Add("FK_Flow", fk_flow);
            ps.Add("FK_Emp", userNo);
            return BP.DA.DBAccess.RunSQLReturnTable(ps);
        }

        /// <summary>
        /// 资产申请
        /// </summary>
        /// <param name="userNo"></param>
        /// <param name="fk_flow"></param>
        /// <returns></returns>
        public DataTable DB_GenerEmpWorksOfDataTableFix(string userNo, string fk_flow)
        {
            // 转化成编号.
             fk_flow = BP.WF.Dev2Interface.TurnFlowMarkToFlowNo(fk_flow);

            Paras ps = new Paras();
            string dbstr = BP.Sys.SystemConfig.AppCenterDBVarStr;
            if (BP.WF.Glo.IsEnableTaskPool == true)
                ps.SQL = "SELECT A.*, D.FACName AS HYTITLE,B.wfsta FROM WF_EmpWorks A LEFT JOIN ND" + fk_flow + "Rpt B ON A.WorkID = B.OID LEFT JOIN OA_FixedAssetConfirm C ON B.keyvalue=C.FAConfirmId " +
                         "left join OA_FixedAssetCatalog D ON C.MaterialName = D.Id WHERE A.FK_Emp=" + dbstr + "FK_Emp AND A.TaskSta=0 AND A.FK_Flow=" + dbstr + "FK_Flow  AND A.WFState!=" + (int)BP.WF.WFState.Batch + " ORDER BY  A.ADT DESC ";
            else
                ps.SQL = "SELECT * FROM WF_EmpWorks WHERE FK_Emp=" + dbstr + "FK_Emp AND FK_Flow=" + dbstr + "FK_Flow  AND WFState!=" + (int)BP.WF.WFState.Batch + " ORDER BY  ADT DESC ";

            ps.Add("FK_Flow", fk_flow);
            ps.Add("FK_Emp", userNo);
            return BP.DA.DBAccess.RunSQLReturnTable(ps);
        }

        /// <summary>
        /// 办公用品申购
        /// </summary>
        /// <param name="userNo"></param>
        /// <param name="fk_flow"></param>
        /// <returns></returns>
        public DataTable DB_GenerEmpWorksOfDataTableSup(string userNo, string fk_flow)
        {
            // 转化成编号.
             fk_flow = BP.WF.Dev2Interface.TurnFlowMarkToFlowNo(fk_flow);

            Paras ps = new Paras();
            string dbstr = BP.Sys.SystemConfig.AppCenterDBVarStr;
            if (BP.WF.Glo.IsEnableTaskPool == true)
                ps.SQL = "SELECT A.*, C.Commodity AS HYTITLE,B.wfsta FROM WF_EmpWorks A LEFT JOIN ND" + fk_flow + "Rpt B ON A.WorkID = B.OID LEFT JOIN OA_OfficeSupply C ON B.keyvalue=C.OSId " +
                         " WHERE A.FK_Emp=" + dbstr + "FK_Emp AND A.TaskSta=0 AND A.FK_Flow=" + dbstr + "FK_Flow  AND A.WFState!=" + (int)BP.WF.WFState.Batch + " ORDER BY  A.ADT DESC ";
            else
                ps.SQL = "SELECT * FROM WF_EmpWorks WHERE FK_Emp=" + dbstr + "FK_Emp AND FK_Flow=" + dbstr + "FK_Flow  AND WFState!=" + (int)BP.WF.WFState.Batch + " ORDER BY  ADT DESC ";

            ps.Add("FK_Flow", fk_flow);
            ps.Add("FK_Emp", userNo);
            return BP.DA.DBAccess.RunSQLReturnTable(ps);
        }

        /// <summary>
        /// 办公用品领用
        /// </summary>
        /// <param name="userNo"></param>
        /// <param name="fk_flow"></param>
        /// <returns></returns>
        public DataTable DB_GenerEmpWorksOfDataTableCR(string userNo, string fk_flow)
        {
            // 转化成编号.
            fk_flow = BP.WF.Dev2Interface.TurnFlowMarkToFlowNo(fk_flow);

            Paras ps = new Paras();
            string dbstr = BP.Sys.SystemConfig.AppCenterDBVarStr;
            if (BP.WF.Glo.IsEnableTaskPool == true)
                ps.SQL = "SELECT A.*, D.Commodity AS HYTITLE,B.wfsta FROM WF_EmpWorks A LEFT JOIN ND" + fk_flow + "Rpt B ON A.WorkID = B.OID LEFT JOIN OA_CollarRegistration C ON B.keyvalue=C.CRId " +
                         " LEFT JOIN [dbo].[OA_OfficeSupply] D ON C.OSCode = D.OSCode WHERE A.FK_Emp=" + dbstr + "FK_Emp AND A.TaskSta=0 AND A.FK_Flow=" + dbstr + "FK_Flow  AND A.WFState!=" + (int)BP.WF.WFState.Batch + " ORDER BY  A.ADT DESC ";
            else
                ps.SQL = "SELECT * FROM WF_EmpWorks WHERE FK_Emp=" + dbstr + "FK_Emp AND FK_Flow=" + dbstr + "FK_Flow  AND WFState!=" + (int)BP.WF.WFState.Batch + " ORDER BY  ADT DESC ";

            ps.Add("FK_Flow", fk_flow);
            ps.Add("FK_Emp", userNo);
            return BP.DA.DBAccess.RunSQLReturnTable(ps);
        }

        /// <summary>
        /// 办公用品领用
        /// </summary>
        /// <param name="userNo"></param>
        /// <param name="fk_flow"></param>
        /// <returns></returns>
        public DataTable CCFlowCCListData()
        {
            string userId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append(@"select * from wf_cclist where ccto= '" + ManageProvider.Provider.Current().Account + "'  order by rdt desc");
           
            DataTable ListData = DataFactory.Database().FindTableBySql(strSql.ToString());
            return ListData;
        }
        #endregion
    }
}
