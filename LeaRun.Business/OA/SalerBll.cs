//=====================================================================================
// All Rights Reserved , Copyright @ kyle.sun 2017
// Software Developers @ kyle.sun 2017
//=====================================================================================

using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Text;

namespace LeaRun.Business
{
    /// <summary>
    /// OA_JBLC[加班流程]
    /// <author>
    ///		<name>kyle.sun</name>
    ///		<date>2017.09.01 10:52</date>
    /// </author>
    /// </summary>
    public class SalerBll : RepositoryFactory<Base_Saler>
    {

        public StringBuilder GetStringBudiler()
        {
            StringBuilder sd = new StringBuilder(@"
	            insert into [10.2.50.32].[YZDB_LJQXTBGZS].[dbo].[Base_Saler](SalesOrd,Line,Salesperson1,SoldTo,OrdDate,DueDate,curr,ItemNum,ListPrice,TotalPrices,QtyOrded,TotalPricesSum)
				select * from (select a.SalesOrd,b.Line,a.Salesperson1,a.SoldTo,a.OrdDate,a.DueDate,a.curr,b.ItemNum, cast(b.ListPrice as decimal(18,6)) as ListPrice ,
TotalPrices = cast((case when a.curr='CNY' then b.ListPrice else b.ListPrice * (select ExchRate2 from [dbo].[ExchRateMaster] 
where Start<a.OrdDate and EndDate >= a.OrdDate and a.Curr=Cur1) end) as decimal(18,6)),
				 Convert(decimal(18,2),b.QtyOrded) AS QtyOrded,
				 TotalPricesSum = (case when a.curr='CNY' then b.ListPrice else b.ListPrice * (select ExchRate2 from [dbo].[ExchRateMaster] 
				where Start<a.OrdDate and EndDate > a.OrdDate and a.Curr=Cur1) end) * Convert(decimal(18,2),b.QtyOrded)
				 from 
				[dbo].[SalesOrdMasterNew] a 
				left join [dbo].[SalesOrdDetailNew] b on a.SalesOrd = b.SalesOrd  and a.Domain=b.Domain where b.Line is not null
				) a where not exists(select * from [10.2.50.32].[YZDB_LJQXTBGZS].[dbo].[Base_Saler] b where a.SalesOrd=b.SalesOrd and a.Line = b.line and a.ItemNum = b.itemnum)
				 ");
            return sd;
        }

        public DataTable FindSalerData(string keywords, string year, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select *,REPLACE( qtyorded,'.00','') tyq from Base_Saler where 1=1 and line<>'' and line is not null ");
            if (!string.IsNullOrEmpty(year))
            {
                strSql.Append(" and year(orddate) = '" + year + "'");
            }
            if (!string.IsNullOrEmpty(keywords))
            {
                strSql.Append(" and (SalesOrd like '%" + keywords + "%' or SoldTo like '%" + keywords + "%' or OrdDate like '%" + keywords + "%' or DueDate like '%" + keywords + "%' or curr like '%" + keywords + "%' or ItemNum like '%" + keywords + "%' )");
            }
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
        public DataTable FindSalerDataTs(string keywords, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder strSql = new StringBuilder();
            strSql.Append("	  select *,(select count(*) from Base_CommonAccessory where CommonId=id+'-XSDD') sl from FLow_报价明细 a where 1=1");

            if (!string.IsNullOrEmpty(keywords))
            {
                strSql.Append(" and ( 汉捷pc like '%" + keywords + "%' or  报价主题 like '%" + keywords + "%')");
            }
            else
            {
                strSql.Append(" and (是否关闭<>'是' or 是否关闭 is null)");
            }
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }

        public DataTable XFindSalerDataTs(string keywords, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder strSql = new StringBuilder();
            strSql.Append("	  select *,(select count(*) from Base_CommonAccessory where CommonId=id+'-XSDD') sl from FLow_报价明细 a where 1=1 and createdate is not null");

            if (!string.IsNullOrEmpty(keywords))
            {
                strSql.Append(" and ( 汉捷pc like '%" + keywords + "%' or  报价主题 like '%" + keywords + "%')");
            }
            else
            {
                strSql.Append(" and 是否关闭='是'");
            }
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
        public DataTable FindSalerDataTss(string keywords, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder strSql = new StringBuilder();
            strSql.Append("	  select *,(select count(*) from Base_CommonAccessory where CommonId=id+'-XSDD') sl from FLow_报价明细 a where 1=1 ");

            if (!string.IsNullOrEmpty(keywords))
            {
                strSql.Append(" and ( 汉捷pc like '%" + keywords + "%' or  报价主题 like '%" + keywords + "%')");
            }
            else
            {
                strSql.Append(" and 是否关闭 = '是' and createdate is not  null ");
            }
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
        public DataTable PMCFindSalerDataTs(string keywords, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder strSql = new StringBuilder();
            strSql.Append("	 	select *,(来料数量- (select isnull(sum(CONVERT(float, 数量)),0)  from PMC_WLEJBM where bid=a.id )) sl from PMC_WLSHTZ a where 1=1 ");

            if (!string.IsNullOrEmpty(keywords))
            {
                strSql.Append(" and ( 采购订单号 like '%" + keywords + "%' or  件号 like '%" + keywords + "%' or  供应商 like '%" + keywords + "%' or  备注 like '%" + keywords + "%')");
            }
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
        public DataTable PMCFindSalerDataTsTo(string keywords, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder strSql = new StringBuilder();
            strSql.Append("	 select * from PMC_WLEJBM where bid='" + keywords + "'");

            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }

        public DataTable PMCFindSalerDataTqa(string keywords, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder strSql = new StringBuilder();
            strSql.AppendFormat(@"	 select * from Base_安全库存 where 1=1 ");
            if (keywords != "" && keywords != null)
            {
                strSql.Append(" and 件号 like '%" + keywords + "%'");

            }

            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
        public DataTable FindSalerDataTso(string keywords, ref JqGridParam jqgridparam)
        {
            List<DbParameter> parameter = new List<DbParameter>();
            StringBuilder strSql = new StringBuilder();
            strSql.Append("	 select * from Base_FolwGL where 1=1 and (是否关闭<>'是' or 是否关闭 is null)");

            if (!string.IsNullOrEmpty(keywords))
            {
                strSql.Append(" and ( 汉捷pc like '%" + keywords + "%' or  销售订单 like '%" + keywords + "%')");
            }
            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
        //public List<T_SaleData> FindT_SalerData(string year,string SaleType)
        //{
        //    if (!string.IsNullOrEmpty(year))
        //    {
        //        //StringBuilder sb = new StringBuilder();
        //        //sb.Append(@"select * from T_SaleData where ");
        //        List<T_SaleData> lt=DataFactory.Database().FindList<T_SaleData>("and Syear='" + year + "'");
        //        if (lt == null || lt.Count == 0)
        //        {
        //            StringBuilder str = new StringBuilder();
        //            for (var i = 1; i <= 12; i++)
        //            {
        //                str.Append(@" insert into T_SaleData(ID,SaleType,SYear,SMonth,SortNum) ");
        //                str.AppendFormat(@" values ('{0}','{1}','{2}','{3}',{4})", CommonHelper.GetGuid,"OEM",year,i,i);
        //                str.Append(@" insert into T_SaleData(ID,SaleType,SYear,SMonth,SortNum) ");
        //                str.AppendFormat(@" values ('{0}','{1}','{2}','{3}',{4})", CommonHelper.GetGuid, "IAM", year, i, i);
        //            }
        //            DataFactory.Database().ExecuteBySql(str);
        //        }
        //        else
        //        {
        //            StringBuilder sb1 = new StringBuilder();
        //            //sb1.Append("select * from T_SaleData where ");
        //            if (!string.IsNullOrEmpty(SaleType))
        //            {
        //                sb1.Append(" AND Syear='" + year + "' and SaleType='" + SaleType + "'");
        //            }
        //            sb1.Append(" order by SortNum");
        //            List<T_SaleData> ts = DataFactory.Database().FindList<T_SaleData>(sb1.ToString());
        //            if (ts != null && ts.Count > 0)
        //            {
        //                return ts;
        //            }
        //        }
        //    }
        //    return null;
        //}
        public DataTable GetPageList(string year, string saleType, ref JqGridParam jqgridparam)
        {
            string UserId = ManageProvider.Provider.Current().UserId;
            StringBuilder strSql = new StringBuilder();
            List<DbParameter> parameter = new List<DbParameter>();
            strSql.Append("select * from T_SaleData where 1=1 ");
            if (!string.IsNullOrEmpty(year))
            {
                strSql.Append("AND Syear='" + year + "'");
            }
            if (!string.IsNullOrEmpty(saleType))
            {
                strSql.Append("AND SaleType='" + saleType + "'");
            }
            List<T_SaleData> lt = DataFactory.Database().FindList<T_SaleData>("and Syear='" + year + "'");
            if (lt == null || lt.Count == 0)
            {
                StringBuilder str = new StringBuilder();
                for (var i = 1; i <= 12; i++)
                {
                    str.Append(@" insert into T_SaleData(ID,SaleType,SYear,SMonth,SortNum) ");
                    str.AppendFormat(@" values ('{0}','{1}','{2}','{3}',{4})", CommonHelper.GetGuid, "OEM", year, i, i);
                    str.Append(@" insert into T_SaleData(ID,SaleType,SYear,SMonth,SortNum) ");
                    str.AppendFormat(@" values ('{0}','{1}','{2}','{3}',{4})", CommonHelper.GetGuid, "IAM", year, i, i);
                    str.Append(@" insert into T_SaleData(ID,SaleType,SYear,SMonth,SortNum) ");
                    str.AppendFormat(@" values ('{0}','{1}','{2}','{3}',{4})", CommonHelper.GetGuid, "翰华", year, i, i);
                    str.Append(@" insert into T_SaleData(ID,SaleType,SYear,SMonth,SortNum) ");
                    str.AppendFormat(@" values ('{0}','{1}','{2}','{3}',{4})", CommonHelper.GetGuid, "汉美", year, i, i);
                }
                DataFactory.Database().ExecuteBySql(str);
            }

            return Repository().FindTablePageBySql(strSql.ToString(), parameter.ToArray(), ref jqgridparam);
        }
        public int SetSalerData(Base_Saler bs)
        {
            //for(var i = 0; i < bs.Count; i++)
            //{
            StringBuilder sb = new StringBuilder();
            sb.Append("update base_saler set ");
            if (bs == null) { return 0; }
            if (string.IsNullOrEmpty(bs.type))
            {
                return 0;
            }
            else
            {
                sb.Append("type='" + bs.type + "' where ");
            }
            if (!string.IsNullOrEmpty(bs.SalesOrd))
            {
                sb.Append("SalesOrd ='" + bs.SalesOrd + "' and ");
            }
            if (!string.IsNullOrEmpty(bs.Line))
            {
                sb.Append(" Line='" + bs.Line + "' and ");
            }
            if (!string.IsNullOrEmpty(bs.ItemNum))
            {
                sb.Append("ItemNum='" + bs.ItemNum + "' and ");
            }
            sb.Append(" 1=1");
            return DataFactory.Database().ExecuteBySql(sb);
        }

        public int SaveRowData(string id, string d1, string d2)
        {
            if (string.IsNullOrEmpty(d1) && string.IsNullOrEmpty(d2))
            {
                return 0;
            }
            if (string.IsNullOrEmpty(d1))
            {
                d1 = "0";
            }
            if (string.IsNullOrEmpty(d1))
            {
                d2 = "0";
            }
            StringBuilder sb = new StringBuilder() { };
            sb.Append(@"update T_SaleData set pricedifference=" + d1 + ",ExpSale=" + d2 + " where ID='" + id + "'");
            return DataFactory.Database().ExecuteBySql(sb);
        }

        public void ExcuteData(string year)
        {

            string strConn = ConfigurationManager.ConnectionStrings["LeaRunFramework_SqlServer"].ToString();
            SqlConnection conn = new SqlConnection(strConn);
            StringBuilder sb = new StringBuilder(@"  update t
              set t.realsale=o.TotalPricesSum from T_SaleData t join (select * from (
            select convert(char(4),[orddate],112)  as year,replace(replace(convert(char(8),[orddate],101),convert(char(4),[orddate],112),'') ,'0','') as mouth,sum([TotalPricesSum]) as TotalPricesSum from (
            SELECT TOP (1000) [id]
                  ,[SalesOrd]
                  ,[Line]
                  ,[Salesperson1]
                  ,[SoldTo]
                  ,convert(char(6),[OrdDate],112) as OrdDate
                  ,[DueDate]
                  ,[curr]
                  ,[ItemNum]
                  ,[ListPrice]
                  ,[TotalPrices]
                  ,[QtyOrded]
                  ,convert(decimal,[TotalPricesSum]) as [TotalPricesSum]
                  ,[type]
              FROM [YZDB_LJQXTBGZS].[dbo].[Base_Saler] where type='1' order by DueDate) as k
              group by orddate  ) as g) o on t.syear=o.year and t.smonth=o.mouth where t.syear='" + year + "' and t.saletype='OEM'");
            conn.Open();
            SqlCommand comm = new SqlCommand(sb.ToString(), conn);
            int row = comm.ExecuteNonQuery();
            conn.Close(); conn.Dispose();
            conn = new SqlConnection(strConn);
            conn.Open();
            StringBuilder sb1 = new StringBuilder(@"  update t
              set t.realsale=o.TotalPricesSum from T_SaleData t join (select * from (
            select convert(char(4),[orddate],112)  as year,replace(replace(convert(char(8),[orddate],101),convert(char(4),[orddate],112),'') ,'0','') as mouth,sum([TotalPricesSum]) as TotalPricesSum from (
            SELECT TOP (1000) [id]
                  ,[SalesOrd]
                  ,[Line]
                  ,[Salesperson1]
                  ,[SoldTo]
                  ,convert(char(6),[OrdDate],112) as OrdDate
                  ,[DueDate]
                  ,[curr]
                  ,[ItemNum]
                  ,[ListPrice]
                  ,[TotalPrices]
                  ,[QtyOrded]
                  ,convert(decimal,[TotalPricesSum]) as [TotalPricesSum]
                  ,[type]
              FROM [YZDB_LJQXTBGZS].[dbo].[Base_Saler] where type='2' order by DueDate) as k
              group by orddate  ) as g) o on t.syear=o.year and t.smonth=o.mouth where t.syear='" + year + "' and t.saletype='IAM'");
            comm = new SqlCommand(sb1.ToString(), conn);
            int row1 = comm.ExecuteNonQuery();
            conn.Close(); conn.Dispose();
            StringBuilder letter_spacing = new StringBuilder(@"  declare @i int 
              declare @year int
              declare @saletype varchar(50)
              declare @type int
              set @year = '" + year + "'set @saletype = 'OEM'set @type = '1' set @i = 1 while(@i <= 12) begin update  T_SaleData set realreachrate =(   select  sum(cast(TotalPricesSum as decimal)) as 'zj' from Base_Saler where year(OrdDate) = @year and month(OrdDate) <= @i and TotalPricesSum is not null and type=@type ) / (select sum(ExpSale) from T_SaleData where SYear = @year and SaleType = @saletype ), expreachrate = ( (select sum(expsale) from t_saledata where syear=@year and saletype=@saletype and smonth<=@i) / (select sum(ExpSale) from T_SaleData where SYear = @year and SaleType = @saletype ) ) where  SYear = @year and SMonth = @i and SaleType = @saletype set @i = @i +1  end ");
            conn = new SqlConnection(strConn);
            comm = new SqlCommand(letter_spacing.ToString(), conn);
            conn.Open();
            int row2 = comm.ExecuteNonQuery();
            conn.Close(); conn.Dispose();
            StringBuilder letter_spacing1 = new StringBuilder(@"  declare @i int 
              declare @year int
              declare @saletype varchar(50)
              declare @type int
              set @year = '" + year + "'set @saletype = 'IAM'set @type = '2' set @i = 1 while(@i <= 12) begin update  T_SaleData set realreachrate =(   select  sum(cast(TotalPricesSum as decimal)) as 'zj' from Base_Saler where year(OrdDate) = @year and month(OrdDate) <= @i and TotalPricesSum is not null and type=@type ) / (select sum(ExpSale) from T_SaleData where SYear = @year and SaleType = @saletype ), expreachrate = ( (select sum(expsale) from t_saledata where syear=@year and saletype=@saletype and smonth<=@i) / (select sum(ExpSale) from T_SaleData where SYear = @year and SaleType = @saletype ) ) where  SYear = @year and SMonth = @i and SaleType = @saletype set @i = @i +1  end ");
            conn = new SqlConnection(strConn);
            comm = new SqlCommand(letter_spacing1.ToString(), conn);
            conn.Open();
            int row3 = comm.ExecuteNonQuery();
            conn.Close(); conn.Dispose();


        }


        public void GetSalesTableBySql(string year)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append(string.Format(@"
declare @i int 
declare @year int
  set @year = {0}
  set @i = 1
  while(@i <= 12)
  begin
	  update  T_SaleData set realreachrate =(   select  sum(TotalPricesSum) as 'zj' from Base_Saler
		where year(OrdDate) = @year and month(OrdDate) <= @i and TotalPricesSum is not null  and type = 1
		) / (select sum(ExpSale) from T_SaleData where SYear = @year and SaleType='OEM'),
		expreachrate = ( (select sum(expsale) from t_saledata where syear=@year and saletype='OEM' and smonth<=@i) / 
		(select sum(ExpSale) from T_SaleData where SYear = @year and SaleType = 'OEM' ) ) ,
		RealSale=(select sum(TotalPricesSum) from Base_Saler
		where year(OrdDate) = @year and month(OrdDate) = @i and TotalPricesSum is not null and type = 1)
		where  SYear = @year and SMonth = @i AND SaleType= 'OEM' 

		 update  T_SaleData set realreachrate =(   select  sum(TotalPricesSum) as 'zj' from Base_Saler
		where year(OrdDate) = @year and month(OrdDate) <= @i and TotalPricesSum is not null  and type = 2
		) / (select sum(ExpSale) from T_SaleData where SYear = @year  and SaleType='IAM'),
		expreachrate = ( (select sum(expsale) from t_saledata where syear=@year and saletype='IAM' and smonth<=@i) / 
		(select sum(ExpSale) from T_SaleData where SYear = @year and SaleType = 'IAM' ) ) ,
		RealSale=(select sum(TotalPricesSum) from Base_Saler
		where year(OrdDate) = @year and month(OrdDate) = @i and TotalPricesSum is not null and type = 2)
		where  SYear = @year and SMonth = @i AND  SaleType= 'IAM' 

          update  T_SaleData set realreachrate =(   select  sum(TotalPricesSum) as 'zj' from Base_Saler
		where year(OrdDate) = @year and month(OrdDate) <= @i and TotalPricesSum is not null  and type = 3
		) / (select sum(ExpSale) from T_SaleData where SYear = @year  and SaleType='翰华'),
		expreachrate = ( (select sum(expsale) from t_saledata where syear=@year and saletype='翰华' and smonth<=@i) / 
		(select sum(ExpSale) from T_SaleData where SYear = @year and SaleType = '翰华' ) ) ,
		RealSale=(select sum(TotalPricesSum) from Base_Saler
		where year(OrdDate) = @year and month(OrdDate) = @i and TotalPricesSum is not null and type = 3)
		where  SYear = @year and SMonth = @i AND  SaleType= '翰华' 

     update  T_SaleData set realreachrate =(   select  sum(TotalPricesSum) as 'zj' from Base_Saler
		where year(OrdDate) = @year and month(OrdDate) <= @i and TotalPricesSum is not null  and type = 4
		) / (select sum(ExpSale) from T_SaleData where SYear = @year  and SaleType='汉美'),
		expreachrate = ( (select sum(expsale) from t_saledata where syear=@year and saletype='汉美' and smonth<=@i) / 
		(select sum(ExpSale) from T_SaleData where SYear = @year and SaleType = '汉美' ) ) ,
		RealSale=(select sum(TotalPricesSum) from Base_Saler
		where year(OrdDate) = @year and month(OrdDate) = @i and TotalPricesSum is not null and type = 4)
		where  SYear = @year and SMonth = @i AND  SaleType= '汉美' 
	set @i = @i +1 
  end 
--update [dbo].[T_SaleData] set RealReachRate = null where SYear =  @year and SMonth > month(GETDATE())
", year));
            List<DbParameter> parameter = new List<DbParameter>();
            Repository().FindTableBySql(strSql.ToString());
        }

        public DataTable FindExcelData(string year)
        {
            StringBuilder sb = new StringBuilder(@"select salesord as 销售订单,line as 行号,salesperson1 as 推销员,soldto as 购方名称,orddate as 订货日期,duedate as 截止日期,curr as 货币类型,itemnum as 产品件码,listprice as 兑换前单价,totalprices as 兑换后单价,type as 类型,qtyorded as 订单数量,totalpricessum as 订单总额 from Base_Saler where year(OrdDate)='" + year + "' order by orddate desc");
            DataTable dt = DataFactory.Database().FindTableBySql(sb.ToString());
            return dt;
        }

    }
}