using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Web;

namespace WebMvc.Common
{
    public class Tools
    {
        /// <summary>
        /// 包含文件
        /// </summary>
        public static string IncludeFiles
        {
            get 
            {
                return
                    string.Format(@"<link href=""{0}Theme/Common.css"" rel=""stylesheet"" type=""text/css"" media=""screen""/>
    <link href=""{0}Theme/{1}/Style/style.css"" id=""style_style"" rel=""stylesheet"" type=""text/css"" media=""screen""/>
    <link href=""{0}Theme/{1}/Style/ui.css"" id=""style_ui"" rel=""stylesheet"" type=""text/css"" media=""screen""/> 
    <script type=""text/javascript"" src=""{0}Scripts/My97DatePicker/WdatePicker.js""></script>
    <script type=""text/javascript"" src=""{0}Scripts/jquery-1.11.1.min.js""></script>
    <script type=""text/javascript"" src=""{0}Scripts/jquery.cookie.js""></script>
    <script type=""text/javascript"" src=""{0}Scripts/json.js""></script>
    <script type=""text/javascript"" src=""{0}Scripts/roadui.core.js""></script>
    <script type=""text/javascript"" src=""{0}Scripts/roadui.button.js""></script>
    <script type=""text/javascript"" src=""{0}Scripts/roadui.calendar.js""></script>
    <script type=""text/javascript"" src=""{0}Scripts/roadui.file.js""></script>
    <script type=""text/javascript"" src=""{0}Scripts/roadui.member.js""></script>
    <script type=""text/javascript"" src=""{0}Scripts/roadui.dict.js""></script>
    <script type=""text/javascript"" src=""{0}Scripts/roadui.menu.js""></script>
    <script type=""text/javascript"" src=""{0}Scripts/roadui.select.js""></script>
    <script type=""text/javascript"" src=""{0}Scripts/roadui.tab.js""></script>
    <script type=""text/javascript"" src=""{0}Scripts/roadui.text.js""></script>
    <script type=""text/javascript"" src=""{0}Scripts/roadui.textarea.js""></script>
    <script type=""text/javascript"" src=""{0}Scripts/roadui.editor.js""></script>
    <script type=""text/javascript"" src=""{0}Scripts/roadui.tree.js""></script>
    <script type=""text/javascript"" src=""{0}Scripts/roadui.validate.js""></script>
    <script type=""text/javascript"" src=""{0}Scripts/roadui.window.js""></script>
    <script type=""text/javascript"" src=""{0}Scripts/roadui.dragsort.js""></script>
    <script type=""text/javascript"" src=""{0}Scripts/roadui.selectico.js""></script>
    <script type=""text/javascript"" src=""{0}Scripts/roadui.accordion.js""></script>
    <script type=""text/javascript"" src=""{0}Scripts/roadui.init.js""></script>"
    , BaseUrl, "BlueLight");
            }
        }

        public static string BaseUrl
        {
            get
            { 
                var obj = "../../../../../";
                return obj == null ? "" : obj.ToString();
            }
        }

    
        /// <summary>
        /// 将当前url参数转换为RouteValueDictionary(以便于在mvc中重定向时的参数)
        /// </summary>
        /// <returns></returns>
        public static System.Web.Routing.RouteValueDictionary GetRouteValueDictionary()
        {
            Dictionary<string, object> dict = new Dictionary<string, object>();
            string query = System.Web.HttpContext.Current.Request.Url.Query;
            if (query.IsNullOrEmpty())
            {
                return new System.Web.Routing.RouteValueDictionary(dict);
            }
            string[] queryArray = query.TrimStart('?').Split('&');
            foreach (string q in queryArray)
            {
                string[] qArray = q.Split('=');
                if (qArray.Length < 2)
                {
                    continue;
                }
                dict.Add(qArray[0], qArray[1]);
            }
            return new System.Web.Routing.RouteValueDictionary(dict);
        }

        
    }

}