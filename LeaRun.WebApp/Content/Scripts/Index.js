$(function () {
    $(window).load(function () {
        window.setTimeout(function () {
            $('#ajax-loader').fadeOut();
        }, 200);
    });
});
//图标闪乐
function IconSong(id) {
    var $obj = $("#" + id);
    if (!$obj.hasClass(id + '_ok')) {
        $obj.addClass(id + '_ok');
        $obj.hide();
    } else {
        $obj.removeClass(id + '_ok');
        $obj.show();
    }
}
//服务器当前日期
function ServerCurrentTime() {
    var now = new Date();
    var year = now.getFullYear();
    var month = now.getMonth();
    var date = now.getDate();
    var day = now.getDay();
    var hour = now.getHours();
    var minu = now.getMinutes();
    var sec = now.getSeconds();
    var week;
    month = month + 1;
    if (month < 10) month = "0" + month;
    if (date < 10) date = "0" + date;
    if (hour < 10) hour = "0" + hour;
    if (minu < 10) minu = "0" + minu;
    if (sec < 10) sec = "0" + sec;
    var arr_week = new Array("星期日", "星期一", "星期二", "星期三", "星期四", "星期五", "星期六");
    week = arr_week[day];
    var time = "";
    time = year + "年" + month + "月" + date + "日" + " " + hour + ":" + minu + ":" + sec;
    $("#CurrentTime").text(time);
    var timer = setTimeout("ServerCurrentTime()", 1000);
}
//样式
function readyIndex() {
    $(".main_menu li div").click(function () {
        $(".main_menu li div").removeClass('main_menu leftselected');
        $(this).addClass('main_menu leftselected');
    }).hover(function () {
        $(this).addClass("hoverleftselected");
    }, function () {
        $(this).removeClass("hoverleftselected");
    });
    //点击TOP按钮显示标签
    $("#topnav .droppopup a").hover(function () {
        $("#topnav .droppopup a").removeClass('onnav');
        $(this).addClass('onnav');
        var Y = $(this).attr("offsetLeft");
        $(this).find('.popup').show().css('top', ($(this).offset().top + 71)).css('left', $(this).offset().left - ($(this).find('.popup').width() / 2 - 36));
    }, function () {
        $("#topnav .droppopup a").removeClass('onnav');
        $(this).find('.popup').hide();
    });
    $(".popup li").click(function () {
        $('.popup').hide();
    })
}
/**安全退出**/
function IndexOut() {
    //var msg = "<div class='ui_alert'>确认要退出系统？</div>"
    //top.$.dialog({
    //    id: "confirmDialog",
    //    lock: true,
    //    icon: "hits.png",
    //    content: msg,
    //    title: "提示",
    //    button: [
    //    {
    //        name: '退出',
    //        callback: function () {
    //            Loading(true, "正在退出系统...");
    //            window.setTimeout(function () {
    //                getAjax("/Login/OutLogin", "", function (data) {
    //                    window.location.href = '../Login/Index';
    //                })
    //            }, 200);
    //        }
    //    },
    //    {
    //        name: '取消'
    //    }
    //    ]
    //});
    confirmDialog("提示", "确认要退出系统？", function (r) {
        if (r) {
            Loading(true, "正在退出系统...");
            window.setTimeout(function () {
                getAjax("/Login/OutLogin", "", function (data) {
                    window.location.href = '../Login';
                })
            }, 200);
        }
    });
}
function Logout() {
    Loading(true, "正在退出系统...");
    window.setTimeout(function () {
        getAjax("/Login/OutLogin", "", function (data) {
            window.location.href = '../Login/DLLoginIndex';
        })
    }, 200);
}
//个人中心
function PersonCenter() {
    var url = "/CommonModule/User/PersonCenter";
    Dialog(url, "ResetPassword", "个人中心", 750, 400);
}
//快捷方式列表
function ShortcutsList() {
    $("#Shortcuts").html('');
    AjaxJson("/Home/ShortcutsListJson", {}, function (DataJson) {
        $.each(DataJson, function (i) {
            $("#Shortcuts").append("<li onclick=\"AddTabMenu('" + DataJson[i].ModuleId + "', '" + DataJson[i].Location + "', '" + DataJson[i].FullName + "',  '" + DataJson[i].Icon + "','true');\"><img src=\"../Content/Images/Icon16/" + DataJson[i].Icon + "\" />" + DataJson[i].FullName + "</li>");
        });
    });
    $(".popup li").click(function () {
        $('.popup').hide();
    })
}
//快捷方式设置
function Shortcuts() {
    var url = "/Home/Shortcuts";
    openDialog(url, "Shortcut", "快捷方式设置", 500, 300, function (iframe) {
        iframe.AcceptClick();
    });
}
//页面关闭事件
function PageClose() {
    var n = window.event.screenX - window.screenLeft;
    var b = n > document.documentElement.scrollWidth - 20;
    if (b && window.event.clientY < 0 || window.event.altKey) {
        window.location.href = "/Login/OutLogin";
    }
}
//技术支持
function Support() {
    Dialog("/Home/SupportPage", "Support", "7 × 24 技术支持服务", 600, 275);
}
//关于我们
function About() {
    alertDialog("营智4D项目管理平台yz-4dpm<br>版本2.0<br>汉捷机械部件（常州）有限公司<br>保留所有权利", 0);
}
//个性化皮肤设置
function SkinIndex() {
    Dialog("/Home/SkinIndex", "SkinIndex", "个性化设置", 580, 350);

}
//个性化皮肤设置
function SkinIndexNew() {
    Dialog("/Home/SkinIndexNew", "SkinIndexNew", "个性化设置", 580, 350);

}
//个性化皮肤设置
function LeaderSkinIndex() {
    Dialog("/Home/LeaderSkinIndex", "LeaderSkinIndex", "个性化设置", 580, 350);

}
//选择部门
function DepartmentSelect() {
    var url = "/Home/DepartmentSelect";
    openDialog(url, "DepartmentSelectForm", "选择部门", 480, 550, function (iframe) {
        iframe.AcceptClick();
    });
}


