/**
 * jQuery LeaRunUI 4.1
 *前端框架
 */
//样式
$(function () {
    readyIndex();
});
function readyIndex() {
    $(".main_menu li div").click(function () {
        $(".main_menu li div").removeClass('main_menu leftselected');
        $(this).addClass('main_menu leftselected');
    }).hover(function () {
        $(this).addClass("hoverleftselected");
    }, function () {
        $(this).removeClass("hoverleftselected");
    });
}
/**
加载布局
**/
function Loadlayout() {
    if ($('.layout').length > 0) {
        $("#layout").splitter({
            type: "v",
            outline: true,
            minLeft: 150, sizeLeft: 200, maxLeft: 350,
            anchorToWindow: true,
            accessKey: "L"
        });
    }
}
//Tab标签切换
function Tabchange(id) {
    $('.ScrollBar').find('.tabPanel').hide();
    $('.ScrollBar').find("#" + id).show();
    $(".tab_list_top div").removeClass("actived");
    $(".tab_list_top").find("#Tab" + id).addClass("actived"); //添加选中样式  
}
function thisTabchange(e, id) {
    $(e).parent().find('div').removeClass("actived");
    $(e).addClass("actived");
    $('.tabPanel').hide();
    $("#" + id).show();
}
function standTabchange(e, id) {
    $(e).parent().find('div').removeClass("standtabactived");
    $(e).addClass("standtabactived");
    $(e).parent().next().children('div').hide();
    $("#" + id).show();
}
/********
接收地址栏参数
**********/
function GetQuery(key) {
    var search = location.search.slice(1); //得到get方式提交的查询字符串
    var arr = search.split("&");
    for (var i = 0; i < arr.length; i++) {
        var ar = arr[i].split("=");
        if (ar[0] == key) {
            if (unescape(ar[1]) == 'undefined') {
                return "";
            } else {
                return unescape(ar[1]);
            }
        }
    }
    return "";
}
/*
获取动态tab标签当前iframeID
*/
function tabiframeId() {
    //var data_id = top.$("a[class='active J_menuTab']").attr('data-id');
    //return "tabs_iframe_" + data_id;
    var tabs_container = top.$("#tabs_container");
    return "tabs_iframe_" + tabs_container.find('.selected').attr('id').substr(5);
}
//关闭当前tab
function btn_back() {
    top.ThisCloseTab();
}
/*
中间加载对话窗
*/
function Loading(bool, text) {
    var ajaxbg = top.$("#loading_background,#loading");
    if (!!text) {
        top.$("#loading").css("left", (top.$('body').width() - top.$("#loading").width()) / 2);
        top.$("#loading span").html(text);
    } else {
        top.$("#loading").css("left", (top.$('body').width() - top.$("#loading").width()) / 2);
        top.$("#loading span").html("加载中...");
    }
    if (bool) {
        ajaxbg.show();
    } else {
        ajaxbg.hide();
    }
}
/* 
请求Ajax 带返回值
*/
function getAjax(url, postData, callBack) {
    $.ajax({
        type: 'post',
        dataType: "text",
        url: RootPath() + url,
        data: postData,
        cache: false,
        async: false,
        success: function (data) {
            callBack(data);
            //Loading(false);
        },
        error: function (data) {
            alert("error:" + JSON.stringify(data));
            Loading(false);
        }
    });
}
function AjaxJson(url, postData, callBack) {
    try {
        $.ajax({
            url: RootPath() + url,
            type: "post",
            data: postData,
            dataType: "json",
            async: false,
            success: function (data) {
                if (data.Code == "-1") {
                    Loading(false);
                    alertDialog(data.Message, -1);
                } else {
                    Loading(false);
                    callBack(data);
                }
            },
            error: function (data) {
                Loading(false);
                alertDialog(data.responseText, -1);
            }
        });
    } catch (e) {

    }
}
function AjaxJsonNotAlert(url, postData, callBack) {
    try {
        $.ajax({
            url: RootPath() + url,
            type: "post",
            data: postData,
            dataType: "json",
            async: false,
            success: function (data) {
                if (data.Code == "-1") {
                } else {
                    callBack(data);
                }
            },
            error: function (data) {
              
            }
        });
    } catch (e) {

    }
}
function AjaxJson1(url, postData) {
    debugger
    try {
        $.ajax({
            url: RootPath() + url,
            type: "post",
            data: postData,
            async: false,
            success: function (data) {
            },
            error: function (data) {

            }
        });
    } catch (e) {

    }
}

//页面重定向
function RedirectView(url) {
    $("#submitBtn").attr("disabled", "disabled");
    if (url != null && url != "") {
        window.location.href = url;
    } else {
        closeDialog();
    }
}
function GetWebControlsNew(element) {
    var reVal = "";
    $(element).find('input,select,textarea').each(function (r) {
        var id = $(this).attr('id');

        if ($(this).hasClass("exitPostData")) {//select bs-select multiple 有bug，不能执行value = value.replace
            return true;
        }
        var value;
        if ($(this).val() == null) {
            value = "";
        } else {
            value = $(this).val().toString();
        }
        
        if (!IsNullOrEmpty(value)) {
            value = value.replace(/[\r\n]/g, "\\r\\n").replace(/\"/g, "\\\"").replace(/\t/g, "\\t");
        }

        var type = $(this).attr('type');
        switch (type) {
            case "checkbox":
                //id = $(this).parent().parent().attr('id');
                if ($(this).context.checked) {
                    reVal += '"' + id + '"' + ':' + '"True",';
                } else {
                    reVal += '"' + id + '"' + ':' + '"False",';
                }
                break;
            default:
                if (value == "") {
                    // value = "&nbsp;";
                }
                reVal += '"' + id + '"' + ':' + '"' + $.trim(value) + '",';
                break;
        }
    });
    //  debugger
    reVal = reVal.substr(0, reVal.length - 1);
    //reVal = reVal.substr(0, reVal.length - 1).replace(/[\r\n]/g, "");
    reVal = removeHTMLTag(reVal);
    return jQuery.parseJSON('{' + reVal + '}');
}
//页面显示
function ShowView() {
    $("#mainDiv").removeClass("divHidden");
}
function AjaxJsonAsync(url, postData, callBack) {
    try {
        $.ajax({
            url: RootPath() + url,
            type: "post",
            data: postData,
            dataType: "json",
            async: true,
            success: function (data) {
                if (data.Code == "-1") {
                    Loading(false);
                    alertDialog(data.Message, -1);
                } else {
                    Loading(false);
                    callBack(data);
                }
            },
            error: function (data) {
                Loading(false);
                alertDialog(data.responseText, -1);
            }
        });
    } catch (e) {

    }
}

function AjaxJsonHttpRequest(url, postData, callBack) {
    try {
        $.ajax({
            url: RootPath() + url,
            type: "post",
            data: postData,
            dataType: "json",
            async: false,
            success: function (data) {
                if (data.Code == "-1") {
                    Loading(false);
                    alertDialog(data.Message, -1);
                } else {
                    Loading(false);
                    callBack(data);
                }
            },
            error: function (XMLHttpRequest, textStatus, errorThrown) {
                Loading(false);
                if (errorThrown.name == "NetworkError") {
                    tipDialog("网络连接失败，请联系网络管理员解决！", 10, -1);
                }
            }
        });
    } catch (e) {

    }
}
/*
刷新当前页面
*/
function Replace() {
    location.reload();
    return false;
}
/*
href跳转页面
*/
function Urlhref(url) {
    location.href = url;
    return false;
}
/*
iframe同步连接
*/
function iframe_src(iframe, src) {
    Loading(true);
    $("#" + iframe).attr('src', RootPath() + src);
    $("#" + iframe).load(function () {
        Loading(false);
    });
}
/*
grid表格扩展Begin
*/

/**获取表格选择行
**/
function GetJqGridRowIndx(jgrid) {
    return $(jgrid).jqGrid('getGridParam', 'selrow');
}
/**获取JqGrid表格列值
jgrid：ID，code：列字段
**/
function GetJqGridRowValue(jgrid, code) {
    var KeyValue = "";
    var selectedRowIds = $(jgrid).jqGrid("getGridParam", "selarrrow");
    if (selectedRowIds != "" && selectedRowIds != undefined) {
        var len = selectedRowIds.length;
        for (var i = 0; i < len ; i++) {
            var rowData = $(jgrid).jqGrid('getRowData', selectedRowIds[i]);
            KeyValue += rowData[code] + ",";
        }
        KeyValue = KeyValue.substr(0, KeyValue.length - 1);
    } else {
        var rowData = $(jgrid).jqGrid('getRowData', $(jgrid).jqGrid('getGridParam', 'selrow'));
        KeyValue = rowData[code];
    }
    return KeyValue;
}
/**获取JqGrid表格列值
jgrid：ID，RowIndx:行ID,code：列字段
**/
function GetJqGridValue(jgrid, RowIndx, code) {
    var rowData = $(jgrid).jqGrid('getRowData', RowIndx);
    return rowData[code];
}
/**设置JqGrid Treegrid显示层数
jgrid：ID，level:显示层数
**/
function SetJqGridDisplayLevel(jgrid, level) {
    var grid = $(jgrid);
    var rows = grid.jqGrid('getDataIDs');
    for (rowid = 0; rowid < rows.length; rowid++) {
        var row = grid.jqGrid('getLocalRow', rows[rowid]);
        var rowlevel = row["level"];
        var rowleaf = row.isLeaf;
        var isExpanded = row.expanded;
        if (level === rowlevel && rowleaf === false) {
            grid.collapseRow(row);
            grid.collapseNode(row);
            //$("#"+row.id+" td:eq(1) div div").removeClass("ui-icon-triangle-1-s").addClass("ui-icon-triangle-1-e");
            //grid.jqGrid('setCell', row.id, 'expanded', false);
        }
        else if (level > rowlevel && rowleaf === false) {
            grid.expandRow(row);
            //$("#" + row.id + " td:eq(1) div div").removeClass("ui-icon-triangle-1-e").addClass("ui-icon-triangle-1-s"); 
            grid.expandNode(row);
            //grid.jqGrid('setCell', row.id, 'expanded', true);
        }
    }

}
/**显示JqGrid Treegrid显示层数控件
jgrid：ID，containerid:要显示控件的容器id,buttonnum:显示按钮数
**/
function DisplayJqGridLevelControl(jgrid, containerid, buttonnum) {

    alert("e");
}


function getTextFromCell(cellNode) {
    return cellNode.childNodes[0].nodeName === "INPUT" ?
        cellNode.childNodes[0].value :
        cellNode.textContent || cellNode.innerText;
}
//获取表格编辑模式下的值
function getActualRowData(rowid) {
    var row = [];
    $('#' + rowid).find('td').each(function () {
        row.push(getTextFromCell(this));
    });
    return row;
}



/**grid表格扩展end**/


/**
格式化时间显示方式、用法:format="yyyy-MM-dd hh:mm:ss";
*/
var formatDate = function (v, format) {
    if (!v) return "";
    var d = v;
    if (typeof v === 'string') {
        if (v.indexOf("/Date(") > -1)
            d = new Date(parseInt(v.replace("/Date(", "").replace(")/", ""), 10));
        else
            d = new Date(Date.parse(v.replace(/-/g, "/").replace("T", " ").split(".")[0]));//.split(".")[0] 用来处理出现毫秒的情况，截取掉.xxx，否则会出错
    }
    var o = {
        "M+": d.getMonth() + 1,  //month
        "d+": d.getDate(),       //day
        "h+": d.getHours(),      //hour
        "m+": d.getMinutes(),    //minute
        "s+": d.getSeconds(),    //second
        "q+": Math.floor((d.getMonth() + 3) / 3),  //quarter
        "S": d.getMilliseconds() //millisecond
    };
    if (/(y+)/.test(format)) {
        format = format.replace(RegExp.$1, (d.getFullYear() + "").substr(4 - RegExp.$1.length));
    }
    for (var k in o) {
        if (new RegExp("(" + k + ")").test(format)) {
            format = format.replace(RegExp.$1, RegExp.$1.length === 1 ? o[k] : ("00" + o[k]).substr(("" + o[k]).length));
        }
    }
    return format;
};
/**
当前时间
*/
function CurrentTime() {
    var date = new Date();
    var year = date.getFullYear();
    var month = date.getMonth() + 1;
    var day = date.getDate();
    var hour = date.getHours();
    var minute = date.getMinutes();
    var second = date.getSeconds();
    return year + '-' + month + '-' + day + ' ' + hour + ':' + minute;
}
/*
自动获取页面控件值
*/
function GetWebControls(element) {
    var reVal = "";
    $(element).find('input,select,textarea').each(function (r) {
        var id = $(this).attr('id');
        if (id == undefined) {
            return;
        }
        var value = $(this).val();
        if (!IsNullOrEmpty(value)) {
            value = value.replace(/[\r\n]/g, "\\r\\n").replace(/\"/g, "\\\"").replace(/\t/g, "\\t");
        }

        var type = $(this).attr('type');
        switch (type) {
            case "checkbox":
                if ($(this).attr("checked")) {
                    reVal += '"' + id + '"' + ':' + '"1",';
                } else {
                    reVal += '"' + id + '"' + ':' + '"0",';
                }
                break;
            default:
                if (value == "") {
                    value = "&nbsp;";
                }
                reVal += '"' + id + '"' + ':' + '"' + $.trim(value) + '",';
                break;
        }
    });
    //  debugger
    reVal = reVal.substr(0, reVal.length - 1);
    //reVal = reVal.substr(0, reVal.length - 1).replace(/[\r\n]/g, "");
    reVal = removeHTMLTag(reVal);
    return jQuery.parseJSON('{' + reVal + '}');
}


