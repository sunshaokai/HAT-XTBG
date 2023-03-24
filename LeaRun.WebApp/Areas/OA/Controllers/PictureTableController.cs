using LeaRun.Repository;
using LeaRun.Utilities;
using LeaRun.WebApp.Classes;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.OA.Controllers
{
    public class PictureTableController : Controller
    {


        public ActionResult CarTimer()
        {
            return View();
        }

        public ActionResult GetTimerList(string keyWords, int pageIndex = 1, int pageSize = 10)
        {
            //          string mmSQL = @"   select * from (
            //select ROW_NUMBER() over(order by ToolId asc) as rownum, ToolId as 工具ID,SUM(BorrowSpan) as 总耗时 from [MYOA].[dbo].[T_Crib_Tool_Borrow] t
            //where Marks = 1 and t.ToolId not in(select ToolId from T_Crib_Tool_Scrap where State = 3) and BorrowState = 2 {0}
            //group by ToolId ) tt
            //where tt.rownum > " + (pageIndex - 1) * pageSize + " and tt.rownum <= " + pageIndex * pageSize;



            string mmSQL = @"select * from (
select *,ROW_NUMBER() over(order by 工具ID asc) as rownum from (
	 select ID as 工具ID, ToolCode as 刀具编号  ,
  
   TheoryTime  as 总数 ,SySm  as 总耗时  from T_Crib_Tool  where  ToolCode<>'' and  Marks='1'  ) t where 刀具编号 in (select id from [10.2.50.32].yzdb_ljqxtbgzs.dbo.tb11 where id<>'' and id<>'&nbsp;' ) 
     
	 union all
	 select * from (
	 select ID as 工具ID, ToolCode as 刀具编号  ,
  ROW_NUMBER() over(order by ID asc) as rownum,
   TheoryTime  as 总数 ,SySm  as 总耗时  from T_Crib_Tool  where  ToolCode<>'' and  Marks='1'  ) t where 刀具编号 not in (select id from [10.2.50.32].yzdb_ljqxtbgzs.dbo.tb11 where id<>'' and id<>'&nbsp;' ) 
 
 ) s where rownum > " + (pageIndex - 1) * pageSize + " and rownum <= " + pageIndex * pageSize;



            if (!string.IsNullOrEmpty(keyWords))
            {
                mmSQL = @" select * from (
select *,ROW_NUMBER() over(order by 工具ID asc) as rownum from (
	 select ID as 工具ID, ToolCode as 刀具编号  ,
  
   TheoryTime  as 总数 ,SySm  as 总耗时  from T_Crib_Tool  where  ToolCode<>'' and  Marks='1'  ) t where 刀具编号 in (select id from [10.2.50.32].yzdb_ljqxtbgzs.dbo.tb11 where id<>'' and id<>'&nbsp;' ) 
     
	 union all
	 select * from (
	 select ID as 工具ID, ToolCode as 刀具编号  ,
  ROW_NUMBER() over(order by ID asc) as rownum,
   TheoryTime  as 总数 ,SySm  as 总耗时  from T_Crib_Tool  where  ToolCode<>'' and  Marks='1'  ) t where 刀具编号 not in (select id from [10.2.50.32].yzdb_ljqxtbgzs.dbo.tb11 where id<>'' and id<>'&nbsp;' ) 
 
 ) s where 刀具编号 ='" + keyWords + "'";

            }
            else
            {
                mmSQL = mmSQL.Replace("{0}", "");

            }


            //          string mmSQL_总条数 = @" select count(*) from(
            //select ROW_NUMBER() over(order by ToolId asc) as rownum, ToolId as 工具ID, SUM(BorrowSpan) as 总耗时 from[MYOA].[dbo].[T_Crib_Tool_Borrow] t
            //where Marks = 1 and t.ToolId not in(select ToolId from T_Crib_Tool_Scrap where State = 3) and BorrowState = 2 {0}
            //          group by ToolId ) tt";


            string mmSQL_总条数 = @"select * from (
select *,ROW_NUMBER() over(order by 工具ID asc) as rownum from (
	 select ID as 工具ID, ToolCode as 刀具编号  ,
  
   TheoryTime  as 总数 ,SySm  as 总耗时  from T_Crib_Tool  where  ToolCode<>'' and  Marks='1'  ) t where 刀具编号 in (select id from [10.2.50.32].yzdb_ljqxtbgzs.dbo.tb11 where id<>'' and id<>'&nbsp;' ) 
     
	 union all
	 select * from (
	 select ID as 工具ID, ToolCode as 刀具编号  ,
  ROW_NUMBER() over(order by ID asc) as rownum,
   TheoryTime  as 总数 ,SySm  as 总耗时  from T_Crib_Tool  where  ToolCode<>'' and  Marks='1'  ) t where 刀具编号 not in (select id from [10.2.50.32].yzdb_ljqxtbgzs.dbo.tb11 where id<>'' and id<>'&nbsp;' ) 
 
 ) s";
            if (!string.IsNullOrEmpty(keyWords))
            {
                mmSQL_总条数 = mmSQL_总条数.Replace("{0}", " where 刀具编号 = " + keyWords);
            }
            else
            {
                mmSQL_总条数 = mmSQL_总条数.Replace("{0}", "");

            }
            DataTable ds = OADbHelper.GetDataTable(mmSQL_总条数);

            //object count = OADbHelper.GetScalar(mmSQL_总条数);

            int rows = Convert.ToInt32(ds.Rows.Count);
            int pageCount = rows % pageSize == 0 ? rows / pageSize : rows / pageSize + 1;
            DataTable mmDT = OADbHelper.GetDataTable(mmSQL);
            mmDT.Columns.Add("rows");
            mmDT.Columns.Add("pageCount");
            //mmDT.Columns.Add("刀具编号", typeof(string));
            //mmDT.Columns.Add();

            //string sql = "select * from  T_Crib_Tool where Marks=1";
            //DataTable dt_main= OADbHelper.GetDataTable(sql);




            foreach (DataRow mmDR in mmDT.Rows)
            {
                string sql = string.Format(@"
	 select isnull( sum( 进出数量),0) sl from PMC_WIP生产计划 f
	 left join PMC_WIP进出登记记录 d on f.生产计划ID=d.生产计划ID
     where 登记类型='入' and 产品型号 in(	 select partcode from  (
	 select jbbc,jbrq,(select sbbh  from [10.2.50.27].MYOA.dbo.T_Me_Device where Marks=1  and devicenumber !='' and shebei=devicedesc ) sb,partcode,djxh from  MFG_JBMK a
	 left join MFG_JBMKSub b on a.id=b.mainid
	 left join MFG_JBMKSubSon c on b.id=c.mainid where djxh like '%{0}%' ) t where sb is not  null)  and 设备编号  in(	 select sb from  (
	 select jbbc,jbrq,(select sbbh  from [10.2.50.27].MYOA.dbo.T_Me_Device where Marks=1  and devicenumber !='' and shebei=devicedesc ) sb,partcode,djxh from  MFG_JBMK a
	 left join MFG_JBMKSub b on a.id=b.mainid
	 left join MFG_JBMKSubSon c on b.id=c.mainid where djxh like '%{0}%' ) t where sb is not  null)", mmDR["刀具编号"].ToString());
                DataTable dt = DataFactory.Database().FindTableBySql(sql);
                mmDR["总耗时"] = dt.Rows[0]["sl"].ToString();
                mmDR["rows"] = rows;
                mmDR["pageCount"] = pageCount;
                if (mmDR["总耗时"].ToString() == "")
                {
                    mmDR["总耗时"] = 0;

                }
                //DataRow[] dr = dt_main.Select(string.Format("ID='{0}'", mmDR["工具ID"].ToString()));
                //if(dr.Length>0)
                //{
                //    mmDR["刀具编号"] = dr[0]["ToolCode"].ToString();
                //}
            }
            string JsonStr = JsonHelper.DtToJsonNonEscape(mmDT);
            return Content(JsonStr);
        }


        public ActionResult HJDownloadProduction(string number)
        {
            Dictionary<int[], string> intDic = new Dictionary<int[], string>();
            Dictionary<int[], DataTable> di2 = new Dictionary<int[], DataTable>();
            string basePath = AppDomain.CurrentDomain.BaseDirectory;
            try
            {

                string sql = string.Format(@"  select * from (
	 select *,( select top 1 jgd from MFG_JBMKSubSon s where  s.partcode=a.partcode) jgd from tb11 a ) t where id<>'' and id<>'&nbsp;' and id like '%{0}%'", number);
                DataTable dt = DataFactory.Database().FindTableBySql(sql);
                string names = number;
                if (dt.Rows.Count > 0)
                {
                    string yclsql = string.Format(@" 	select distinct jgd,partcode,gongxu,(
			 select isnull( sum( 进出数量),0) sl from PMC_WIP生产计划 f
	 left join PMC_WIP进出登记记录 d on f.生产计划ID=d.生产计划ID
     where 登记类型='入' and 产品型号=t.partcode  and 工单号=jgd  ) sl,pjf,zf,jm,xlh from  (
	 select jbbc,jbrq,(select sbbh  from [10.2.50.27].MYOA.dbo.T_Me_Device where Marks=1  and devicenumber !='' and shebei=devicedesc ) sb,partcode,djxh,jgd,gongxu,'' pjf,''zf,'' jm,''xlh from  MFG_JBMK a
			 left join MFG_JBMKSub b on a.id=b.mainid
			 left join MFG_JBMKSubSon c on b.id=c.mainid ) t where sb is not  null and djxh is not null and  djxh like '%{0}%'    ", dt.Rows[0]["id"].ToString());

                    DataTable clbag = DataFactory.Database().FindTableBySql(yclsql);

                    if (clbag.Rows.Count > 0)
                    {
                        for (int i = 0; i < clbag.Rows.Count; i++)
                        {
                            if (dt.Rows[0]["id"].ToString().Split('-').Length > 2)
                            {
                                clbag.Rows[i]["jm"] = dt.Rows[0]["id"].ToString().Split('-')[0] + "-" + dt.Rows[0]["id"].ToString().Split('-')[1];
                                clbag.Rows[i]["xlh"] = "0" + dt.Rows[0]["id"].ToString().Split('-')[dt.Rows[0]["id"].ToString().Split('-').Length - 1];

                            }
                            else
                            {
                                clbag.Rows[i]["jm"] = dt.Rows[0]["id"].ToString().Split('-')[0];
                                clbag.Rows[i]["xlh"] = dt.Rows[0]["id"].ToString().Split('-')[dt.Rows[0]["id"].ToString().Split('-').Length - 1];
                            }

                        }
                        di2.Add(new int[] { 2, 0 }, clbag);
                    }

                }

                string name = "刀具使用记录表" + DateTime.Now.ToString("yyyyMMddmmss");

                //读取本地模板并复制一份到客户端下载路径
                FileInfo newFileInfo = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\刀具使用记录统计表.xls");
                string downFileNewPath = @"~\Resource\Document\PMC\" + name + @".xls";
                string absoluteFileName = AppDomain.CurrentDomain.BaseDirectory + @"\Resource\Document\PMC\" + name + @".xls";
                newFileInfo.CopyTo(absoluteFileName, true);
                DeriveExcel.DataToExcelAutoSheet(absoluteFileName, "Sheet1", null, di2);
                //使用流向前端响应
                FileStream fs = new FileStream(absoluteFileName, FileMode.Open);
                return File(fs, "application/vnd.ms-excel", Url.Encode(name + ".xls"));
            }
            catch (Exception )
            {
                throw;
            }
        }

        public ActionResult HJDownloadProductionTo(string number)
        {
            Dictionary<int[], string> intDic = new Dictionary<int[], string>();
            Dictionary<int[], DataTable> di2 = new Dictionary<int[], DataTable>();
            string basePath = AppDomain.CurrentDomain.BaseDirectory;
            try
            {
                DataTable dts = new DataTable();
              
                if (number!="")
                {
                        //                      string yclsql = string.Format(@" 	select jgd,jbrq,partcode,gongxu,(
                        //	 select isnull( sum( 进出数量),0) sl from PMC_WIP生产计划 f
                        //left join PMC_WIP进出登记记录 d on f.生产计划ID=d.生产计划ID
                        //   where 登记类型='入' and 产品型号=t.partcode and 班次=jbbc and CONVERT(varchar(10),登记时间,120)=jbrq ) sl,pjf,zf,jm,xlh from  (
                        //select jbbc,jbrq,(select sbbh  from [10.2.50.27].MYOA.dbo.T_Me_Device where Marks=1  and devicenumber !='' and shebei=devicedesc ) sb,partcode,djxh,jgd,gongxu,'' pjf,''zf,'' jm,''xlh from  MFG_JBMK a
                        //	 left join MFG_JBMKSub b on a.id=b.mainid
                        //	 left join MFG_JBMKSubSon c on b.id=c.mainid ) t where sb is not  null and djxh is not null and  jgd like '%{0}%'   order by jbrq desc  ", dt.Rows[0]["jgd"].ToString());

                        string yclsql = string.Format(@" 	select jgd,partcode,gx,sl,'','',id jm,id xlh from (
			 select distinct id, partcode,jgd,gx,(select isnull( sum( 进出数量),0) sl from PMC_WIP生产计划 f
	 left join PMC_WIP进出登记记录 d on f.生产计划ID=d.生产计划ID where 产品型号=partcode and 工单号=jgd and 登记类型='入') sl from (
	 select *,( select top 1 jgd from MFG_JBMKSubSon s where  s.partcode=a.partcode) jgd,( select top 1 gongxu from MFG_JBMKSubSon s where  s.partcode=a.partcode) gx   from tb11 a ) t where id<>''
	  and id<>'&nbsp;' and sl is not null and jgd like '%{0}%' and gx is not null ) t order by CONVERT(int, gx)
  ", number);

                        DataTable clbag = DataFactory.Database().FindTableBySql(yclsql);

                        if (clbag.Rows.Count > 0)
                        {
                            for (int i = 0; i < clbag.Rows.Count; i++)
                            {
                                if (clbag.Rows[0]["jm"].ToString().Split('-').Length > 2)
                                {
                                    clbag.Rows[i]["jm"] = clbag.Rows[0]["jm"].ToString().Split('-')[0] + "-" + clbag.Rows[0]["xlh"].ToString().Split('-')[1];
                                    clbag.Rows[i]["xlh"] = "0" + clbag.Rows[0]["xlh"].ToString().Split('-')[clbag.Rows[0]["xlh"].ToString().Split('-').Length - 1];

                                }
                                else
                                {
                                    clbag.Rows[i]["jm"] = clbag.Rows[0]["jm"].ToString().Split('-')[0];
                                    clbag.Rows[i]["xlh"] = clbag.Rows[0]["xlh"].ToString().Split('-')[clbag.Rows[0]["xlh"].ToString().Split('-').Length - 1];
                                }

                            }

                        }
                    di2.Add(new int[] { 2, 0 }, clbag);
                }
             
                string name = "刀具使用记录表" + DateTime.Now.ToString("yyyyMMddmmss");

                //读取本地模板并复制一份到客户端下载路径
                FileInfo newFileInfo = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\刀具使用记录统计表.xls");
                string downFileNewPath = @"~\Resource\Document\PMC\" + name + @".xls";
                string absoluteFileName = AppDomain.CurrentDomain.BaseDirectory + @"\Resource\Document\PMC\" + name + @".xls";
                newFileInfo.CopyTo(absoluteFileName, true);
                DeriveExcel.DataToExcelAutoSheet(absoluteFileName, "Sheet1", null, di2);
                //使用流向前端响应
                FileStream fs = new FileStream(absoluteFileName, FileMode.Open);
                return File(fs, "application/vnd.ms-excel", Url.Encode(name + ".xls"));
            }
            catch (Exception )
            {
                throw;
            }
        }

        public ActionResult HJDownloadProductionToo(string number)
        {
            Dictionary<int[], string> intDic = new Dictionary<int[], string>();
            Dictionary<int[], DataTable> di2 = new Dictionary<int[], DataTable>();
            string basePath = AppDomain.CurrentDomain.BaseDirectory;
            try
            {
                DataTable dts = new DataTable();

                if (number != "")
                {

                    string yclsql = string.Format(@" 	select jgd,partcode,gx,sl,'','',id jm,id xlh from (
			 select distinct id, partcode,jgd,gx,(select isnull( sum( 进出数量),0) sl from PMC_WIP生产计划 f
	 left join PMC_WIP进出登记记录 d on f.生产计划ID=d.生产计划ID where 产品型号=partcode and 工单号 in (jgd) and 登记类型='入') sl from (
	  select a.id,a.partcode,a.sl,s.jgd,s.gongxu gx from tb11 a 
	  left join MFG_JBMKSubSon s on a.partcode=s.partcode ) t where id<>''
	  and id<>'&nbsp;' and sl is not null and partcode like '%{0}%' and gx is not null  and (sl<>'' or sl<>0)
	  ) t where sl<>0 order by CONVERT(int, gx)
  ", number);

                    DataTable clbag = DataFactory.Database().FindTableBySql(yclsql);

                    if (clbag.Rows.Count > 0)
                    {
                        for (int i = 0; i < clbag.Rows.Count; i++)
                        {
                            if (clbag.Rows[0]["jm"].ToString().Split('-').Length > 2)
                            {
                                clbag.Rows[i]["jm"] = clbag.Rows[i]["jm"].ToString().Split('-')[i] + "-" + clbag.Rows[i]["xlh"].ToString().Split('-')[1];
                                clbag.Rows[i]["xlh"] = "0" + clbag.Rows[i]["xlh"].ToString().Split('-')[clbag.Rows[i]["xlh"].ToString().Split('-').Length - 1];

                            }
                            else
                            {
                                clbag.Rows[i]["jm"] = clbag.Rows[i]["jm"].ToString().Split('-')[0];
                                clbag.Rows[i]["xlh"] = clbag.Rows[i]["xlh"].ToString().Split('-')[clbag.Rows[i]["xlh"].ToString().Split('-').Length - 1];
                            }

                        }

                    }
                    di2.Add(new int[] { 2, 0 }, clbag);
                }

                string name = "刀具使用记录表" + DateTime.Now.ToString("yyyyMMddmmss");

                //读取本地模板并复制一份到客户端下载路径
                FileInfo newFileInfo = new FileInfo(AppDomain.CurrentDomain.BaseDirectory + @"Resource\Template\刀具使用记录统计表.xls");
                string downFileNewPath = @"~\Resource\Document\PMC\" + name + @".xls";
                string absoluteFileName = AppDomain.CurrentDomain.BaseDirectory + @"\Resource\Document\PMC\" + name + @".xls";
                newFileInfo.CopyTo(absoluteFileName, true);
                DeriveExcel.DataToExcelAutoSheet(absoluteFileName, "Sheet1", null, di2);
                //使用流向前端响应
                FileStream fs = new FileStream(absoluteFileName, FileMode.Open);
                return File(fs, "application/vnd.ms-excel", Url.Encode(name + ".xls"));
            }
            catch (Exception )
            {
                throw;
            }
        }
    }
}