//tab滚动支持
function tabScroll() {
    var scrollWidth = 200;//滚动步进
    var og_next_clicked = false;
    var og_prev_clicked = false;
    $(".og_next").click(function (e) {
        if (og_next_clicked || og_prev_clicked) {
            return false;
        }
        og_next_clicked = true;
        var screenWidth = $("#tabs_container").outerWidth(true); //ul显示宽度
        //var linum = $('#tabs_container li').length;//li数量
        var wnum = 0; //总长度
        $('#tabs_container li').each(function () {
            wnum += $(this).outerWidth(true);
        });
        //alert(wnum);
        var cssLeft = $("#mod-hd").css('left');
        var left = parseInt(cssLeft.substring(0, cssLeft.length - 2));
        //alert(left);
        if (wnum > screenWidth && wnum + left > screenWidth) {
            $("#mod-hd").animate({ left: "-=" + scrollWidth + "px" }, "fast", null, function () {
                og_next_clicked = false;
            });
            //$("#mod-hd").css('left', "-=" + scrollWidth + "px");
        } else {
            og_next_clicked = false;
        }

        return false;

    });
    $(".og_prev").click(function () {
        if (og_next_clicked || og_prev_clicked) {
            return false;
        }
        og_prev_clicked = true;
        var screenWidth = $("#tabs_container").outerWidth(true); //ul显示宽度
        //var linum = $('#tabs_container li').length;//li数量
        var wnum = 0; //总长度
        $('#tabs_container li').each(function () {
            wnum += $(this).outerWidth(true);
        });
        //alert(wnum);
        var cssLeft = $("#mod-hd").css('left');
        var left = parseInt(cssLeft.substring(0, cssLeft.length - 2));
        //alert(left);
        if (left < 0) { //wnum > screenWidth &&                    
            $("#mod-hd").animate({ left: "+=" + scrollWidth + "px" }, "fast", null, function () {
                og_prev_clicked = false;
            });
            //$("#mod-hd").css('left', "+=" + scrollWidth + "px");
        } else {
            og_prev_clicked = false;
        }

        return false;

    });
}

/* 通知消息*/
//$.dialog.notice = function (options) {
//    var opts = options || {},
//        api, aConfig, hide, wrap, top,
//        duration = opts.duration || 800;

//    var config = {
//        id: 'Notice',
//        left: '100%',
//        top: '100%',
//        fixed: true,
//        drag: false,
//        resize: false,
//        min: false,
//        max: false,
//        init: function (here) {
//            api = this;
//            aConfig = api.config;
//            wrap = api.DOM.wrap;
//            top = parseInt(wrap[0].style.top);
//            hide = top + wrap[0].offsetHeight;

//            wrap.css('top', hide + 'px')
//            .animate({ top: top + 'px' }, duration, function () {
//                opts.init && opts.init.call(api, here);
//            });
//        },
//        close: function (here) {
//            wrap.animate({ top: hide + 'px' }, duration, function () {
//                opts.close && opts.close.call(this, here);
//                aConfig.close = $.noop;
//                api.close();
//            });

//            return false;
//        }
//    };

//    for (var i in opts) {
//        if (config[i] === undefined) config[i] = opts[i];
//    }

//    return $.dialog(config);
//};

//function messageNotify() {
//    //debugger
//    var messagesHub = $.connection.messagesHub;


//    messagesHub.client.showMessage = function (msg) {
        
//        if (IsNullOrEmpty(msg) || msg.length <= 0) {
//            return;
//        }
//        var msgids = "";
//        var allmsg = "";