/*
自动获取页面控件值，特殊处理CheckBox存储布尔类型进入数据库
*/
function GetWebControlsCheckBox(element) {
    var reVal = "";
    $(element).find('input,select,textarea').each(function (r) {
        var id = $(this).attr('id');
        if (id == undefined) {
            return;
        }
        var value = $(this).val();
        if (!IsNullOrEmpty(value)) {
            value = value.replace(/[\r\n]/g, "\\r\\n").replace(/\"/g, "\\\"").replace(/\t/g, "\\t");
        }

        var type = $(this).attr('type');
        switch (type) {
            case "checkbox":
                if ($(this).attr("checked")) {
                    reVal += '"' + id + '"' + ':' + '"True",';
                } else {
                    reVal += '"' + id + '"' + ':' + '"False",';
                }
                break;
            default:
                if (value == "") {
                    value = "&nbsp;";
                }
                reVal += '"' + id + '"' + ':' + '"' + $.trim(value) + '",';
                break;
        }
    });
    //  debugger
    reVal = reVal.substr(0, reVal.length - 1);
    //reVal = reVal.substr(0, reVal.length - 1).replace(/[\r\n]/g, "");
    reVal = removeHTMLTag(reVal);
    return jQuery.parseJSON('{' + reVal + '}');
}

