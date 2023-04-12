using LeaRun.Entity;
using Microsoft.AspNetCore.Mvc;
using System.Drawing;
using System.Security.Principal;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace LeaRun.WebApiRestful.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ValuesController : ControllerBase
    {
        // GET: api/<ValuesController>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET api/<ValuesController>/5
        [HttpGet("{id}")]
        public JsonResult Get(int id)
        {
            var json = new
            {
                rows =id
            };
            return new JsonResult(json);
        }
        static string connectionString = "Server=.;Initial Catalog=YZDB_LJQXTBGZS;User ID=sa;Password=123qwe!";

        static IFreeSql fsql = new FreeSql.FreeSqlBuilder()
            .UseConnectionString(FreeSql.DataType.SqlServer, connectionString)
            .UseAutoSyncStructure(true) //自动同步实体结构到数据库
            .Build(); //请务必定义成 Singleton 单例模式

     
        // POST api/<ValuesController>
        [HttpPost]
        public JsonResult Post(string value)
        {
            var list = fsql.Select<Base_User>()
     .Count(out var total) //总记录数量
    .Page(1, 20).ToList();
            var json = new
            {
                rows = value
            };
            return new JsonResult(json);
        }

        // PUT api/<ValuesController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<ValuesController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
