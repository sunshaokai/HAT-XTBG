using LeaRun.Entity.Classes;
using System;
using System.Data;
using System.IO;
namespace LeaRun.Business
{
    public class LogUtil
    {
        private static LogUtil instance = new LogUtil();
        private string logFilePath = System.AppDomain.CurrentDomain.BaseDirectory + "\\Logs\\";
        private LogUtil()
        {
        }
        public static LogUtil GetInstance()
        {
            return LogUtil.instance;
        }
        public void WriteLog(string logContent)
        {
            this.CheckDic();
            string path = this.logFilePath + GuidUtil.NewTimeTagGuid18() + ".log";
            System.IO.FileStream fileStream = new System.IO.FileStream(path, System.IO.FileMode.Create);
            System.IO.StreamWriter streamWriter = new System.IO.StreamWriter(fileStream);
            streamWriter.WriteLine("=====================================");
            streamWriter.Write("添加日期为:" + System.DateTime.Now + "\r\n");
            streamWriter.Write("日志内容为:" + logContent + "\r\n");
            streamWriter.Write("=====================================");
            streamWriter.Close();
            fileStream.Close();
            //string sqls = string.Format(@" insert into Base_EamilLog values('{0}','{1}')", "添加日期为:" + System.DateTime.Now + "\r\n", "日志内容为:" + logContent + "\r\n");
            //DataAccessManager dm1 = DataAccessFactory.Create(DBType.DBSqlServer, XTBGDBStr);
            // dm1.ExecuteQueryTable(sqls);
        }
        private void CheckDic()
        {
            if (!System.IO.Directory.Exists(this.logFilePath))
            {
                System.IO.Directory.CreateDirectory(this.logFilePath);
            }
        }
    }
}
