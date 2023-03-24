<!DOCTYPE HTML>

<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="GanttView.aspx.cs" Inherits="LongbooGantt.Gantt" %>

<%
    String pid = (String)Request["pid"];
%>
<html>
<head>

    <meta http-equiv="X-UA-Compatible" content="chrome=1">
    <meta http-equiv="Content-Type" content="text/html; charset=UTF-8" />
    <!--Ext and ux styles -->
    <link href="ext-min/resources/css/ext-all.css" rel="stylesheet" type="text/css" />

    <!--Scheduler styles-->
    <link href="ext-gantt/resources/css/sch-gantt-all.css" rel="stylesheet" type="text/css" />


    <!--Ext lib and UX components-->
    <script src="ext-min/ext-all-debug.js" type="text/javascript"></script>
    <script src="ext-gantt/gnt-all-debug.js" type="text/javascript"></script>


    <script type='text/javascript'>
        //为了支持多个项目，pid为某个项目的项目编号
        var pid=1;
        pid=<%=this.pid%>;

        var g_start = new Date(<%=this.g_start%>);//这里一定要用数字类型
        var g_end = new Date(<%=this.g_end%>);

    </script>

    <!--中文语言包-->

    <script src="ext-min/locale/ext-lang-zh_CN.js" type="text/javascript"></script>
    <!--script src="ext-gantt/gnt-lang-zh_CN.js" type="text/javascript"></script-->
    <script src="ext-gantt/js/Sch/locale/Cn.js" type="text/javascript"></script>
    <script src="ext-gantt/js/Gnt/locale/Cn.js" type="text/javascript"></script>

    <!--更换皮肤所需要的css文件 -->
    <link rel="stylesheet" href="css/project.css" type="text/css"></link>

    <!--应用程序的代码 -->
    <script type="text/javascript" src="js/aspnet.js"></script>
    <script type="text/javascript" src="js/ViewGanttPanel.js"></script>
    <script type="text/javascript" src="js/advanced.js"></script>

    <script>
        document.oncontextmenu = function(e){
            return false;
        }

    </script>
    <title>甘特图综合例子</title>



</head>

<body>

    <div id="north">
    </div>
</body>
</html>
