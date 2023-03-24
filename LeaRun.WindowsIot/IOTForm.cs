using ConsoleTableExt;
using IoTSharp.Data.Taos;
using System;
using System.Collections.Concurrent;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using System.Windows.Forms;

namespace LeaRun.WindowsIot
{
    public partial class IOTForm : Form
    {
        TaosConnectionStringBuilder builder = null;
        public IOTForm()
        {
            InitializeComponent();
            CheckForIllegalCrossThreadCalls = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DbProviderFactories.RegisterFactory("TDengine", TaosFactory.Instance);
            string database = "db_" + DateTime.Now.ToString("yyyyMMddHHmmss");
             builder = new TaosConnectionStringBuilder()
            {
               
                DataSource = "192.168.10.105",
                DataBase = "iotsharp",
                Username = "root",
                Password = "taosdata",
                Port = 6030,
                PoolSize = 20,
            };
            ExecSqlByWebSocket(builder.UseWebSocket());
        }
        private void ExecSqlByWebSocket(TaosConnectionStringBuilder builder)
        {
            var database = builder.DataBase;
            using (var connection = new TaosConnection(builder.ConnectionString))
            {
                connection.Open();
                //bool b = connection.DatabaseExists(database);
                //connection.CreateCommand($"DROP DATABASE IF EXISTS  {database};").ExecuteNonQuery();
                //connection.CreateCommand($"create database if not exists {database};").ExecuteNonQuery();
                connection.ChangeDatabase(database);
               

                //var cmd_datas = connection.CreateCommand();
                //cmd_datas.CommandText = $"SELECT  reportTime,type,bufferedEnd,address,parameter,`value` FROM  {database}.data_history_67 LIMIT  100";
                //var readerdatas = cmd_datas.ExecuteReader();
                //string sql = cmd_datas.CommandText;
                //connection.CreateCommand("DROP DATABASE IF EXISTS  iotsharp").ExecuteNonQuery();
                //connection.CreateCommand("CREATE DATABASE iotsharp KEEP 365d;").ExecuteNonQuery();
                connection.ChangeDatabase("iotsharp");
                connection.CreateCommand($"create  table  IF NOT EXISTS  datas (reporttime timestamp, type int, bufferedend bool, address nchar(64), parameter nchar(64), `value` nchar(64)) tags (boxcode nchar(64), machineid int);").ExecuteNonQuery();
                //connection.CreateCommand("CREATE TABLE IF NOT EXISTS telemetrydata  (ts timestamp,value_type  tinyint, value_boolean bool, value_string binary(10240), value_long bigint,value_datetime timestamp,value_double double)   TAGS (deviceid binary(32),keyname binary(64));").ExecuteNonQuery();
                connection.ChangeDatabase(database);
                DateTime dt2 = DateTime.Now;
                UploadTelemetryData(connection,  "1#temple");
                var t1 = DateTime.Now.Subtract(dt2).TotalSeconds;
                listBox1.Items.Add($"插入成功 耗时:{t1}");
                //var reader2 = connection.CreateCommand("select last_row(*) from telemetrydata group by deviceid,keyname ;").ExecuteReader();
                //ConsoleTableBuilder.From(reader2.ToDataTable()).WithFormat(ConsoleTableBuilderFormat.Default).ExportAndWriteLine();
                //var reader3 = connection.CreateCommand("select * from telemetrydata;").ExecuteReader();
                //List<string> list = new List<string>();
                //while (reader3.Read())
                //{
                //    list.Add(reader3.GetString("keyname"));
                //}

                //var k = list.GroupBy(e => e);
                //var dic = k.ToDictionary(en => en.Key, en => en.ToList());
                //dic.Keys.ToList().ForEach(k =>
                //{
                //    ConsoleTableBuilder.From(dic[k]).WithFormat(ConsoleTableBuilderFormat.Default).ExportAndWriteLine(TableAligntment.Center);
                //});
            }
        }
        private  void UploadTelemetryData(TaosConnection connection, string keyname)
        {
            tempData td = new tempData();
            td.keyname = keyname;
            Thread thred = new Thread(new ParameterizedThreadStart(ThreadProc!));
            thred.Start(td);
        }
        private void ThreadProc(object td)
        {
            System.Timers.Timer myTimer = new System.Timers.Timer(1000 * 10);
            myTimer.Elapsed += delegate { TimerElapsed((tempData)td); };
            myTimer.Enabled = true;
            myTimer.AutoReset = true;
        }
        private void TimerElapsed(tempData td)
        {
            var database = builder.DataBase;
            using (var connection = new TaosConnection(builder.ConnectionString))
            {
                connection.Open();
                connection.ChangeDatabase(database);
                Random random = new Random();
                connection.CreateCommand($"insert into  iotsharp.device_1 using iotsharp.datas tags (\"{td.keyname}\", 1) values ( now, 2 ,false ,'channel1.窑.烟囱温度', '烟囱温度' ,'{random.Next(0, 100).ToString()}' );").ExecuteNonQuery();
                listBox1.Items.Add($"线程:{Thread.CurrentThread.ManagedThreadId}时间:{DateTime.Now}插入数据, OK");
                ClearMemory();
            }
        }
        /// <summary>
        /// 清理内存
        /// </summary>
        private void ClearMemory()
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
            SetProcessWorkingSetSize(System.Diagnostics.Process.GetCurrentProcess().Handle, -1, -1);
        }
        [DllImportAttribute("kernel32.dll", EntryPoint = "SetProcessWorkingSetSize", ExactSpelling = true, CharSet = CharSet.Ansi, SetLastError = true)]
        private static extern int SetProcessWorkingSetSize(IntPtr process, int minimumWorkingSetSize, int maximumWorkingSetSize);
       
    }

    public class tempData
    {
        public string keyname { get; set; }
    }
}