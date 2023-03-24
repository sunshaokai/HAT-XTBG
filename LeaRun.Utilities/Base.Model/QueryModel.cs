using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LeaRun.Utilities
{
    public class QueryModel
    {
        public QueryModel()
        {
            jqGridParam = new JqGridParam();
            jqGridParam.page = 1;
            jqGridParam.rows = 5;
           // SelectPageData = new QueryModel();
        }
        /// <summary>
        /// grid 表格相关信息
        /// </summary>
        public JqGridParam jqGridParam { get; set; }
        /// <summary>
        /// 查询model
        /// </summary>
        // public Object searchModel { get; set; }
        public object SearchEntity { get; set; }
        /// <summary>
        /// 下拉框信息
        /// </summary>

        public object DropDownData { get; set; }
        /// <summary>
        /// 显示数据
        /// </summary>
        public object PageData { get; set; }

        public object SelectedData { get; set; }
       /// <summary>
       /// 弹出选择界面对象
       /// </summary>
        public object SelectPageData { get; set; }
        /// <summary>
        /// 照片放大显示 界面数据
        /// </summary>
        public object SelectShowPhotoPageData { get; set; }
        /// <summary>
        /// 按钮对象
        /// </summary>
        public object ButtonModuleModel { get; set; }
        /// <summary>
        /// 自定义参数 用于保存参数数据
        /// </summary>
        public object CustomParameters { get; set; }

        /// <summary>
        /// 自定义参数 用于保存参数数据
        /// </summary>
        public object CustomTree { get; set; }

        public object CustomTreeSelectItem { get; set; }
    }
}
