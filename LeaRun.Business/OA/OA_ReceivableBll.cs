//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2018
// Software Developers @ kyle.sun 2018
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
using System.Text;


namespace LeaRun.Business
{
    /// <summary>
    /// OA_ProjectReport[OA_ProjectReport]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2018.10.09 09:31</date>
    /// </author>
    /// </summary>
    public class OA_ReceivableBll : RepositoryFactory<Base_Saler>
    {
        public DataTable GetPageList(string KeyValue, string Salesid, ref JqGridParam jqgridparam)
        {
            StringBuilder sdrt = new StringBuilder();
            sdrt.Append(@"select * from OA_DRBthree where 1=1");
            DataTable Dlist = DataFactory.Database().FindTableBySql(sdrt.ToString());
            if (DataHelper.IsExistRows(Dlist))
            {
                for (int i = 0; i < Dlist.Rows.Count; i++)
                {
                    StringBuilder sdrone = new StringBuilder();
                    sdrone.AppendFormat(@"select * from OA_Arrearstime where bgdh = '{0}' and fstate <> '2'and fstate <> '1'", Dlist.Rows[i]["bgdh"]);
                    DataTable one = DataFactory.Database().FindTableBySql(sdrone.ToString());
                    if (DataHelper.IsExistRows(one))
                    {
                        StringBuilder sdre = new StringBuilder();
                        StringBuilder sdrT = new StringBuilder();
                        sdre.AppendFormat(@"update OA_Arrearstime set fstate='{5}', ydh='{0}',Cjfs='{1}',ticketDate ='{2}',Invoicenumber='{3}' where bgdh = '{4}'", Dlist.Rows[i]["ydh"], Dlist.Rows[i]["cjfs"], Convert.ToDateTime(Dlist.Rows[i]["kprq"]), Dlist.Rows[i]["fph"], Dlist.Rows[i]["bgdh"], '1');
                        int soure = DataFactory.Database().ExecuteBySql(sdre);
                        sdrT.AppendFormat(@"update OA_ReceivablesThree set state = '1' where id='{0}'", Salesid);
                        int sourt = DataFactory.Database().ExecuteBySql(sdrT);
                    }
                    else {
                    }
                }
            }
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat(@"select *,dqfpsyqk=cast(amount as decimal(18,2))-cast(Arrearsq as decimal(18,2)) from OA_Arrearstime where 1=1");
            if (!string.IsNullOrEmpty(Salesid))
            {
                sb.AppendFormat(@" AND ( KName like '%" + Salesid + "%')and fstate <> '2'");
            }
            if (!string.IsNullOrEmpty(KeyValue))
            {
                sb.AppendFormat(@" AND ( id like '%" + KeyValue + "%') ");
            }
            sb.AppendFormat(@"order by FHdate");
            DataTable Listonedata = DataFactory.Database().FindTableBySql(sb.ToString());
            return Listonedata;
        }
        public DataTable GetPageListone(string KeyValue, string Salesid, ref JqGridParam jqgridparam)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat(@"select ''as fph,* from OA_Arrearstime  where fstate='2'");
            if (!string.IsNullOrEmpty(KeyValue))
            {
                sb.AppendFormat(@" AND ( a.id like '%" + KeyValue + "%') ");
            }
            DataTable Listonedata = DataFactory.Database().FindTableBySql(sb.ToString());
            if (DataHelper.IsExistRows(Listonedata))
            {
                for (int i = 0; i < Listonedata.Rows.Count; i++)
                {
                    StringBuilder dt = new StringBuilder();
                    dt.AppendFormat(@"select * from OA_ReconciliationIn where Fpid = '{0}'",Listonedata.Rows[i]["id"]);
                    DataTable dtTable = DataFactory.Database().FindTableBySql(dt.ToString());
                    if (DataHelper.IsExistRows(dtTable))
                    {
                        string Sknumber = "";
                        for (int j = 0; j < dtTable.Rows.Count; j++)
                        {
                            Sknumber += dtTable.Rows[j]["fph"] + ",";
                        }
                        Listonedata.Rows[i]["fph"] = Sknumber;
                    }
                }
            }
            return Listonedata;
        }
        public DataTable GetPageListSon(string Salesid)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append(@" SELECT id as soinid, * FROM OA_RebleThree where mainid='" + Salesid + "'");
            return DataFactory.Database().FindTableBySql(strSql.ToString());
        }
        public DataTable GetPageListSonThree(string Salesid, string ored)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.AppendFormat(@"select *,skye=(cast(Receivables as decimal(18,2))-(select isnull(sum(cast(Writeoff as decimal(18,2))),0) from OA_ReconciliationIn where a.id=skid)) from OA_ReceivablesThree a where 1=1 ");
            if (ored != "1")
            {
                strSql.AppendFormat(@"AND state<>'2'");
            }
            else
            {
                strSql.AppendFormat(@"AND state='2'");
            }
            if (!string.IsNullOrEmpty(Salesid))
            {
                strSql.AppendFormat(@" AND ( KeName like '%" + Salesid + "%')");
            }
            strSql.AppendFormat(@" ORDER BY ReceiptDate");
            return DataFactory.Database().FindTableBySql(strSql.ToString());
        }
        public DataTable GetPageListSonThreeBJ(string Salesid)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append(@"select distinct a.id, a.KeName,a.Currency,a.ReceiptDate,a.Arrears,a.Receivables,a.Balance
    from OA_ReceivablesThree a  
	INNER JOIN OA_SalesFXForm b ON  a.KeName =b.CustomerShortName where a.id='" + Salesid + "'");
            return DataFactory.Database().FindTableBySql(strSql.ToString());
        }
    }
}