function removeHTMLTag(str) {
    str = str.replace(/<\/?[^>]*>/g, ''); //去除HTML tag  
    str = str.replace(/[ | ]* /g, ' '); //去除行尾空白  
    //str = str.replace(/ [\s| | ]* /g,' '); //去除多余空行  
    //str = str.replace(/ /ig, '');//去掉   
    return str;
}
function CheckHTML(Str) {
    var S = Str;
    S = S.replace(/<a\s(href=\S+)(.+>)/gi, "[[[a $1");
    S = S.replace(/<a\s(.+\s)(href=.+s)(.+>)/gi, "[[[a $2 >");
    S = S.replace(/<\/a>/gi, "[[[/a>");
    S = S.replace(/<img\s(src=\S+)(.*?>)/gi, "[[[img $1>");
    S = S.replace(/<img\s(.+\s)(src=.*\s)(.*?>)/gi, "[[[img $2 ");
    S = S.replace(/<br?>/gi, "[[[br/>");
    S = S.replace(/<p(.*?>)/gi, "[[[p>");
    S = S.replace(/<\/p>/gi, "[[[/p>");
    S = S.replace(/<(table+\s)/gi, "[[[$1 ");
    S = S.replace(/<\/table?>/gi, "[[[/table>");
    S = S.replace(/<(tr.+>)/gi, "[[[tr>");
    S = S.replace(/<\/tr?>/gi, "[[[/tr>");
    S = S.replace(/<(td.*)(rowspan.\d.|colspan.\d.)(.*?)>/gi, "[[[td $2>");
    S = S.replace(/<(td.+?)>/gi, "[[[td>");
    S = S.replace(/<\/td?>/gi, "[[[/td>");
    S = S.replace(/<.+?>/gi, "");//去掉其它HTML代码
    S = S.replace(/\[\[\[/gi, "<");
    return S;
}
/*
自动给控件赋值
*/
function SetWebControls(data) {
    try {
        for (var key in data) {
            var id = $('#' + key);
            if (id.attr('id')) {
                var value = $.trim(data[key]).replace("&nbsp;", "").replace(/</g, "<").replace(/>/, ">");
                var type = id.attr('type');
                switch (type) {
                    case "checkbox":
                        if (value == 1) {
                            id.attr("checked", 'checked');
                        } else {
                            id.removeAttr("checked");
                        }
                        $('input').customInput();
                        break;
                    default:
                        id.val(value);
                        break;
                }
            }
        }

        ///回车代替tab
        $('input:text:first').focus();

        //如果有其他输入类型可以在此处加入
        var $target = $('input,button,select,hidden,checkbox,radio,file');

        $target.bind('keydown', function (e) {

            var key = e.which;

            if (key == 13) {

                e.preventDefault();

                var nxtIdx = $target.index(this) + 1;

                if ($target.eq(nxtIdx).attr("type") == "submit") {

                    $target.eq(nxtIdx).click();

                } else {

                    $target.eq(nxtIdx).focus();

                }

            }

        });


    } catch (e) {
        alert(e);
    }
}
/*
自动给控件赋值
*/
function SetWebControlsCheckBox(data) {
    try {
        for (var key in data) {
            var id = $('#' + key);
            if (id.attr('id')) {
                var value = $.trim(data[key]).replace("&nbsp;", "").replace(/</g, "<").replace(/>/, ">");
                var type = id.attr('type');
                switch (type) {
                    case "checkbox":
                        if (value == "true") {
                            id.attr("checked", 'checked');
                        } else {
                            id.removeAttr("checked");
                        }
                        $('input').customInput();
                        break;
                    default:
                        id.val(value);
                        break;
                }
            }
        }

        ///回车代替tab
        $('input:text:first').focus();

        //如果有其他输入类型可以在此处加入
        var $target = $('input,button,select,hidden,checkbox,radio,file');

        $target.bind('keydown', function (e) {

            var key = e.which;

            if (key == 13) {

                e.preventDefault();

                var nxtIdx = $target.index(this) + 1;

                if ($target.eq(nxtIdx).attr("type") == "submit") {

                    $target.eq(nxtIdx).click();

                } else {

                    $target.eq(nxtIdx).focus();

                }

            }

        });


    } catch (e) {
        alert(e);
    }
}
function SetWebControlsNew(data) {
    try {
        for (var key in data) {
            var id = $('#' + key);
            if (id.attr('id')) {
                var value = $.trim(data[key]).replace("&nbsp;", "").replace(/</g, "<").replace(/>/, ">");
                var type = id.attr('type');
                switch (type) {
                    case "checkbox":
                        if (value == 1) {
                            //id.parent().parent().addClass("active");
                            id.click();
                        } else {
                            //id.parent().parent().removeClass("active");
                        }
                        //$('input').customInput();
                        break;
                    default:
                        id.val(value);
                        break;
                }
            }
        }

        ///回车代替tab
        $('input:text:first').focus();

        //如果有其他输入类型可以在此处加入
        var $target = $('input,button,select,hidden,checkbox,radio,file');

        $target.bind('keydown', function (e) {

            var key = e.which;

            if (key == 13) {

                e.preventDefault();

                var nxtIdx = $target.index(this) + 1;

                if ($target.eq(nxtIdx).attr("type") == "submit") {

                    $target.eq(nxtIdx).click();

                } else {

                    $target.eq(nxtIdx).focus();

                }

            }

        });


    } catch (e) {
        alert(e);
    }
}
function SetWebControlsNewCheckBox(data) {
    try {
        for (var key in data) {
            var id = $('#' + key);
            if (id.attr('id')) {
                var value = $.trim(data[key]).replace("&nbsp;", "").replace(/</g, "<").replace(/>/, ">");
                var type = id.attr('type');
                switch (type) {
                    case "checkbox":
                        if (value == "true") {
                            id.attr("checked", 'checked');
                        } else {
                            id.removeAttr("checked");
                        }
                        //$('input').customInput();
                        break;
                    default:
                        id.val(value);
                        break;
                }
            }
        }

        ///回车代替tab
        $('input:text:first').focus();

        //如果有其他输入类型可以在此处加入
        var $target = $('input,button,select,hidden,checkbox,radio,file');

        $target.bind('keydown', function (e) {

            var key = e.which;

            if (key == 13) {

                e.preventDefault();

                var nxtIdx = $target.index(this) + 1;

                if ($target.eq(nxtIdx).attr("type") == "submit") {

                    $target.eq(nxtIdx).click();

                } else {

                    $target.eq(nxtIdx).focus();

                }

            }

        });


    } catch (e) {
        alert(e);
    }
}
/*
自动给控件赋值、对Lable
*/
function SetWebLable(data) {
    for (var key in data) {
        var id = $('#' + key);
        if (id.attr('id')) {
            var value = $.trim(data[key]).replace("&nbsp;", "");
            id.text(value);
        }
        var type = id.attr('type');
        switch (type) {
            case "checkbox":
                if (value == 1) {
                    id.attr("checked", 'checked');
                } else {
                    id.removeAttr("checked");
                }
                $('input').customInput();
                break;
        }
    }
}
/**
* 获取搜索条件：返回JSON
* var parameter = GetParameterJson("搜索区域table的ID");
*/
function GetParameterJson(tableId) {
    var parameter = "";
    $("#" + tableId + " tr").find('td').find('input,select').each(function () {
        var pk_id = $(this).attr('id');
        var pk_value = $("#" + pk_id).val();
        parameter += '"' + pk_id + '"' + ':' + '"' + $.trim(pk_value) + '",';
    });
    parameter = parameter.substr(0, parameter.length - 1);
    return '{' + parameter + '}';
}
/**
* 获取动态table：键、值，返回JSON
* var GetTableData = GetTableDataJson("table的ID");
*/
function GetTableDataJson(tableId) {
    var item_Key_Value = "";
    var index = 1;
    var trjson = "";
    if ($(tableId + " tbody tr").length > 0) {
        $(tableId + " tbody tr").each(function () {
            var tdjson = "";
            $(this).find('td').find('input,select,textarea').each(function () {
                var pk_id = $(this).attr('id');
                var pk_value = "";
                if ($("#" + pk_id).attr('type') == "checkbox") {
                    if ($("#" + pk_id).attr("checked")) {
                        pk_value = "1";
                    } else {
                        pk_value = "0";
                    }
                } else {
                    pk_value = $("#" + pk_id).val();
                }
                var array = new Array();
                array = pk_id.split("➩"); //字符分割
                tdjson += '"' + array[0] + '"' + ':' + '"' + $.trim(pk_value) + '",';
            });
            tdjson = tdjson.substr(0, tdjson.length - 1);
            trjson += '{' + tdjson + '},';
        });
    } else {
        $(tableId + " tr").each(function () {
            var tdjson = "";
            $(this).find('td').find('input,select,textarea').each(function () {
                var pk_id = $(this).attr('id');
                var pk_value = "";
                if ($("#" + pk_id).attr('type') == "checkbox") {
                    if ($("#" + pk_id).attr("checked")) {
                        pk_value = "1";
                    } else {
                        pk_value = "0";
                    }
                } else {
                    pk_value = $("#" + pk_id).val();
                }
                var array = new Array();
                array = pk_id.split("➩"); //字符分割
                tdjson += '"' + array[0] + '"' + ':' + '"' + $.trim(pk_value) + '",';
            });
            tdjson = tdjson.substr(0, tdjson.length - 1);
            trjson += '{' + tdjson + '},';
        });
    }
    trjson = trjson.substr(0, trjson.length - 1);
    if (trjson == '{}') {
        trjson = "";
    }
    return '[' + trjson + ']';
}
/**
获取选中复选框值
值：1,2,3,4
**/
function CheckboxValue() {
    var reVal = '';
    $('[type = checkbox]').each(function () {
        if ($(this).prop("checked")) {//attr无效
            reVal += $(this).val() + ",";
        }
    });
    reVal = reVal.substr(0, reVal.length - 1);
    return reVal;
}
/**
文本框只允许输入数字
**/
function IsNumber(obj) {
    $("#" + obj).bind("contextmenu", function () {
        return false;
    });
    $("#" + obj).css('ime-mode', 'disabled');
    $("#" + obj).keypress(function (e) {
        if (e.which != 8 && e.which != 0 && (e.which < 48 || e.which > 57)) {
            return false;
        }
    });
}
/**
只能输入数字和小数点
**/
function IsMoney(obj) {
    $("#" + obj).bind("contextmenu", function () {
        return false;
    });
    $("#" + obj).css('ime-mode', 'disabled');
    $("#" + obj).bind("keydown", function (e) {
        var key = window.event ? e.keyCode : e.which;
        if (isFullStop(key)) {
            return $(this).val().indexOf('.') < 0;
        }
        return (isSpecialKey(key)) || ((isNumber(key) && !e.shiftKey));
    });
    function isNumber(key) {
        return key >= 48 && key <= 57;
    }
    function isSpecialKey(key) {
        return key == 8 || key == 46 || (key >= 37 && key <= 40) || key == 35 || key == 36 || key == 9 || key == 13;
    }
    function isFullStop(key) {
        return key == 190 || key == 110;
    }
}
/**
* 金额格式(保留2位小数)后格式化成金额形式
*/
function FormatCurrency(num) {
    num = num.toString().replace(/\$|\,/g, '');
    if (isNaN(num))
        num = "0";
    sign = (num == (num = Math.abs(num)));
    num = Math.floor(num * 100 + 0.50000000001);
    cents = num % 100;
    num = Math.floor(num / 100).toString();
    if (cents < 10)
        cents = "0" + cents;
    for (var i = 0; i < Math.floor((num.length - (1 + i)) / 3) ; i++)
        num = num.substring(0, num.length - (4 * i + 3)) + '' +
                num.substring(num.length - (4 * i + 3));
    return (((sign) ? '' : '-') + num + '.' + cents);
}
//保留两位小数    
//功能：将浮点数四舍五入，取小数点后2位   
function ToDecimal(x) {
    var f = parseFloat(x);
    if (isNaN(f)) {
        return 0;
    }
    f = Math.round(x * 100) / 100;
    return f;
}
/**
查找数组中是否存在某个值
arr:数组
val:对象值
**/
function ArrayExists(arr, val) {
    for (var i = 0; i < arr.length; i++) {
        if (arr[i] == val)
            return true;
    }
    return false;
}
/*弹出对话框begin========================================*/
/*关闭对话框*/
function closeDialog() {
    var index = top.layer.getFrameIndex(window.name); //得到当前iframe层的索引
    top.layer.close(index);
    return true;
}
function _closeDialog(index) {
    //var api = frameElement.api, W = api.opener;
    //api.close();
    //var index = top.layer.getFrameIndex(window.name); //获取窗口索引
    top.layer.close(index);
    return true;
}
function GetIframeIndex(index) {
    var wid = "layui-layer-iframe" + index;
    return wid;
}
/*
弹出对话框（带：确认按钮、取消按钮）
*/
function openDialog(url, _id, _title, _width, _height, callBackOK, callBackCancel) {
    //Loading(true);   
    //top.$.dialog({
    //    id: _id,
    //    width: _width,
    //    height: _height,
    //    max: false,
    //    min: false,
    //    lock: true,
    //    title: _title,
    //    resize: false,
    //    extendDrag: true,
    //    content: 'url:' + RootPath() + url,
    //    ok: function () {
    //        callBackOK(_id);
    //        return false;
    //    },
    //    cancel: function () {
    //        if (typeof (callBackCancel) != "function") {
    //            return true;
    //        }
    //        callBackCancel(_id);
    //        return false;
    //    },
    //    parent: IsNullOrEmpty(frameElement) ?  this : frameElement.api
    //});

    var height;
    if (_height < 200) {
        height = 200
    } else {
        height = _height;
    }
    var index = top.layer.open({
        skin: 'layui-layer-molv',//layui-layer-lan
        type: 2,
        title: _title,
        maxmin: true,//允许放大缩小
        btn: ['保存', '关闭'],
        closeBtn: 1,
        shade: [0.6],
        area: [_width + 'px', height + 'px'],
        offset: 'auto',
        success: function (layero, index) {
        },
        yes: function (index, layero) {
            var iframeWin = top.window[layero.find('iframe')[0]['name']];
            callBackOK(iframeWin, index);
        },
        cancel: function (index) {
            if (typeof (callBackCancel) != "function") {
                return true;
            }
            callBackCancel(index);
        },
        end: function () {
            if (typeof (callBackCancel) != "function") {
                return true;
            }
            callBackCancel();
        },
        content: [url, 'yes'], //iframe的url，no代表不显示滚动条

    });
    //top.layer.iframeAuto(index);//火狐和IE显示效果有bug，不使用
}

/*
弹出对话框（带：保存并发起按钮、确认按钮、取消按钮） ssk add 2016/3/29
*/
//function openDialogStartFlow(url, _id, _title, _width, _height, callBackOK, callBackOKAndStartFlow, callBackCancel) {
//    Loading(true);
//    top.$.dialog({
//        id: _id,
//        width: _width,
//        height: _height,
//        max: false,
//        min: false,
//        lock: true,
//        title: _title,
//        resize: false,
//        extendDrag: true,
//        content: 'url:' + RootPath() + url,
//        ok: function () {
//            callBackOK(_id);
//            return false;
//        },
//        button: [
//      {
//          name: '保存并发起',
//          callback: function () {
//              callBackOKAndStartFlow(_id, false);
//              return false;
//          }
//      }
//        ],
//        cancel: function () {
//            if (typeof (callBackCancel) != "function") {
//                return true;
//            }
//            callBackCancel(_id);
//            return false;
//        },
//        parent: IsNullOrEmpty(frameElement) ? this : frameElement.api
//    });
//}
//'保存', '关闭', '保存并发起'


function openDialogBtnByName(url, _id, _title, _width, _height, btnName, callBackOK) {
    var height;
    if (_height < 200) {
        height = 200
    } else {
        height = _height;
    }
    var index = top.layer.open({
        skin: 'layui-layer-molv',//layui-layer-lan
        type: 2,
        title: _title,
        maxmin: true,//允许放大缩小
        btn: [btnName],
        closeBtn: 1,
        shade: [0.6],
        area: [_width + 'px', height + 'px'],
        offset: 'auto',
        success: function (layero, index) {
        },
        yes: function (index, layero) {
            var iframeWin = top.window[layero.find('iframe')[0]['name']];
            callBackOK(iframeWin, index);
        },
        content: [url, 'yes'], //iframe的url，no代表不显示滚动条
    });
}

function openDialogThreeBtn(url, _id, _title, _width, _height, btnOne, btnTwo, btnThree, callBackOKAndStartFlow, callBackOK, callBackCancel) {
    var height;
    if (_height < 200) {
        height = 200
    } else {
        height = _height;
    }
    var index = top.layer.open({
        skin: 'layui-layer-molv',//layui-layer-lan
        type: 2,
        title: _title,
        maxmin: true,//允许放大缩小
        btn: [btnOne, btnTwo, btnThree],
        closeBtn: 1,
        shade: [0.6],
        area: [_width + 'px', height + 'px'],
        offset: 'auto',
        success: function (layero, index) {
        },
        yes: function (index, layero) {
            var iframeWin = top.window[layero.find('iframe')[0]['name']];
            callBackOK(iframeWin, index);
        },
        btn2: function (index, layero) {

        },
        btn3: function (index, layero) {
            var iframeWin = top.window[layero.find('iframe')[0]['name']];
            callBackOKAndStartFlow(iframeWin, index);
            return false;//不直接关闭窗口
        },
        content: [url, 'yes'], //iframe的url，no代表不显示滚动条
    });
}
function openDialogStartFlow(url, _id, _title, _width, _height, callBackOKAndStartFlow, callBackOK, callBackCancel) {
    var height;
    if (_height < 200) {
        height = 200
    } else {
        height = _height;
    }
    var index = top.layer.open({
        skin: 'layui-layer-molv',//layui-layer-lan
        type: 2,
        title: _title,
        maxmin: true,//允许放大缩小
        btn: ['保存', '关闭', '保存并发起'],
        closeBtn: 1,
        shade: [0.6],
        area: [_width + 'px', height + 'px'],
        offset: 'auto',
        success: function (layero, index) {
        },
        yes: function (index, layero) {
            var iframeWin = top.window[layero.find('iframe')[0]['name']];
            callBackOK(iframeWin, index);
        },
        btn2: function (index, layero) {
            //if (typeof (callBackCancel) != "function") {
            //  return true;//直接关闭窗口
            //}
            //var iframeWin = top.window[layero.find('iframe')[0]['name']];
            //callBackCancel(iframeWin, index);
        },
        btn3: function (index, layero) {
            var iframeWin = top.window[layero.find('iframe')[0]['name']];
            callBackOKAndStartFlow(iframeWin, index);
            return false;//不直接关闭窗口
        },
        //cancel: function (index) {
        //    if (typeof (callBackCancel) != "function") {
        //        return true;
        //    }
        //    callBackCancel(index);
        //},
        //end: function () {
        //    if (typeof (callBackCancel) != "function") {
        //        return true;
        //    }
        //    callBackCancel();
        //},
        content: [url, 'yes'], //iframe的url，no代表不显示滚动条
    });
}
/*
弹出对话框（带：保存按钮、保存并关闭、关闭按钮）
*/
function openSaveDialog(url, _id, _title, _width, _height, callBack) {
    Loading(true);
    top.$.dialog({
        id: _id,
        width: _width,
        height: _height,
        max: false,
        min: false,
        lock: true,
        title: _title,
        resize: false,
        extendDrag: true,
        content: 'url:' + RootPath() + url,
        ok: function () {

            callBack(_id, true);
            return false;

        },
        cancel: true,
        okVal: "保存并关闭",
        cancelVal: "关闭",
        button: [
       {
           name: '保存',
           callback: function () {
               callBack(_id, false);
               return false;
           }

       }
        ],
        parent: IsNullOrEmpty(frameElement) ? this : frameElement.api

    });

}
function openDialogNoCancel(url, _id, _title, _width, _height, callBack) {
    Loading(true);
    top.$.dialog({
        id: _id,
        width: _width,
        height: _height,
        max: false,
        min: false,
        lock: true,
        title: _title,
        resize: false,
        extendDrag: true,
        content: 'url:' + RootPath() + url,
        ok: function () {
            callBack(_id);
            return false;
        },
        cancel: false,
        parent: IsNullOrEmpty(frameElement) ? this : frameElement.api
    });
}
/*
最大化弹出对话框（带：确认按钮、取消按钮）
*/
function FullopenDialog(url, _id, _title, callBack) {
    var _width = 900;
    var _height = 600;
    var index = top.layer.open({
        id: _id,
        skin: 'layui-layer-molv',//layui-layer-lan
        type: 2,
        title: _title,
        maxmin: true,//允许放大缩小
        btn: ['保存', '关闭'],
        closeBtn: 1,
        shade: [0.6],
        area: [_width + 'px', _height + 'px'],
        offset: 'auto',
        yes: function (index, layero) {
            debugger
            var iframeWin = top.window[layero.find('iframe')[0]['name']];
            callBack(iframeWin, index);
        },
        content: [url, 'yes'], //iframe的url，no代表不显示滚动条
    });
    //top.layer.iframeAuto(index);
    top.layer.full(index);//弹出即最大化
}

function FullopenDialogGoList(url, _id, _title, callBack) {
    var _width = 900;
    var _height = 600;
    var index = top.layer.open({
        skin: 'layui-layer-molv',//layui-layer-lan
        type: 2,
        title: _title,
        maxmin: true,//允许放大缩小
        btn: ['回主界面刷新列表'],
        closeBtn: 1,
        shade: [0.6],
        area: [_width + 'px', _height + 'px'],
        offset: 'auto',
        yes: function (index, layero) {
            var iframeWin = top.window[layero.find('iframe')[0]['name']];
            top.layer.close(index);
            callBack(iframeWin, index);
        },
        content: [url, 'yes'], //iframe的url，no代表不显示滚动条
    });
    top.layer.full(index);//弹出即最大化
}
/*
弹出对话框（没按钮）
*/
function Dialog(url, _id, _title, _width, _height) {
    var index = top.layer.open({
        skin: 'layui-layer-molv',
        type: 2,
        title: _title,
        maxmin: true,//允许放大缩小
        closeBtn: 1,
        shade: [0.6],
        area: [_width + 'px', _height + 'px'],
        offset: 'auto',
        content: [url, 'yes'], //iframe的url，no代表不显示滚动条
    });
    //top.layer.iframeAuto(index);
}
function nsDialog(url, _id, _title, _width, _height) {
    var index = top.layer.open({
        skin: 'layui-layer-molv',
        type: 2,
        title: _title,
        maxmin: true,//允许放大缩小
        closeBtn: 1,
        shade: [0.6],
        area: [_width + 'px', _height + 'px'],
        offset: 'auto',
        content: [url, 'no'], //iframe的url，no代表不显示滚动条
    });
    //top.layer.iframeAuto(index);
}
//最大化，不带保存按钮
function OpenFullDialog(url, _id, _title) {
    var index = top.layer.open({
        skin: 'layui-layer-molv',
        type: 2,
        title: _title,
        maxmin: true,//允许放大缩小
        closeBtn: 1,
        shade: [0.6],
        offset: 'auto',
        content: [url, 'yes'], //iframe的url，no代表不显示滚动条
    });
    top.layer.full(index);//弹出即最大化
}
function lcDialog(url, _id, _title, _width, _height, callBackCancel) {
    var index = top.layer.open({
        skin: 'layui-layer-molv',
        type: 2,
        title: _title,
        maxmin: true,//允许放大缩小
        closeBtn: 1,
        shade: [0.6],
        area: [_width + 'px', _height + 'px'],
        offset: 'auto',
        end: function () {
            if (typeof (callBackCancel) != "function") {
                return true;
            }
            callBackCancel();
        },
        content: [url, 'yes'], //iframe的url，no代表不显示滚动条
    });
    //top.layer.iframeAuto(index);
}
//function FileViewDialog(_html, _id, _title, _width, _height) {
//    var index = top.layer.open({
//        skin: 'layui-layer-molv',
//        type: 1,
//        title: _title,
//        maxmin: true,//允许放大缩小
//        shade: [0.6],
//        area: [_width + 'px', _height + 'px'],
//        offset: 'auto', //右下角弹出
//        content: _html,
//    });
//    //top.layer.iframeAuto(index);
//}
/*
最大化弹出对话框（没按钮）
*/
function FullDialog(url, _id, _title, _width, _height, callBackCancel) {
    var index = top.layer.open({
        id: _id,
        skin: 'layui-layer-molv',
        type: 2,
        title: _title,
        maxmin: true,//允许放大缩小
        closeBtn: 1,
        shade: [0.6],
        area: [_width + 'px', _height + 'px'],
        offset: 'auto',
        end: function () {
            if (typeof (callBackCancel) != "function") {
                return true;
            }
            callBackCancel();
        },
        content: [url, 'yes'], //iframe的url，no代表不显示滚动条
    });
    //top.layer.iframeAuto(index);
    top.layer.full(index);//弹出即最大化
}
/*
弹出查询
*/
function QueryDialog(url, _id, _title, _width, _height, _callBack) {
    Loading(true);
    top.$.dialog({
        id: _id,
        width: _width,
        height: _height,
        max: false,
        min: false,
        lock: true,
        title: _title,
        content: 'url:' + RootPath() + url,
        button: [
            {
                name: '查 询',
                callback: function () {
                    _callBack(_id);
                    return false;
                }
            },
            {
                name: '取 消'
            }
        ],
        parent: IsNullOrEmpty(frameElement) ? this : frameElement.api
    });
}
/*
弹出对话框
*/
function MessageDialog(_html, _id, _title, _width, _height, _callBack) {
    top.$.dialog({
        id: _id,
        width: _width,
        height: _height,
        max: false,
        min: false,
        title: _title,
        content: _html,
        ok: function () {
            var data = eval("(" + top.GetParameterJson(_id) + ")");
            _callBack(data);
            return false;
        },
        cancel: true,
        parent: IsNullOrEmpty(frameElement) ? this : frameElement.api
    });
}
/*
弹出打印网页
*/
function PrintDialog(url, _id, _title, _width, _height, callBackOK, callBackCancel) {
    var height;
    if (_height < 200) {
        height = 200
    } else {
        height = _height;
    }
    var index = top.layer.open({
        skin: 'layui-layer-molv',//layui-layer-lan
        type: 2,
        title: _title,
        maxmin: true,//允许放大缩小
        btn: ['打印', '关闭'],
        closeBtn: 1,
        shade: [0.6],
        area: [_width + 'px', height + 'px'],
        offset: 'auto',
        success: function (layero, index) {
        },
        yes: function (index, layero) {
            var iframeWin = top.window[layero.find('iframe')[0]['name']];
            callBackOK(iframeWin, index);
        },
        cancel: function (index) {
            if (typeof (callBackCancel) != "function") {
                return true;
            }
            callBackCancel(index);
        },
        end: function () {
            if (typeof (callBackCancel) != "function") {
                return true;
            }
            callBackCancel();
        },
        content: [url, 'yes'], //iframe的url，no代表不显示滚动条

    });
}

/*打开网页 window.open
/*url:          表示请求路径
/*windowname:   定义页名称
/*width:        宽度
/*height:       高度
---------------------------------------------------*/
function OpenWindow(url, title, w, h) {
    var width = w;
    var height = h;
    var left = ($(window).width() - width) / 2;
    var top = ($(window).height() - height) / 2;
    window.open(RootPath() + url, title, 'height=' + height + ', width=' + width + ', top=' + top + ', left=' + left + ', toolbar=no, menubar=no, scrollbars=no, resizable=no, location=no, status=no, titlebar=yes, alwaysRaised=yes');
}

/**
短暂提示
msg: 显示消息
time：停留时间
type：类型 >1：成功，<1：失败，其他：警告
**/
function tipDialog(msg, time, type) {
    //var msg = "<div class='ui_alert_tip'>" + msg + "</div>";
    //if (type >= 1) {
    //    top.$.dialog.tips(msg, time, 'succ.png');
    //} else if (type == -1) {
    //    top.$.dialog.tips(msg, time, 'fail.png');
    //} else if (type == 0) {
    //    top.$.dialog.tips(msg, time, 'fail.png');
    //} else {
    //    top.$.dialog.tips(msg, time, 'i.png');
    //}
    //var title = "提示";
    //if (type >= 1) {
    //    top.toastr.success(msg, title);
    //} else if (type == -1) {
    //    top.toastr.error(msg, title);
    //} else if (type == 0) {
    //    //top.toastr.warning(msg, title);
    //    top.toastr.error(msg, title);
    //} else {
    //    top.toastr.info(msg, title);
    //}
    if (type >= 1) {
        top.layer.msg(msg, { icon: 1 });
    } else if (type == -1) {
        top.layer.msg(msg, { icon: 2 });
    } else if (type == 0) {
        //top.layer.msg(msg, { icon: 2 });
        top.layer.msg(msg, { icon: 2 });
    } else {
        top.layer.msg(msg, { icon: 0 });
    }
}
/*
警告消息
msg: 显示消息
type：类型 >1：成功，<1：失败，其他：警告
*/
function alertDialog(msg, type) {
    debugger
    //var msg = "<div class='ui_alert'>" + msg + "</div>";
    //var icon = "";
    //if (type >= 1) {
    //    icon = "succ.png";
    //} else if (type === -1) {
    //    icon = "fail.png";
    //} else {
    //    icon = "i.png";
    //}
    //top.$.dialog({
    //    id: "alertDialog",
    //    icon: icon,
    //    content: msg,
    //    title: "提示",
    //    ok: function () {
    //        return true;
    //    },
    //    parent: IsNullOrEmpty(frameElement) ? this : frameElement.api
    //});
    var _title = "提示";
    if (type >= 1) {
        top.layer.alert(msg, { icon: 1, title: _title, skin: 'layui-layer-molv' });
    } else if (type == -1) {
        var index = layer.open({
            title: '提示'
            , content: msg
        });
        layer.full(index);
        //var index = top.layer.open({
        //    title: '提示'
        //    , content: msg
        //});
        //top.layer.full(index);
        //top.layer.alert(msg, { icon: 2, title: _title, skin: 'layui-layer-molv' });
        
    } else {
        top.layer.alert(msg, { icon: 0, title: _title, skin: 'layui-layer-molv' });
    }
}
/*
确认对话框
*/
function confirmDialog(_title, msg, callBack) {
    //var msg = "<div class='ui_alert'>" + msg + "</div>";
    //top.$.dialog({
    //    id: "confirmDialog",
    //    lock: true,
    //    icon: "hits.png",
    //    content: msg,
    //    title: _title,
    //    ok: function () {
    //        callBack(true);
    //        return true;
    //    },
    //    cancel: function () {
    //        callBack(false);
    //        return true;
    //    },
    //    parent: IsNullOrEmpty(frameElement) ? this : frameElement.api
    //});
    top.layer.confirm(msg, {
        title: _title,
        skin: 'layui-layer-molv',
        btn: ['确定', '取消'] //按钮
    }, function (index) {
        top.layer.close(index);
        callBack(true);
        return true;
    }, function () {
        callBack(false);
        return true;
    });
}

/*弹出对话框end========================================*/
/***
 * 自动关闭弹出内容提示
timeOut : 4000,				//提示层显示的时间
msg : "恭喜你!你已成功操作此插件，谢谢使用！",			//显示的消息
type : "success"//提示类型（1、success 2、error 3、warning）
***/
function TipMsg(msg, timeOut, type) {
    $(".tip_container").remove();
    var bid = parseInt(Math.random() * 100000);
    $("body").prepend('<div id="tip_container' + bid + '" class="container tip_container"><div id="tip' + bid + '" class="mtip"><span id="tsc' + bid + '"></span></div></div>');
    var $this = $(this);
    var $tip_container = $("#tip_container" + bid);
    var $tip = $("#tip" + bid);
    var $tipSpan = $("#tsc" + bid);
    //先清楚定时器
    clearTimeout(window.timer);
    //主体元素绑定事件
    $tip.attr("class", type).addClass("mtip");
    $tipSpan.html(msg);
    $tip_container.slideDown(300);
    //提示层隐藏定时器
    window.timer = setTimeout(function () {
        $tip_container.slideUp(300);
        $(".tip_container").remove();
    }, timeOut);
    //鼠标移到提示层时清除定时器
    $tip_container.live("mouseover", function () {
        clearTimeout(window.timer);
    });
    //鼠标移出提示层时启动定时器
    $tip_container.live("mouseout", function () {
        window.timer = setTimeout(function () {
            $tip_container.slideUp(300);
            $(".tip_container").remove();
        }, timeOut);
    });
    $("#tip_container" + bid).css("left", ($(window).width() - $("#tip_container" + bid).width()) / 2);
}


/*
验证是否为空
*/
function IsNullOrEmpty(str) {
    var isOK = false;
    if (str == undefined || str == "" || str == 'null') {
        isOK = true;
    }
    return isOK;
}
function IsDelData(id) {
    var isOK = true;
    if (id == undefined || id == "" || id == 'null' || id == 'undefined') {
        isOK = false;
        tipDialog('您没有选中任何项,请您选中后再操作。', 4, 'warning');
    }
    return isOK;
}
function IsChecked(id) {
    var isOK = true;
    if (id == undefined || id == "" || id == 'null' || id == 'undefined') {
        isOK = false;
        tipDialog('您没有选中任何项,请您选中后再操作。', 4, 'warning');
    } else if (id.split(",").length > 1) {
        isOK = false;
        tipDialog('很抱歉,一次只能选择一条记录。', 4, 'warning');
    }
    return isOK;
}

function IsCheckedFS(id) {
    var isOK = true;
    if (id == undefined || id == "" || id == 'null' || id == 'undefined') {
        isOK = false;
        tipDialog('您没有选中任何项,请您选中后再操作。', 4, 'warning');
    } 
    return isOK;
}
function IsCheckedToRemark(id, tips) {
    var isOK = true;
    if (id == undefined || id == "" || id == 'null' || id == 'undefined') {
        isOK = false;
        tipDialog(tips, 4, 'warning');
    } else if (id.split(",").length > 1) {
        isOK = false;
        tipDialog('很抱歉,一次只能选择一条记录。', 4, 'warning');
    }
    return isOK;
}
/*鼠标右击菜单begin========================================*/
var getOffset = {
    top: function (obj) {
        return obj.offsetTop + (obj.offsetParent ? arguments.callee(obj.offsetParent) : 0);
    },
    left: function (obj) {
        return obj.offsetLeft + (obj.offsetParent ? arguments.callee(obj.offsetParent) : 0);
    }
};
function LoadrightMenu(element) {
    var oMenu = $('.rightMenu');
    $(document).click(function () {
        oMenu.hide();
    });
    $(document).mousedown(function (e) {
        if (3 == e.which) {
            oMenu.hide();
        }
    });
    var aUl = oMenu.find("ul");
    var aLi = oMenu.find("li");
    var showTimer = hideTimer = null;
    var i = 0;
    var maxWidth = maxHeight = 0;
    var aDoc = [document.documentElement.offsetWidth, document.documentElement.offsetHeight];
    oMenu.hide();
    for (i = 0; i < aLi.length; i++) {
        //为含有子菜单的li加上箭头
        aLi[i].getElementsByTagName("ul")[0] && (aLi[i].className = "sub");
        //鼠标移入
        aLi[i].onmouseover = function () {
            var oThis = this;
            var oUl = oThis.getElementsByTagName("ul");
            //鼠标移入样式
            oThis.className += " active";
            //显示子菜单
            if (oUl[0]) {
                clearTimeout(hideTimer);
                showTimer = setTimeout(function () {
                    for (i = 0; i < oThis.parentNode.children.length; i++) {
                        oThis.parentNode.children[i].getElementsByTagName("ul")[0] &&
						(oThis.parentNode.children[i].getElementsByTagName("ul")[0].style.display = "none");
                    }
                    oUl[0].style.display = "block";
                    oUl[0].style.top = oThis.offsetTop + "px";
                    oUl[0].style.left = oThis.offsetWidth + "px";

                    //最大显示范围					
                    maxWidth = aDoc[0] - oUl[0].offsetWidth;
                    maxHeight = aDoc[1] - oUl[0].offsetHeight;

                    //防止溢出
                    maxWidth < getOffset.left(oUl[0]) && (oUl[0].style.left = -oUl[0].clientWidth + "px");
                    maxHeight < getOffset.top(oUl[0]) && (oUl[0].style.top = -oUl[0].clientHeight + oThis.offsetTop + oThis.clientHeight + "px");
                }, 300);
            }
        };
        //鼠标移出	
        aLi[i].onmouseout = function () {
            var oThis = this;
            var oUl = oThis.getElementsByTagName("ul");
            //鼠标移出样式
            oThis.className = oThis.className.replace(/\s?active/, "");

            clearTimeout(showTimer);
            hideTimer = setTimeout(function () {
                for (i = 0; i < oThis.parentNode.children.length; i++) {
                    oThis.parentNode.children[i].getElementsByTagName("ul")[0] &&
					(oThis.parentNode.children[i].getElementsByTagName("ul")[0].style.display = "none");
                }
            }, 300);
        };
    }
    //自定义右键菜单
    $(element).bind("contextmenu", function (event) {
        var myevent = event || window.event;
        oMenu.show();
        oMenu.css('top', myevent.clientY + "px");
        oMenu.css('left', myevent.clientX + "px");
        //最大显示范围
        maxWidth = aDoc[0] - oMenu.width();
        maxHeight = aDoc[1] - oMenu.height();
        //防止菜单溢出
        if (oMenu.offset().top > maxHeight) {
            oMenu.css('top', maxHeight + "px");
        }
        if (oMenu.offset().left > maxWidth) {
            oMenu.css('left', maxWidth + "px");
        }
        return false;
    }).bind("click", function () {
        oMenu.hide();
    });
}
/*鼠标右击菜单end========================================*/
/*自定义复选框css  begin========================================*/
$(document).ready(function () {
    $.fn.extend({

        customInput: function () {

            return $('input').each(function () {
                if ($(this).is('[type=checkbox],[type=radio]')) {
                    var input = $(this);
                    // 使用输入的ID得到相关的标签
                    var label = $('label[for=' + input.attr('id') + ']');
                    // 包裹在一个div输入+标签
                    input.add(label).wrapAll('<div class="custom-' + input.attr('type') + '"></div>');
                    //绑定自定义事件，触发它，绑定点击，焦点，模糊事件				
                    input.bind('updateState', function () {
                        input.is(':checked') ? label.addClass('checked') : label.removeClass('checked checkedHover checkedFocus');
                    })
                    .trigger('updateState')
                    .click(function () {
                        input.is(':checked') ? input.attr("checked", 'checked') : input.removeAttr("checked");
                        $('input[name=' + $(this).attr('name') + ']').trigger('updateState');
                    })
                    .focus(function () {
                        label.addClass('focus');
                        if (input.is(':checked')) { $(this).addClass('checkedFocus'); }
                    })
                    .blur(function () { label.removeClass('focus checkedFocus'); });
                }
            });

        }
    });

    $('.form').customInput();
});

/*自定义复选框css  end========================================*/

//自动补全表格
var IndetableRow_autocomplete = 0;
var scrollTopheight = 0;
function autocomplete(Objkey, width, height, data, callBack) {
    if ($('#' + Objkey).attr('readonly') == 'readonly') {
        return false;
    }
    if ($('#' + Objkey).attr('disabled') == 'disabled') {
        return false;
    }
    IndetableRow_autocomplete = 0;
    scrollTopheight = 0;
    var X = $("#" + Objkey).offset().top;
    var Y = $("#" + Objkey).offset().left;
    $("#div_gridshow").html("");
    if ($("#div_gridshow").attr("id") == undefined) {
        $('body').append('<div id="div_gridshow" style="overflow: auto;z-index: 1000;border: 1px solid #A8A8A8;width:' + width + ';height:' + height + ';position: absolute; background-color: #fff; display: none;"></div>');
    } else {
        $("#div_gridshow").height(height);
        $("#div_gridshow").width(width);
    }
    var sbhtml = '<table class="grid" style="width: 100%;">';
    if (data != "") {
        sbhtml += '<tbody>' + data + '</tbody>';
    } else {
        sbhtml += '<tbody><tr><td style="color:red;text-align:center;width:' + width + ';">没有找到您要的相关数据！</td></tr></tbody>';
    }
    sbhtml += '</table>';
    $("#div_gridshow").html(sbhtml);
    $("#div_gridshow").css("left", Y).css("top", X + $('#' + Objkey).height()).show();
    $("#div_gridshow .grid td").css("border-left", "none").css("padding-left", "2px");
    if (data != "") {
        $("#div_gridshow").find('tbody tr').each(function (r) {
            if (r == 0) {
                $(this).addClass('selected');
            }
        });
    }
    $("#div_gridshow").find('tbody tr').click(function () {
        var parameter = "";
        $(this).find('td').each(function (i) {
            parameter += '"' + $(this).attr('id') + '"' + ':' + '"' + $.trim($(this).text()) + '",';
        });
        if ($('#' + Objkey).attr('readonly') == 'readonly') {
            return false;
        }
        if ($('#' + Objkey).attr('disabled') == 'disabled') {
            return false;
        }
        callBack(JSON.parse('{' + parameter.substr(0, parameter.length - 1) + '}'));
        $("#div_gridshow").hide();
    });
    $("#div_gridshow").find('tbody tr').hover(function () {
        $(this).addClass("selected");
    }, function () {
        $(this).removeClass("selected");
    });
    //任意键关闭
    document.onclick = function (e) {
        var e = e ? e : window.event;
        var tar = e.srcElement || e.target;
        if (tar.id != 'div_gridshow') {
            if ($(tar).attr("id") == 'div_gridshow' || $(tar).attr("id") == Objkey) {
                $("#div_gridshow").show();
            } else {
                $("#div_gridshow").hide();
            }
        }
    };
}
//方向键上,方向键下,回车键
function autocompletekeydown(Objkey, callBack) {
    $("#" + Objkey).keydown(function (e) {
        switch (e.keyCode) {
            case 38: // 方向键上
                if (IndetableRow_autocomplete > 0) {
                    IndetableRow_autocomplete--;
                    $("#div_gridshow").find('tbody tr').removeClass('selected');
                    $("#div_gridshow").find('tbody tr').each(function (r) {
                        if (r == IndetableRow_autocomplete) {
                            scrollTopheight -= 22;
                            $("#div_gridshow").scrollTop(scrollTopheight);
                            $(this).addClass('selected');
                        }
                    });
                }
                break;
            case 40: // 方向键下
                var tindex = $("#div_gridshow").find('tbody tr').length - 1;
                if (IndetableRow_autocomplete < tindex) {
                    IndetableRow_autocomplete++;
                    $("#div_gridshow").find('tbody tr').removeClass('selected');
                    $("#div_gridshow").find('tbody tr').each(function (r) {
                        if (r == IndetableRow_autocomplete) {
                            scrollTopheight += 22;
                            $("#div_gridshow").scrollTop(scrollTopheight);
                            $(this).addClass('selected');
                        }
                    });
                }
                break;
            case 13:  //回车键
                var parameter = "";
                $("#div_gridshow").find('tbody tr').each(function (r) {
                    if (r == IndetableRow_autocomplete) {
                        $(this).find('td').each(function (i) {
                            parameter += '"' + $(this).attr('id') + '"' + ':' + '"' + $.trim($(this).text()) + '",';
                        });
                    }
                });
                if ($('#' + Objkey).attr('readonly') == 'readonly') {
                    return false;
                }
                if ($('#' + Objkey).attr('disabled') == 'disabled') {
                    return false;
                }
                callBack(JSON.parse('{' + parameter.substr(0, parameter.length - 1) + '}'));
                $("#div_gridshow").hide();
                break;
            default:
                break;
        }
    });
}
/**
树下拉框
Objkey:          ID
width：          宽度
height：         高度
data：           数据
**/
function comboBoxTree(Objkey, height) {
    top.$(".ui_state_highlight").focus();
    var width = $("#" + Objkey).parent().width() - 1;
    $("#" + Objkey).css('ime-mode', 'disabled');
    $("#" + Objkey).bind("contextmenu", function () { return false; });
    $("#" + Objkey).keypress(function (e) { return false; });
    if ($('#' + Objkey).attr('readonly') == 'readonly') { return false; }
    if ($('#' + Objkey).attr('disabled') == 'disabled') { return false; }
    var X = $("#" + Objkey).offset().top - 1;
    var Y = $("#" + Objkey).offset().left - 1;
    var comboBoxTree = "comboBoxTree" + Objkey;
    if ($("#" + comboBoxTree).attr("id") == undefined) {
        $('body').append('<div id="' + comboBoxTree + '" style="overflow: auto;border: 1px solid #ccc;border-top:none;width:' + width + 'px;height:' + height + ';position: absolute; background-color: #fff; display: none;"></div>');
    }
    $("#" + comboBoxTree).css("left", Y + 1).css("top", X + $("#" + Objkey).height() + 15).css("z-index", "99").slideDown(100);
    //任意键关闭
    document.onclick = function (e) {
        var e = e ? e : window.event;
        var tar = e.srcElement || e.target;
        if (tar.id != '' + comboBoxTree + '') {
            if ($(tar).hasClass("bbit-tree-ec-icon")) {
                return false;
            }
            if ($(tar).attr("id") == Objkey) {
                return false;
            } else {
                $("#" + comboBoxTree).slideUp(100);
            }
        }
    };
}
/*删除数据
/*url:        表示请求路径
/*parm：      条件参数
--------------------------------------------------*/
function delConfirm(url, parm, msg) {
    confirmDialog("提示", msg, function (r) {
        if (r) {
            Loading(true, "正在删除数据...");
            window.setTimeout(function () {
                AjaxJson(url, parm, function (data) {
                    tipDialog(data.Message, 3, data.Code);
                    if (data.Code > 0) {
                        windowload();
                    }
                });
            }, 200);
        }
    });
}

function delConfig(url, parm, count) {
    if (count == undefined) {
        count = 1;
    }
    confirmDialog("提示", "注：您确定要删除 " + count + " 笔记录？", function (r) {
        if (r) {
            Loading(true, "正在删除数据...");
            window.setTimeout(function () {
                AjaxJson(url, parm, function (data) {
                    tipDialog(data.Message, 3, data.Code);
                    if (data.Code > 0) {
                        windowload();
                    }
                });
            }, 200);
        }
    });
}
function delConfigSubgrid(url, parm, count) {
    if (count == undefined) {
        count = 1;
    }
    confirmDialog("提示", "注：您确定要删除 " + count + " 笔记录？", function (r) {
        if (r) {
            Loading(true, "正在删除数据...");
            window.setTimeout(function () {
                AjaxJson(url, parm, function (data) {
                    tipDialog(data.Message, 3, data.Code);
                    if (data.Code > 0) {
                        windowloadSubgrid();
                    }
                });
            }, 200);
        }
    });
}
function delreportConfig(url, parm, count, urlform, ppid) {
    if (count == undefined) {
        count = 1;
    }
    confirmDialog("提示", "注：您确定要删除 " + count + " 笔记录？", function (r) {
        if (r) {
            Loading(true, "正在删除数据...");
            window.setTimeout(function () {
                AjaxJson(url, parm, function (data) {
                    tipDialog(data.Message, 3, data.Code);
                    AjaxJson(urlform, { KeyValue: ppid }, function (data) {
                        data['start_date'] = formatDate(data['start_date'], 'yyyy-MM-dd');
                        data['end_date'] = formatDate(data['end_date'], 'yyyy-MM-dd');
                        data['baseline_start_date'] = formatDate(data['baseline_start_date'], 'yyyy-MM-dd');
                        data['baseline_end_date'] = formatDate(data['baseline_end_date'], 'yyyy-MM-dd');
                        SetWebControls(data);
                    });
                    if (data.Code > 0) {
                        windowload();
                        top.frames[tabiframeId()].windowload();
                    }
                });
            }, 200);
        }
    });
}
function examineConfig(url, parm, count) {
    confirmDialog("提示", "注：您确定要审批这条计划？", function (r) {
        if (r) {
            Loading(true, "正在处理数据...");
            window.setTimeout(function () {
                AjaxJson(url, parm, function (data) {
                    tipDialog(data.Message, 3, data.Code);
                    if (data.Code > 0) {
                        windowload();
                    }
                });
            }, 200);
        }
    });
}
/*公共导出Excel，将表格数据取出来。在导出Excel
obj:表格对象ID
fileName：导出Excel文件名
*/
function GetDeriveExcel(obj, fileName) {
    var column = $(obj).pqGrid("option", "colModel");//获取表格表头
    var data = GetPqGridSelectedRowValue("#grid_paging");
    if (data == "") {
        data = $(obj).pqGrid("option", "dataModel").data;//获取表格数据
    }
    confirmDialog("提示", "注：您确定要导出 " + data.length + " 笔记录？", function (r) {
        if (r) {
            var postData = {
                JsonColumn: JSON.stringify(column),
                JsonData: JSON.stringify(data)
            };
            getAjax("/Utility/InsertData", postData, function (data) {
                Loading(false);
            });
            var parm = '/Utility/GetDeriveExcel?fileName=' + escape(fileName);
            location.href = parm;
        }
    });
}
/*绑定数据字典下拉框
ControlId:控件ID
Code:分类编码
Memo:默认显示
*/
function BindDropItem(ControlId, Code, Memo) {
    $(ControlId).html("");
    if (!IsNullOrEmpty(Memo)) {
        $(ControlId).append("<option value=''>" + Memo + "</option>");
    }
    getAjax('/CommonModule/DataDictionary/BinDingItemsJson', { Code: Code }, function (data) {
        var itemjson = eval("(" + data + ")");
        $.each(itemjson, function (i) {
            $(ControlId).append($("<option></option>").val(itemjson[i].Code).html(itemjson[i].FullName));
        });
        Loading(false);
    });
}
/*绑定下拉框
ControlId:控件ID
Memo:默认显示
*/
function JsonBindDrop(ControlId, Memo, DataJson) {
    $(ControlId).html("");
    if (!IsNullOrEmpty(Memo)) {
        $(ControlId).append("<option value=''>" + Memo + "</option>");
    }
    var DataJson = eval("(" + DataJson + ")");
    $.each(DataJson, function (i) {
        $(ControlId).append($("<option></option>").val(DataJson[i].Code).html(DataJson[i].FullName));
    });
}
/*绑定下拉框
ControlId:控件ID
Memo:默认显示
*/
function JsonBindDropByEntity(ControlId, Memo, DataJson) {
    $(ControlId).html("");
    if (!IsNullOrEmpty(Memo)) {
        $(ControlId).append("<option value=''>" + Memo + "</option>");
    }
    $.each(DataJson, function (i) {
        $(ControlId).append($("<option></option>").val(DataJson[i].Code).html(DataJson[i].FullName));
    });
}
/*
验证对象值不能重复 
id:字段ID、
tablename：表名、
keyfield：主键Id、
Msg：提示消息
*/
function FieldExist(id, tablename, keyfield, Msg) {
    var $ObjFiel = $("#" + id);
    var postData = {
        tablename: tablename,
        fieldname: id,
        fieldvalue: $ObjFiel.val(),
        keyfield: GetQuery('KeyValue'),
        keyvalue: keyfield
    };
    var flag = 0;
    getAjax('/Utility/FieldExist', postData, function (data) {
        if (data.toLocaleLowerCase() == 'false') {
            tipCss("#" + id, Msg + "已存在,请重新输入");
            //Loading(false);
            //return true;
            flag = 1;
        }
        Loading(false);
    });
    return flag;
}
/*公共导出Excel，将表格数据取出来。在导出Excel
obj:表格对象ID
fileName：导出Excel文件名
*/
function SetDeriveExcel(obj, fileName) {
    var columnModel = $(obj).jqGrid('getGridParam', 'colModel');
    var dataModel = $(obj).jqGrid("getRowData");
    var footerData = $(obj).jqGrid("footerData");
    var JsonData = {
        JsonColumn: JSON.stringify(columnModel),
        JsonData: JSON.stringify(dataModel),
        JsonFooter: JSON.stringify(footerData),
        FileName: fileName
    };
    getAjax("/Utility/SetDeriveExcel", JsonData, function (data) { });
}
/*
表格视图列名
*/
function columnModelData(jgrid) {
    AjaxJson("/Utility/LoadViewColumn", {}, function (data) {
        $.each(data, function (i) {
            $(jgrid).hideCol(data[i].FieldName);
        });
    });
}
//加载权限按钮
function PartialButton() {
    debugger
    var JsonData = "";
    var toolbar_html = "";
    var toolbar_Children_Count = 0;
    AjaxJson("/Utility/LoadButton", {}, function (Data) {
        JsonData = Data;
        $.each(Data, function (i) {
            if (Data[i].ParentId == '0' && Data[i].Category == '1') {
                var toolbar_Children_List = Toolbar_Children(Data[i].ButtonId, Data);
                if (toolbar_Children_Count > 0) {
                    toolbar_html += "<a id=\"" + Data[i].Code + "\" ids=\"" + Data[i].ButtonId + "\" class=\"tools_btn dropdown\">";
                    toolbar_html += "<div style=\"float: left;\"><div class=\"icon\"><img src=\"/../Content/Images/Icon16/" + Data[i].Icon + "\" /></div><div class=\"text\">" + Data[i].FullName + "</div></div>";
                    toolbar_html += "<div class=\"dropdown-icon\"><img src=\"/../Content/Images/dropdown-icon.png\" /></div>";
                    toolbar_html += "<div class=\"dropdown-data\"><i></i><span></span>";
                    toolbar_html += "    <ul>";
                    toolbar_html += toolbar_Children_List;
                    toolbar_html += "    </ul>";
                    toolbar_html += "</div>";
                    toolbar_html += "</a>";
                } else {
                    var title = "title=\"" + Data[i].Remark + "\"";
                    if (Data[i].Remark == "") { title = ""; }
                    toolbar_html += "<a id=\"" + Data[i].Code + "\" ids=\"" + Data[i].ButtonId + "\" " + title + " onclick=\"" + Data[i].JsEvent + "\" class=\"tools_btn\"><span><b style=\"background: url('/../Content/Images/Icon16/" + Data[i].Icon + "') 50% 4px no-repeat;\">" + Data[i].FullName + "</b></span></a>";
                }
                if (Data[i].Split == '1') {
                    toolbar_html += "<div class=\"tools_separator\"></div>";
                }
            }
        });
    });
    $('.tools_bar .PartialButton').html(toolbar_html);
    function Toolbar_Children(ButtonId, Data) {
        var _toolbar_Children = "";
        toolbar_Children_Count = 0;
        $.each(Data, function (i) {
            if (Data[i].ParentId == ButtonId) {
                var title = "title=\"" + Data[i].Remark + "\"";
                if (Data[i].Remark == "") { title = ""; }
                _toolbar_Children += "<li id=\"" + Data[i].Code + "\" ids=\"" + Data[i].ButtonId + "\" " + title + " onclick=\"" + Data[i].JsEvent + "\"><img src=\"/../Content/Images/Icon16/" + Data[i].Icon + "\" />" + Data[i].FullName + "</li>";
                toolbar_Children_Count++;
            }
        });
        return _toolbar_Children;
    }
    $(".tools_btn").hover(function () {
        $(this).addClass("tools_btn_hover");
    }, function () {
        $(this).removeClass("tools_btn_hover");
    });
    $(".tools_bar .dropdown").hover(function () {
        var left = $(this).offset().left - ($(this).find('.dropdown-data').width() / 2) + ($(this).width() / 2 + 9);
        $(this).find('.dropdown-data').show().css('top', ($(this).offset().top + 50)).css('left', left);
        $(this).find('.dropdown-icon').addClass('dropdown-icon-hover');
        $(this).addClass('dropdown-selected');
    }, function () {
        if (!$(this).hasClass("_click")) {
            $(this).removeClass('dropdown-selected');
            $(this).find('.dropdown-data').hide();
            $(this).find('.dropdown-icon').removeClass('dropdown-icon-hover');
        }
    });
    $('.tools_bar .dropdown').toggle(function () {
        $(this).addClass('_click');
        var left = $(this).offset().left - ($(this).find('.dropdown-data').width() / 2) + ($(this).width() / 2 + 9);
        $(this).find('.dropdown-data').show().css('top', ($(this).offset().top + 50)).css('left', left);
        $(this).find('.dropdown-icon').addClass('dropdown-icon-hover');
        $(this).addClass('dropdown-selected');
    }, function () {
        $(this).removeClass('dropdown-selected');
        $(this).find('.dropdown-data').hide();
        $(this).find('.dropdown-icon').removeClass('dropdown-icon-hover');
        $('.dropdown').removeClass('_click');
    });
    $(".dropdown-data li").click(function () {
        $('.dropdown').removeClass('dropdown-selected');
        $('.dropdown').find('.dropdown-data').hide();
        $('.dropdown').find('.dropdown-icon').removeClass('dropdown-icon-hover');
        $('.dropdown').removeClass('_click');
    });
    //右击菜单
    var right_toolbar_Count = 0;
    var right_toolbar_html = "";
    right_toolbar_html += '<div class="rightMenu"><ul>';
    $.each(JsonData, function (i) {
        if (JsonData[i].ParentId == '0' && JsonData[i].Category == '2') {
            var title = "title=\"" + JsonData[i].Remark + "\"";
            if (JsonData[i].Remark == "") { title = ""; }
            var righttoolbar_Children_List = right_toolbar_Children(JsonData[i].ButtonId, JsonData);
            if (right_toolbar_Count > 0) {
                right_toolbar_html += "<li id=\"right_" + JsonData[i].Code + "\" ids=\"" + JsonData[i].ButtonId + "\" " + title + " onclick=\"" + JsonData[i].JsEvent + "\" ><img src=\"/../Content/Images/Icon16/" + JsonData[i].Icon + "\" />" + JsonData[i].FullName + righttoolbar_Children_List + "</li>";
            } else {
                right_toolbar_html += "<li id=\"right_" + JsonData[i].Code + "\"  ids=\"" + JsonData[i].ButtonId + "\" " + title + " onclick=\"" + JsonData[i].JsEvent + "\" ><img src=\"/../Content/Images/Icon16/" + JsonData[i].Icon + "\" />" + JsonData[i].FullName + "</li>";
            }
            if (JsonData[i].Split == '1') {
                right_toolbar_html += "<div class=\"m-split\"></div>";
            }
        }
    });
    right_toolbar_html += '</ul></div>';
    function right_toolbar_Children(ButtonId, JsonData) {
        var _right_toolbar = "<ul>";
        right_toolbar_Count = 0;
        $.each(JsonData, function (i) {
            if (JsonData[i].ParentId == ButtonId) {
                var title = "title=\"" + JsonData[i].Remark + "\"";
                if (JsonData[i].Remark == "") { title = ""; }
                _right_toolbar += "<li id=\"right_" + JsonData[i].Code + "\"  ids=\"" + JsonData[i].ButtonId + "\" " + title + " onclick=\"" + JsonData[i].JsEvent + "\" ><img src=\"/../Content/Images/Icon16/" + JsonData[i].Icon + "\" />" + JsonData[i].FullName + "</li>";
                if (JsonData[i].Split == '1') {
                    _right_toolbar += "<div class=\"m-split\"></div>";
                }
                right_toolbar_Count++;
            }
        });
        return _right_toolbar + "</ul>";
    }
    $("body").append(right_toolbar_html);
    if ($('.rightMenu').find('li').length > 0) {
        LoadrightMenu("#grid_List");
    } else {
        $('.rightMenu').remove();
    }
}

function NewPartialButton() {
    //debugger
    var JsonData = "";
    var toolbar_html = '<div class="btn-group btn-group-solid" style="margin-bottom:10px">';
    var toolbar_Children_Count = 0;
    AjaxJson("/Utility/LoadButton", {}, function (Data) {
        JsonData = Data;
        $.each(Data, function (i) {
            if (Data[i].ParentId == '0' && Data[i].Category == '1') {
                var toolbar_Children_List = Toolbar_Children(Data[i].ButtonId, Data);
                if (toolbar_Children_Count > 0) {
                    toolbar_html += '</div><div class="btn-group" style="margin-bottom:10px">';
                    toolbar_html += "<a id=\"" + Data[i].Code + "\" ids=\"" + Data[i].ButtonId + "\" class=\"btn green\" href=\"javascript:;\" data-toggle=\"dropdown\"><i class=\"fa fa-list-ul\"></i> " + Data[i].FullName + "  <i class=\"fa fa-angle-down\"></i></a>";
                    toolbar_html += "<ul class=\"dropdown-menu pull-right\" style='min-width:105px'>";
                    toolbar_html += toolbar_Children_List;
                    toolbar_html += "</ul>";
                    toolbar_html += '</div><div class="btn-group btn-group-solid" style="margin-bottom:10px">';
                } else {
                    //var title = "title=\"" + Data[i].Remark + "\"";
                    //if (Data[i].Remark == "") { title = ""; }
                    //toolbar_html += "<button type=\"button\" id=\"" + Data[i].Code + "\" ids=\"" + Data[i].ButtonId + "\" onclick=\"" + Data[i].JsEvent + "\" class=\"btn blue btn-outline \"><i class=\"fa fa-circle-thin\"></i> " + Data[i].FullName + "</button>";

                    //toolbar_html += "<button type=\"button\" id=\"" + Data[i].Code + "\" ids=\"" + Data[i].ButtonId + "\" onclick=\"" + Data[i].JsEvent + "\" class=\"btn blue btn-outline \">" + Data[i].FullName + "</button>";
                    if (Data[i].JsEvent == "windowload()") {
                        toolbar_html += "<button type=\"button\" id=\"" + Data[i].Code + "\" ids=\"" + Data[i].ButtonId + "\" onclick=\"" + Data[i].JsEvent + "\" class=\"btn green-soft \">" + Data[i].FullName + "</button>";
                    } else if (Data[i].JsEvent == "btn_add()") {
                        toolbar_html += "<button type=\"button\" id=\"" + Data[i].Code + "\" ids=\"" + Data[i].ButtonId + "\" onclick=\"" + Data[i].JsEvent + "\" class=\"btn green-meadow \">" + Data[i].FullName + "</button>";
                    } else if (Data[i].JsEvent == "btn_edit()") {
                        toolbar_html += "<button type=\"button\" id=\"" + Data[i].Code + "\" ids=\"" + Data[i].ButtonId + "\" onclick=\"" + Data[i].JsEvent + "\" class=\"btn yellow \">" + Data[i].FullName + "</button>";
                    } else if (Data[i].JsEvent == "btn_delete()") {
                        toolbar_html += "<button type=\"button\" id=\"" + Data[i].Code + "\" ids=\"" + Data[i].ButtonId + "\" onclick=\"" + Data[i].JsEvent + "\" class=\"btn red-sunglo \">" + Data[i].FullName + "</button>";
                    } else if (Data[i].JsEvent == "btn_detail()") {
                        toolbar_html += "<button type=\"button\" id=\"" + Data[i].Code + "\" ids=\"" + Data[i].ButtonId + "\" onclick=\"" + Data[i].JsEvent + "\" class=\"btn blue-madison \">" + Data[i].FullName + "</button>";
                    } else {
                        toolbar_html += "<button type=\"button\" id=\"" + Data[i].Code + "\" ids=\"" + Data[i].ButtonId + "\" onclick=\"" + Data[i].JsEvent + "\" class=\"btn blue btn-outline \">" + Data[i].FullName + "</button>";
                    }
                }
                if (Data[i].Split == '1') {
                    toolbar_html += '</div><div class="btn-group btn-group-solid" style="margin-bottom:10px">';
                }
            }
        });
    });
    toolbar_html += '</div>';
    $('.btn-toolbar').html(toolbar_html);
    function Toolbar_Children(ButtonId, Data) {
        var _toolbar_Children = "";
        toolbar_Children_Count = 0;
        $.each(Data, function (i) {
            if (Data[i].ParentId == ButtonId) {
                //var title = "title=\"" + Data[i].Remark + "\"";
                //if (Data[i].Remark == "") { title = ""; }
                _toolbar_Children += "<li id=\"" + Data[i].Code + "\" ids=\"" + Data[i].ButtonId + "\" onclick=\"" + Data[i].JsEvent + "\"><a href=\"javascript:;\"><i class=\"fa fa-circle-o\"></i>  " + Data[i].FullName + " </a></li>";
                toolbar_Children_Count++;
            }
        });
        return _toolbar_Children;
    }

    //右击菜单  有bug  弃用
    //var right_toolbar_Count = 0;
    //var right_toolbar_html = "";
    //right_toolbar_html += '<div class="rightMenu"><ul>';
    //$.each(JsonData, function (i) {
    //    if (JsonData[i].ParentId == '0' && JsonData[i].Category == '2') {
    //        //var title = "title=\"" + JsonData[i].Remark + "\"";
    //        //if (JsonData[i].Remark == "") { title = ""; }
    //        var righttoolbar_Children_List = right_toolbar_Children(JsonData[i].ButtonId, JsonData);
    //        if (right_toolbar_Count > 0) {
    //            right_toolbar_html += "<li id=\"right_" + JsonData[i].Code + "\" ids=\"" + JsonData[i].ButtonId + "\" onclick=\"" + JsonData[i].JsEvent + "\" ><img src=\"/../Content/Images/Icon16/" + JsonData[i].Icon + "\" />" + JsonData[i].FullName + righttoolbar_Children_List + "</li>";
    //        } else {
    //            right_toolbar_html += "<li id=\"right_" + JsonData[i].Code + "\"  ids=\"" + JsonData[i].ButtonId + "\" onclick=\"" + JsonData[i].JsEvent + "\" ><img src=\"/../Content/Images/Icon16/" + JsonData[i].Icon + "\" />" + JsonData[i].FullName + "</li>";
    //        }
    //        if (JsonData[i].Split == '1') {
    //            right_toolbar_html += "<div class=\"m-split\"></div>";
    //        }
    //    }
    //});
    //right_toolbar_html += '</ul></div>';
    //function right_toolbar_Children(ButtonId, JsonData) {
    //    var _right_toolbar = "<ul>";
    //    right_toolbar_Count = 0;
    //    $.each(JsonData, function (i) {
    //        if (JsonData[i].ParentId == ButtonId) {
    //            //var title = "title=\"" + JsonData[i].Remark + "\"";
    //            //if (JsonData[i].Remark == "") { title = ""; }
    //            _right_toolbar += "<li id=\"right_" + JsonData[i].Code + "\"  ids=\"" + JsonData[i].ButtonId + "\" onclick=\"" + JsonData[i].JsEvent + "\" ><img src=\"/../Content/Images/Icon16/" + JsonData[i].Icon + "\" />" + JsonData[i].FullName + "</li>";
    //            if (JsonData[i].Split == '1') {
    //                _right_toolbar += "<div class=\"m-split\"></div>";
    //            }
    //            right_toolbar_Count++;
    //        }
    //    });
    //    return _right_toolbar + "</ul>";
    //}
    //$("body").append(right_toolbar_html);
    //if ($('.rightMenu').find('li').length > 0) {
    //    LoadrightMenu("#grid_List");
    //} else {
    //    $('.rightMenu').remove();
    //}
}
//=================动态菜单tab标签========================
function AddTabMenu(tabid, url, name, img, Isclose, IsReplace, IsVisitorModule) {
    $('#overlay_startmenu').hide(); $('#start_menu_panel').hide(); $('#start_menu_panel .nicescroll-rails').show(); $('.nicescroll-rails').hide();
    if (url == "" || url == "#" || url == RootPath()) {
        url = RootPath() + "/Error/Error404";
    }

    var tabs_container = top.$("#tabs_container");
    var ContentPannel = top.$("#ContentPannel");
    if (IsReplace == 'true' || IsReplace == true) {
        top.RemoveDiv(tabid);
    }
    if (top.document.getElementById("tabs_" + tabid) == null) { //如果当前tabid存在直接显示已经打开的tab
        //Loading(true);
        if (!IsVisitorModule) {
            VisitorModule(tabid, name);
        }
        //if (tabs_container.find('li').length >= 10) {
        //    Loading(false);
        //    alertDialog("为保证系统效率,只允许同时运行10个功能窗口,请关闭一些窗口后重试！", 0)
        //    return false;
        //}
        tabs_container.find('li').removeClass('selected');
        ContentPannel.find('iframe').hide();
        if (Isclose != 'false') { //判断是否带关闭tab
            tabs_container.append("<li id=\"tabs_" + tabid + "\" class='selected' win_close='true'><span title='" + name + "' onclick=\"AddTabMenu('" + tabid + "','" + url + "','" + name + "','true')\"><a><i class='fa fa-home' style='font-size:16px;color:#a9b7b7;'></i>" + name + "</a></span><a class=\"win_close\" title=\"关闭当前窗口\" onclick=\"RemoveDiv('" + tabid + "')\"></a></li>");
        } else {
            tabs_container.append("<li id=\"tabs_" + tabid + "\" class=\"selected\" onclick=\"AddTabMenu('" + tabid + "','" + url + "','" + name + "','false')\"><a><i class='fa fa-home' style='font-size:16px;color:#a9b7b7;'></i>" + name + "</a></li>");
        }
        ContentPannel.append("<iframe id=\"tabs_iframe_" + tabid + "\" name=\"tabs_iframe_" + tabid + "\" height=\"100%\" width=\"100%\" scrolling=\"yes\" src=\"" + url + "\" frameBorder=\"0\"></iframe>");
    } else {
        if (!IsVisitorModule) {
            VisitorModule(tabid, name);
        }
        tabs_container.find('li').removeClass('selected');
        ContentPannel.find('iframe').hide();
        tabs_container.find('#tabs_' + tabid).addClass('selected');
        top.document.getElementById("tabs_iframe_" + tabid).style.display = 'block';
    }
    $('iframe#' + tabiframeId()).load(function () {
        Loading(false);
    });
    LoadrightMenu(".tab-nav li");
}
//关闭当前tab
function ThisCloseTab() {
    var tabs_container = top.$("#tabs_container");
    top.RemoveDiv(tabs_container.find('.selected').attr('id').substr(5));
}
//关闭当前tab
function ThisCloseTabTo() {
    debugger
    var tabs_container = top.$("#tabs_container");
}
//加入快捷方式
function AddShortcuts() {
    var tabs_container = top.$("#tabs_container");
    AjaxJson("/Home/SubmitShortcuts?ModuleId=" + tabs_container.find('.selected').attr('id').substr(5), {}, function (data) {
        tipDialog(data.Message, 3, data.Code);
        top.ShortcutsList();
    });
}
//全部关闭tab
function AllcloseTab() {
    top.$(".tab-nav").find("[win_close=true]").each(function () {
        RemoveDiv($(this).attr('id').substr(5));
    });
}
//关闭除当前之外的tab
function othercloseTab() {
    var tabs_container = top.$("#tabs_container");
    var id = tabs_container.find('.selected').attr('id').substr(5);
    top.$(".tab-nav").find("[win_close=true]").each(function () {
        if ($(this).attr('id').substr(5) != id) {
            RemoveDiv($(this).attr('id').substr(5));
        }
    });
}
//关闭事件
function RemoveDiv(obj) {
    Loading(false);
    var tabs_container = top.$("#tabs_container");
    var ContentPannel = top.$("#ContentPannel");
    var ModuleId = tabs_container.find('.selected').attr('id').substr(5);//原来ID
    var ModuleName = tabs_container.find('.selected').find('span').attr('title');//原来名称
    SetLeave(ModuleId, ModuleName);
    tabs_container.find("#tabs_" + obj).remove();
    ContentPannel.find("#tabs_iframe_" + obj).remove();
    var tablist = tabs_container.find('li');
    var pannellist = ContentPannel.find('iframe');
    if (tablist.length > 0) {
        tablist[tablist.length - 1].className = 'selected';
        pannellist[tablist.length - 1].style.display = 'block';
        var id = tabs_container.find('.selected').attr('id').substr(5);
        VisitorModule(id);
    }
}
//访问模块，写入系统菜单Id
function VisitorModule(ModuleId, ModuleName) {
    top.$("#ModuleId").val(ModuleId);
    getAjax("/Home/SetModuleId", { ModuleId: ModuleId, ModuleName: ModuleName }, function (data) { });
}
//离开模块
function SetLeave(ModuleId, ModuleName) {
    getAjax("/Home/SetLeave", { ModuleId: ModuleId, ModuleName: ModuleName }, function (data) { });
}
//=================动态菜单tab标签========================
//js获取网站根路径(站点及虚拟目录)
function RootPath() {
    var strFullPath = window.document.location.href;
    var strPath = window.document.location.pathname;
    var pos = strFullPath.indexOf(strPath);
    var prePath = strFullPath.substring(0, pos);
    var postPath = strPath.substring(0, strPath.substr(1).indexOf('/') + 1);
    //return (prePath + postPath);如果发布IIS，有虚假目录用用这句
    return (prePath);
}


//=================全屏显示开始========================
/*jshint browser: true, jquery: true */
(function ($) {
    "use strict";

    // These helper functions available only to our plugin scope.
    function supportFullScreen() {
        var doc = document.documentElement;

        return ('requestFullscreen' in doc) ||
				('mozRequestFullScreen' in doc && document.mozFullScreenEnabled) ||
				('webkitRequestFullScreen' in doc);
    }

    function requestFullScreen(elem) {
        if (elem.requestFullscreen) {
            elem.requestFullscreen();
        } else if (elem.mozRequestFullScreen) {
            elem.mozRequestFullScreen();
        } else if (elem.webkitRequestFullScreen) {
            elem.webkitRequestFullScreen(Element.ALLOW_KEYBOARD_INPUT);
        }
    }

    function fullScreenStatus() {
        return document.fullscreen ||
				document.mozFullScreen ||
				document.webkitIsFullScreen ||
				false;
    }

    function cancelFullScreen() {
        if (document.exitFullscreen) {
            document.exitFullscreen();
        } else if (document.mozCancelFullScreen) {
            document.mozCancelFullScreen();
        } else if (document.webkitCancelFullScreen) {
            document.webkitCancelFullScreen();
        }
    }

    function onFullScreenEvent(callback) {
        $(document).on("fullscreenchange mozfullscreenchange webkitfullscreenchange", function () {
            // The full screen status is automatically
            // passed to our callback as an argument.
            callback(fullScreenStatus());
        });
    }

    // Adding a new test to the jQuery support object
    $.support.fullscreen = supportFullScreen();

    // Creating the plugin
    $.fn.fullScreen = function (props) {
        if (!$.support.fullscreen || this.length !== 1) {
            // The plugin can be called only
            // on one element at a time

            return this;
        }

        if (fullScreenStatus()) {
            // if we are already in fullscreen, exit
            cancelFullScreen();
            return this;
        }

        // You can potentially pas two arguments a color
        // for the background and a callback function

        var options = $.extend({
            'background': '#111',
            'callback': $.noop(),
            'fullscreenClass': 'fullScreen'
        }, props),

		elem = this,

		// This temporary div is the element that is
		// actually going to be enlarged in full screen

		fs = $('<div>', {
		    'css': {
		        'overflow-y': 'auto',
		        'background': options.background,
		        'width': '100%',
		        'height': '100%'
		    }
		})
			.insertBefore(elem)
			.append(elem);

        // You can use the .fullScreen class to
        // apply styling to your element
        elem.addClass(options.fullscreenClass);

        // Inserting our element in the temporary
        // div, after which we zoom it in fullscreen

        requestFullScreen(fs.get(0));

        fs.click(function (e) {
            if (e.target == this) {
                // If the black bar was clicked
                cancelFullScreen();
            }
        });

        elem.cancel = function () {
            cancelFullScreen();
            return elem;
        };

        onFullScreenEvent(function (fullScreen) {
            if (!fullScreen) {
                // We have exited full screen.
                // Detach event listener
                $(document).off('fullscreenchange mozfullscreenchange webkitfullscreenchange');
                // Remove the class and destroy
                // the temporary div

                elem.removeClass(options.fullscreenClass).insertBefore(fs);
                fs.remove();
            }

            // Calling the facultative user supplied callback
            if (options.callback) {
                options.callback(fullScreen);
            }
        });

        return elem;
    };

    $.fn.cancelFullScreen = function () {
        cancelFullScreen();

        return this;
    };
}(jQuery));
//=================全屏显示结束========================

//=================自定义开始========================
function DateDiff(d1, d2) {
    var day = 24 * 60 * 60 * 1000;
    try {
        var dateArr = d1.split("-");
        var checkDate = new Date();
        checkDate.setFullYear(dateArr[0], dateArr[1] - 1, dateArr[2]);
        var checkTime = checkDate.getTime();

        var dateArr2 = d2.split("-");
        var checkDate2 = new Date();
        checkDate2.setFullYear(dateArr2[0], dateArr2[1] - 1, dateArr2[2]);
        var checkTime2 = checkDate2.getTime();

        var cha = (checkTime - checkTime2) / day;
        return cha;
    } catch (e) {
        return false;
    }
}

function jqGridHp() {
    //var divkuangW = $(window).width();
    //var hp;
    //if (divkuangW < 768) {
    //    hp = $("#grid_List").height() - 158;
    //} else {
    //    hp = $("#grid_List").height() - 90;
    //}
    //return hp;

    //_LayoutIndex 中 min-width:1300px  
    var divkuangW = $(window).width();
    var hp;
    if (divkuangW < 768) {
        hp = $("#grid_List").height() - 100;
    } else {
        hp = $("#grid_List").height() - 90;
    }
    return hp;
}

function jqGridHpReport(controlId) {
    var divkuangW = $(window).width();
    var hp;
    if (divkuangW < 768) {
        hp = $("#" + controlId).height() - 100;
    } else {
        hp = $("#" + controlId).height() - 90;
    }
    return hp;
}

function jqGridHeight() {
    //var divkuangW = $(window).width();
    //$("#gridTable").setGridWidth($("#grid_List").width());
    //if (divkuangW < 768) {
    //    $("#gridTable").setGridHeight($("#grid_List").height() - 158);
    //} else {
    //    $("#gridTable").setGridHeight($("#grid_List").height() - 90);
    //}

    //_LayoutIndex 中 min-width:1300px  ,但会带来弹出窗口中内容过宽的bug
    var divkuangW = $(window).width();
    $("#gridTable").setGridWidth($("#grid_List").width());
    if (divkuangW < 768) {
        $("#gridTable").setGridHeight($("#grid_List").height() - 100);
    } else {
        $("#gridTable").setGridHeight($("#grid_List").height() - 90);
    }
}

//function jqGridHpForm() {
//    var hp;
//    hp = $("#grid_List").height() - 50;
//    return hp;
//}

//function jqGridHeightForm() {
//    $("#gridTable").setGridWidth($("#grid_List").width());
//    $("#gridTable").setGridHeight($("#grid_List").height() - 50);
//}


function tabiframeName() {
    var tabs_container = top.$("#tabs_container");
    //return tabs_container.find(".selected").child("span").attr("title");
    $("#CenterTitle").html(tabs_container.find(".selected").children("span").attr("title"));
}


function jqGridHp_CH() {
    var divkuangW = $(window).width();
    var hp;
    if (divkuangW < 768) {
        hp = $("#grid_List").height() - 130;
    } else {
        hp = $("#grid_List").height() - 110;
    }
    return hp;
}

function jqGridHeight_CH() {
    var divkuangW = $(window).width();
    $("#gridTable").setGridWidth($("#grid_List").width());
    if (divkuangW < 768) {
        $("#gridTable").setGridHeight($("#grid_List").height() - 130);
    } else {
        $("#gridTable").setGridHeight($("#grid_List").height() - 110);
    }
}

function NumDX(Num) {
    for (i = Num.length - 1; i >= 0; i--) {
        Num = Num.replace(",", "")//替换tomoney()中的“,”
        Num = Num.replace(" ", "")//替换tomoney()中的空格
    }
    Num = Num.replace("￥", "")//替换掉可能出现的￥字符
    if (isNaN(Num)) { //验证输入的字符是否为数字
        alert("请检查小写金额是否正确");
        return;
    }
    //---字符处理完毕，开始转换，转换采用前后两部分分别转换---//
    part = String(Num).split(".");
    newchar = "";
    //小数点前进行转化
    for (i = part[0].length - 1; i >= 0; i--) {
        if (part[0].length > 10) { alert("位数过大，无法计算"); return ""; } //若数量超过拾亿单位，提示
        tmpnewchar = ""
        perchar = part[0].charAt(i);
        switch (perchar) {
            case "0": tmpnewchar = "零" + tmpnewchar; break;
            case "1": tmpnewchar = "壹" + tmpnewchar; break;
            case "2": tmpnewchar = "贰" + tmpnewchar; break;
            case "3": tmpnewchar = "叁" + tmpnewchar; break;
            case "4": tmpnewchar = "肆" + tmpnewchar; break;
            case "5": tmpnewchar = "伍" + tmpnewchar; break;
            case "6": tmpnewchar = "陆" + tmpnewchar; break;
            case "7": tmpnewchar = "柒" + tmpnewchar; break;
            case "8": tmpnewchar = "捌" + tmpnewchar; break;
            case "9": tmpnewchar = "玖" + tmpnewchar; break;
        }
        switch (part[0].length - i - 1) {
            case 0: tmpnewchar = tmpnewchar + "元"; break;
            case 1: if (perchar != 0) tmpnewchar = tmpnewchar + "拾"; break;
            case 2: if (perchar != 0) tmpnewchar = tmpnewchar + "佰"; break;
            case 3: if (perchar != 0) tmpnewchar = tmpnewchar + "仟"; break;
            case 4: tmpnewchar = tmpnewchar + "万"; break;
            case 5: if (perchar != 0) tmpnewchar = tmpnewchar + "拾"; break;
            case 6: if (perchar != 0) tmpnewchar = tmpnewchar + "佰"; break;
            case 7: if (perchar != 0) tmpnewchar = tmpnewchar + "仟"; break;
            case 8: tmpnewchar = tmpnewchar + "亿"; break;
            case 9: tmpnewchar = tmpnewchar + "拾"; break;
        }
        newchar = tmpnewchar + newchar;
    }
    //小数点之后进行转化
    if (Num.indexOf(".") != -1) {
        if (part[1].length > 2) {
            alert("小数点之后只能保留两位,系统将自动截段");
            part[1] = part[1].substr(0, 2)
        }
        for (i = 0; i < part[1].length; i++) {
            tmpnewchar = ""
            perchar = part[1].charAt(i)
            switch (perchar) {
                case "0": tmpnewchar = "零" + tmpnewchar; break;
                case "1": tmpnewchar = "壹" + tmpnewchar; break;
                case "2": tmpnewchar = "贰" + tmpnewchar; break;
                case "3": tmpnewchar = "叁" + tmpnewchar; break;
                case "4": tmpnewchar = "肆" + tmpnewchar; break;
                case "5": tmpnewchar = "伍" + tmpnewchar; break;
                case "6": tmpnewchar = "陆" + tmpnewchar; break;
                case "7": tmpnewchar = "柒" + tmpnewchar; break;
                case "8": tmpnewchar = "捌" + tmpnewchar; break;
                case "9": tmpnewchar = "玖" + tmpnewchar; break;
            }
            if (i == 0) tmpnewchar = tmpnewchar + "角";
            if (i == 1) tmpnewchar = tmpnewchar + "分";
            newchar = newchar + tmpnewchar;
        }
    }
    //替换所有无用汉字
    while (newchar.search("零零") != -1)
        newchar = newchar.replace("零零", "零");
    newchar = newchar.replace("零亿", "亿");
    newchar = newchar.replace("亿万", "亿");
    return newchar;
}

/*导航菜单begin====================*/
//导航一级菜单 html += "<li class='nav-item' title=" + accordionJson[i].FullName + ">";   <i class='icon-" + accordionJson[i].Icon + "'></i>"
function GetAccordionMenu(menuId, isExtension) {
    var html = "";
    var accordionJson = "";
    getAjax("/Home/LoadAccordionMenu/" + menuId, "", function (data) {
        accordionJson = eval("(" + data + ")");
        $.each(accordionJson, function (i) {
            if (accordionJson[i].ParentId == '9f8ce93a-fc2d-4914-a59c-a6b49494108f') {
                html += "<li class='nav-item'>";
                html += "<a href='javascript:;' class='nav-link nav-toggle'><i class='icon-home'></i>&nbsp;";
                html += "<span class='title'>" + accordionJson[i].FullName + "</span>";
                html += "<span class='arrow'></span>";
                html += "</a>";
                html += GetSubmenu(accordionJson, accordionJson[i].ModuleId, "", isExtension);
                html += "</li>";
            }
        });
    })
    $(".page-sidebar-menu").append(html);
}
//导航子菜单
function GetSubmenu(accordionJson, ModuleId, _class, isExtension) {
    var submenu = "";
    if (isExtension == 1) {
        submenu = "<ul class=\"sub-menu " + _class + "\" style=\"display: block;\">";
    } else {
        submenu = "<ul class=\"sub-menu " + _class + "\">";
    }
    $.each(accordionJson, function (i) {
        if (accordionJson[i].ParentId == ModuleId) {
            if (IsBelowMenu(accordionJson, accordionJson[i].ModuleId) > 0) {
                submenu += "<li class='nav-item'>";
                submenu += "<a href='javascript:;' class='nav-link nav-toggle'><i class='fa fa-laptop'></i>&nbsp;";
                submenu += "<span class='title' style ='white-space:nowrap;'>" + accordionJson[i].FullName + "</span>";
                submenu += "<span class='arrow'></span>";
                submenu += "</a>";
                submenu += GetSubmenu(accordionJson, accordionJson[i].ModuleId, "", isExtension)
                submenu += "</li>";
            } else {
                submenu += "<li class='nav-item'>";
                var urlTmp = RootPath() + accordionJson[i].Location;
                if (accordionJson[i].Location != null && accordionJson[i].Location != "") {
                    if (accordionJson[i].Location.substring(0, 4) == "http") {
                        urlTmp = accordionJson[i].Location;
                    }
                }

                submenu += "<a class='nav-link' onclick=\"AddTabMenu('" + accordionJson[i].ModuleId + "', '" + urlTmp + "', '" + accordionJson[i].FullName + "',  '" + accordionJson[i].Icon + "','true');\"><i class='fa fa-tag'></i>&nbsp;";
                submenu += "<span class='title' style ='white-space:nowrap;'>" + accordionJson[i].FullName + "</span>";
                submenu += "</a>";
                submenu += "</li>";
            }
        }
    });
    submenu += "</ul>";
    return submenu;
}
//判断是否有子节点
function IsBelowMenu(accordionJson, ModuleId) {
    var count = 0;
    $.each(accordionJson, function (i) {
        if (accordionJson[i].ParentId == ModuleId) {
            count++;
            return false;
        }
    });
    return count;
}
/*导航菜单end====================*/

// 转换百分数保留两位小数
function toPercent(point) {
    var str = Number(point * 100).toFixed(2);
    str += "%";
    return str;
}

/*
弹窗包含密码框文本框
*/
function promptDialog(title, KeyValue,callBack) {
    //弹窗包含密码框文本框
    top.layer.prompt({
        title: "二次密码验证",
        formType: 1, //输入框类型，支持0（文本）默认1（密码）2（多行文本）
    }, function (value, index) {
        var postData = {
            KeyValue: KeyValue,
            Password: $.md5(value)
        }
        AjaxJson("/CommonModule/User/CheckSecondaryPasswordSubmit", postData, function (data) {
            tipDialog(data.Message, 2, data.Code);
            if (data.Success) {
                top.layer.close(index);
                callBack(true);
                return true;
            }
        });
    });
}