//        for (var i = 0; i < msg.length; i++) {
//            if (i === 0) {
//                msgids = "'" + msg[i].MyPK + "'";
//            } else {
//                msgids += "," + "'" + msg[i].MyPK + "'";
//            }

//            allmsg += "<dl style=\"text-align:left;border:1px solid #4C88C0;\"><dt>" + msg[i].EmailTitle + "</dt><dd>" + msg[i].EmailDoc.replace("~", "'").replace("~", "'") + "</dd></dl>";

//        }
//        $.dialog.notice({
//            title: "系统消息",
//            width: 300,  /*必须指定一个像素宽度值或者百分比，否则浏览器窗口改变可能导致lhgDialog收缩 */
//            content: allmsg,
//            init: function () {               
//                setTimeout(function () {                    
//                    messagesHub.server.isReceived(msgids);
//                }, 2000)

//            }, 
//            //time: 10
//        });
//    };

//    $.connection.hub.disconnected(function () {
//        setTimeout(function () {
//            $.connection.hub.start();
//        }, 5000); // Restart connection after 5 seconds.
//    });

//    $.connection.hub.logging = true;
//    $.connection.hub.start();

//};

top.toastr.options = {
    "closeButton": true,
    "debug": false,
    "positionClass": "toast-bottom-right",
    "onclick": null,
    "showDuration": "1000",
    "hideDuration": "1000",
    "timeOut": "0",
    "extendedTimeOut": "0",
    "showEasing": "swing",
    "hideEasing": "linear",
    "showMethod": "fadeIn",
    "hideMethod": "fadeOut"
}

function messageNotify() {
    //debugger
    var messagesHub = $.connection.messagesHub;

    messagesHub.client.showMessage = function (msg) {

        if (IsNullOrEmpty(msg) || msg.length <= 0) {
            return;
        }
        var msgids = "";
        var allmsg = "";

        for (var i = 0; i < msg.length; i++) {
            if (i === 0) {
                msgids = "'" + msg[i].MyPK + "'";
            } else {
                msgids += "," + "'" + msg[i].MyPK + "'";
            }
            //allmsg += "<dl style=\"text-align:left;border:1px solid #4C88C0;\"><dt>" + msg[i].EmailTitle + "</dt><dd>" + msg[i].EmailDoc.replace("~", "'").replace("~", "'") + "</dd></dl>";
            if (msg[i].MobileInfo != null) {
                allmsg = '<div style=\"margin-top:10px;\">' + msg[i].MobileInfo.replace("~", "'").replace("~", "'").replace("~", "'").replace("~", "'") + '</div>';
                top.toastr["info"](allmsg, "系统消息");
            }
            if (msg[i].EmailDoc != null) {
                allmsg = '<div style=\"margin-top:10px;\">' + msg[i].EmailDoc.replace("~", "'").replace("~", "'").replace("~", "'").replace("~", "'") + '</div>';
                top.toastr["info"](allmsg, "系统消息");
            }
        }

        messagesHub.server.isReceived(msgids);
    };

    $.connection.hub.disconnected(function () {
        setTimeout(function () {
            $.connection.hub.start();
        }, 5000); // Restart connection after 5 seconds.
    });

    $.connection.hub.logging = true;
    $.connection.hub.start();

};

//在线人数
function onlineCounter() {
    var connection = $.hubConnection();
    var contosoChatHubProxy = connection.createHubProxy('onlineCounterHub');
    contosoChatHubProxy.on('online', function (count) {
        $("#onlineUsers").attr("title", "在线用户（" + count + "）人");
    });
    connection.start();
}

//换肤
var my_skins = [
    "skin-1",
    "skin-2",
    "skin-3",
    "skin-4",
    "skin-5",
    "skin-6",
    "skin-7",
    "skin-8",
    "skin-9",
    "skin-10",
    "skin-11",
    "skin-12",
    "skin-13",
    "skin-14",
    "skin-15",
    "skin-16",
    "skin-17",
    "skin-18"
];
function _change_skin(cls) {
    $.each(my_skins, function (i) {
        top.$("body").removeClass(my_skins[i]);
    });

    top.$("body").addClass(cls);
    _store_skin('skin', cls);
    return false;
}
function _store_skin(name, val) {
    if (typeof (Storage) !== "undefined") {
        localStorage.setItem(name, val);
    } else {
        alert('浏览器不支持更换皮肤!');
    }
}
function _get_skin(name) {
    if (typeof (Storage) !== "undefined") {
        return localStorage.getItem(name);
    } else {
        alert('浏览器不支持更换皮肤!');
    }
}
function _setup_skin() {
    var tmp = _get_skin('skin');
    if (tmp)// && $.inArray(tmp, my_skins)
        _change_skin(tmp);

    //Add the change skin listener
    $("[data-skin]").on('click', function (e) {
        e.preventDefault();
        _change_skin($(this).data('skin'));
    });
}