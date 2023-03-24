using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LeaRun.Utilities
{
    public class ListPageGrid<T> where T : class
    {
        /// <summary>
        /// 查询是否成功
        /// </summary>
          public bool success { get; set; }
        /// <summary>
        /// 总行页
        /// </summary>
          public int pageRows { get; set; }
        /// <summary>
        /// 当前页
        /// </summary>
        public int curPage { get; set; }

        /// <summary>
        /// 总记录数
        /// </summary>
        public int records { get; set; }

        public JqGridParam jqGridParam { get; set; }
        public IEnumerable<T> data { get; set; }


        public ListPageGrid(bool _success, JqGridParam jqGridParam, IEnumerable<T> _data)
        {
            this.success = _success;
            this.pageRows = jqGridParam.total;
            this.curPage = jqGridParam.page;
            this.records = jqGridParam.records;
            this.data = _data;
        }
    }
}
