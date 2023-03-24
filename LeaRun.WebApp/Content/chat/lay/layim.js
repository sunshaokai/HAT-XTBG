/*
    聊天UI与事件
*/


; !function (win, undefined) {
    //config
    //dom - $(window), $(document), $('html'), $('body')]
    //xxim
    var userData = {
        id: "0",
        name: "比尔盖茨",
        face: "begc.jpg"
    }
    var config = {
        selfCode:'',
        lastid:0,
        msgurl: '私信地址',
        chatlogurl: '聊天记录url前缀',
        aniTime: 200,
        right: -232,
        api: {
            friend: '/Home/GetUsers', //好友列表接口
            group: '', //群组列表接口 
            chatlog: '', //聊天记录接口
            groups: '', //群组成员接口
            sendurl: '', //发送消息接口
            history:'/Home/GetHistory'
        },
        user: (function () { //当前用户信息
            $.ajax({
                type: 'GET',
                dataType: 'json',
                url: '/Home/GetCurrentUser',
                data: {},
                success: function (data) {
                    data = eval('('+ data +')')
                    userData.face = data.face;
                },
            });
        })(),

        chating: {},
        hosts: (function () {
            var dk = location.href.match(/\:\d+/);
            dk = dk ? dk[0] : '';
            return 'http://' + document.domain + dk + '/';
        })(),
        json: function (url, data, callback, error) {
            return $.ajax({
                type: 'GET',
                dataType:'json',
                url: url,
                data: data,
                success: callback,
                error: error
            });
        },
        stopMP: function (e) {
            e ? e.stopPropagation() : e.cancelBubble = true;
        },
        sendFun:function (receiveId, type, message) {
            var msgObj = eval('(' + message + ')');
            var html = '';

            //获取当前网址，如： http://localhost:8083/myproj/view/my.jsp
            var curWwwPath = window.document.location.href;
            //获取主机地址之后的目录，如： myproj/view/my.jsp
            var pathName = window.document.location.pathname;
            var pos = curWwwPath.indexOf(pathName);
            //获取主机地址，如： http://localhost:8083
            var localhostPath = curWwwPath.substring(0, pos);

            if (msgObj.receiveCode == receiveId) {
                
                if (msgObj.msgType == 'img') {
                    html = xxim.dom.chatImgMsg('layim_chateme', formatDate(msgObj.datetime, 'yyyy-MM-dd hh:mm:ss'), msgObj.fromName, msgObj.fromZp, localhostPath + msgObj.picSrc.replace('~', ''));
                } else if (msgObj.msgType == 'file') {
                    html = xxim.dom.chatFileMsg('layim_chateme', formatDate(msgObj.datetime, 'yyyy-MM-dd hh:mm:ss'), msgObj.fromName, msgObj.fromZp, localhostPath + msgObj.fileSrc.replace('~', ''),msgObj.fileName);
                } else {
                    html = xxim.dom.chatMsg('layim_chateme', formatDate(msgObj.datetime, 'yyyy-MM-dd hh:mm:ss'), msgObj.fromName, msgObj.fromZp, msgObj.message);
                }
                $('#layim_areaone' + receiveId).append(html);
            } else if (msgObj.fromCode == receiveId) {
                //判断是否打开了与接收消息对应的窗口
                var n = $('.layim_move').next().next().text(), liStyle;
                var chatlist = $('#layim_chatbox').find('.layim_chatmore>ul').find('#layim_user' + 'one' + msgObj.fromCode);
                //if (n == msgObj.fromName) {
                if (chatlist.length > 0) {
                    //alert(xxim.nowchat.name);
                    //判断下打开的是否是当前窗口
                    if (xxim.nowchat.code == msgObj.fromCode) {
                        //已读
                        AjaxJson('/Home/SetIsRead', { fromid: msgObj.fromCode, toid: msgObj.receiveCode, isread: 1 });
                    } else {
                        if (chatlist.find('.layui-badge').length == 0) {
                            chatlist.children('span').after('<span class="layui-badge" style="width:40px">1</span>');
                        } else {
                            var num = parseInt(chatlist.find('.layui-badge').text()) + 1;
                            chatlist.find('.layui-badge').text(num);
                        }
                        AjaxJson('/Home/SetIsRead', { fromid: msgObj.fromCode, toid: msgObj.receiveCode, isread: 1 });
                    }

                    if (msgObj.msgType == msgObj.fromCode) {
                        html = xxim.dom.chatMsgOther('layim_chatuser', formatDate(msgObj.datetime, 'yyyy-MM-dd hh:mm:ss'), msgObj.fromName, msgObj.fromZp, msgObj.message);
                    } else if (msgObj.msgType == 'img') {
                        html = xxim.dom.chatImgMsgOther('layim_chatuser', formatDate(msgObj.datetime, 'yyyy-MM-dd hh:mm:ss'), msgObj.fromName, msgObj.fromZp, localhostPath + msgObj.picSrc.replace('~', ''));
                    } else if (msgObj.msgType == 'file') {
                        html = xxim.dom.chatFileMsgOther('layim_chatuser', formatDate(msgObj.datetime, 'yyyy-MM-dd hh:mm:ss'), msgObj.fromName, msgObj.fromZp, localhostPath + msgObj.fileSrc.replace('~', ''), msgObj.fileName);
                    }

                    $('#layim_areaone' + receiveId).append(html);
                } else {
                    //推送

                    var frCode = $("li[code='" + msgObj.fromCode + "']");
                    if (frCode.find('.layui-badge').length == 0) {
                        frCode.append('<span class="layui-badge">1</span>');
                    }else{
                        var num = parseInt(frCode.find('.layui-badge').text()) + 1;
                        frCode.find('.layui-badge').text(num);
                    }

                    xxim.alertEvent(1);

                }
            }
            document.getElementById('layim_areaone' + receiveId).scrollTop = document.getElementById('layim_areaone' + receiveId).scrollHeight;
        },

    }, dom = [$(window), $(document), $('html'), $('body')], xxim = {};
    
    xxim.alert = $("#chatNum").prev();  //铃铛
    xxim.alertNum = $("#chatNum");      //未读数量

    xxim.alertEvent = function (num) {
        
        var nowNum = parseInt(xxim.alertNum.text()) + num;
        if (nowNum <= 0) {
            //删除
            xxim.alertNum.hide();
            xxim.alert.removeClass('animated');
        } else {
            //
            xxim.alertNum.show();
            if (xxim.alert.hasClass('animated') == false) {
                xxim.alert.addClass('animated');
            }
        }
        xxim.alertNum.text(nowNum);
    };
    
    //主界面tab
    xxim.tabs = function (index) {
        var node = xxim.node;
        node.tabs.eq(index).addClass('xxim_tabnow').siblings().removeClass('xxim_tabnow');
        node.list.eq(index).show().siblings('.xxim_list').hide();
        if (node.list.eq(index).find('li').length === 0 || index == 0) {

            xxim.getDates(index);
        }
    };

    //节点
    xxim.renode = function () {
        var node = xxim.node = {
            tabs: $('#xxim_tabs>span'),
            list: $('.xxim_list'),
            online: $('.xxim_online'),
            setonline: $('.xxim_setonline'),
            onlinetex: $('#xxim_onlinetex'),
            xximon: $('#xxim_on'),      //打开列表
            xximHide: $('#xxim_hide'),  //隐藏

            layimFooter: $('#xxim_bottom'),
            xximSearch: $('#xxim_searchkey'),   
            searchMian: $('#xxim_searchmain'),
            closeSearch: $('#xxim_closesearch'),
            layimMin: $('#layim_min')
        };
    };

    //主界面缩放动画
    xxim.expend = function () {
        var node = xxim.node;
        if (xxim.layimNode.attr('state') !== '1') {
            xxim.layimNode.stop().animate({ right: config.right }, config.aniTime, function () {
                node.xximon.addClass('xxim_off');
                try {
                    localStorage.layimState = 1;
                } catch (e) { }
                xxim.layimNode.attr({ state: 1 });
                //node.layimFooter.addClass('xxim_expend').stop().animate({ marginLeft: config.right }, config.aniTime / 2);
                node.xximHide.addClass('xxim_show');
            });
        } else {
            xxim.layimNode.stop().animate({ right: 1 }, config.aniTime, function () {
                node.xximon.removeClass('xxim_off');
                try {
                    localStorage.layimState = 2;
                } catch (e) { }
                xxim.layimNode.removeAttr('state');
                node.layimFooter.removeClass('xxim_expend');
                node.xximHide.removeClass('xxim_show');
            });
            node.layimFooter.stop().animate({ marginLeft: 0 }, config.aniTime);
        }
    };
   
    //拼接
    xxim.dom = {
        chatMsg: function (style,datetime,name,faceUrl,msg) {
            var html = '<li class="' + style + '">';
            html += '<div class="layim_chatuser"><span class="layim_chattime">' + datetime + '</span>';
            html += '<span class="layim_chatname">' + name + '</span>'
            html += '<img data-img="img_face_" src="' + faceUrl + '" ></div>';
            html += '<div class="layim_chatsay">' + msg + '<em class="layim_zero"></em></div></li>';
            return html;
        },

        chatImgMsg: function (style, datetime, name, faceUrl, imgUrl) {
            var html = '<li class="' + style + '">';
            html += '<div class="layim_chatuser"><span class="layim_chattime">' + datetime + '</span>';
            html += '<span class="layim_chatname">' + name + '</span>'
            html += '<img data-img="img_face_" src="' + faceUrl + '" ></div>';
            html += '<div class="layim_chatsay"><a id="imgbig"><img class="smallimg" alt="" style="width:150px;height:150px" src="' + imgUrl + '"></a>';
            html+=  '<em class="layim_zero"></em></div></li>';
            return html;
        },

        chatFileMsg:function(style,datetime,name,faceUrl,fileUrl,fileName){
            var html = '<li class="' + style + '">';
            html += '<div class="layim_chatuser"><span class="layim_chattime">' + datetime + '</span>';
            html += '<span class="layim_chatname">' + name + '</span>'
            html += '<img data-img="img_face_" src="' + faceUrl + '" ></div>';
            html += '<div class="layim_chatsay"><a class="file_down_a" id="fileDownL" href="' + fileUrl + '" download="' + fileName + '"></a>';
            html += '<div style="text-align:center">'+fileName+'</div></div></li>';
            return html;
        },

        chatFileMsgOther: function (style, datetime, name, faceUrl, fileUrl, fileName) {
            var html = '<li class="' + style + '">';
            html += '<div class="layim_chatuser"><img data-img="img_face_" src="' + faceUrl + '" >';
            html += '<span class="layim_chatname">' + name + '</span>'
            html += '<span class="layim_chattime">' + datetime + '</span></div>';
            html += '<div class="layim_chatsay"><a class="file_down_a" id="fileDownL" href="' + fileUrl + '" download="' + fileName + '"></a>';
            html += '<div style="text-align:center">' + fileName + '</div></div></li>';
            return html;
        },

        chatMsgOther: function (style,datetime,name,faceUrl,msg) {
            var html = '<li class="' + style + '">';
            html += '<div class="layim_chatuser"><img data-img="img_face_" src="' + faceUrl + '" >';
            html += '<span class="layim_chatname">' + name + '</span>'
            html += '<span class="layim_chattime">' + datetime + '</span></div>';
            html += '<div class="layim_chatsay">' + msg + '<em class="layim_zero"></em></div></li>';
            return html;
        },

        chatImgMsgOther: function (style, datetime, name, faceUrl, imgUrl) {
            var html = '<li class="' + style + '">';
            html += '<div class="layim_chatuser"><img data-img="img_face_" src="' + faceUrl + '" >';
            html += '<span class="layim_chatname">' + name + '</span>'
            html += '<span class="layim_chattime">' + datetime + '</span></div>';
            html += '<div class="layim_chatsay">' + '<a id="imgbig"><img class="smallimg" alt="" style="width:150px;height:150px" src="' + imgUrl + '"></a>' + '<em class="layim_zero"></em></div></li>';
            return html;
        }

    }
    
    //初始化窗口格局
    xxim.layinit = function () {
        var node = xxim.node;

        //主界面
        try {
            if (!localStorage.layimState) {
                config.aniTime = 0;
                localStorage.layimState = 1;
            }
            if (localStorage.layimState === '1') {
                xxim.layimNode.attr({ state: 1 }).css({ right: config.right });
                node.xximon.addClass('xxim_off');
                node.layimFooter.addClass('xxim_expend').css({ marginLeft: 0 });
                node.xximHide.addClass('xxim_show');
            }
        } catch (e) {
            layer.msg(e.message, 5, -1);
        }
        
        //连接    
        $.connection.chatHub.client.SentMsgToPages = config.sendFun;
    };

    //聊天窗口
    xxim.popchat = function (param) {
        var node = xxim.node, log = {};

        log.success = function (layero) {
            //layero 聊天框本身
            xxim.chatbox = layero.find('#layim_chatbox');
            log.chatlist = xxim.chatbox.find('.layim_chatmore>ul');     //聊天列表
            
            log.chatlist.html('<li data-id="' + param.id + '" type="' + param.type + '"  id="layim_user' + param.type + param.code + '"><span>' + param.name + '</span><em>×</em></li>')
            xxim.tabchat(param, xxim.chatbox);

            //图片点击事件
            xxim.chatbox.find('.layim_chatview').on('click', 'li img.smallimg', function () {
                //fadeIn() 方法使用淡入效果来显示被选元素

                $(".mask").fadeIn();
                var theImage = new Image();
                theImage.src = $(this).attr("src");
                
                $(".bigimg").attr("src", theImage.src).fadeIn();
                $(".bigimg").css({
                    height: theImage.height + "px",
                    width: theImage.width + "px"
                })
                $(".mask").click(function () {
                    
                    $(".bigimg").fadeOut();
                    $(".mask").fadeOut();
                });

                $(".bigimg").bind('mousewheel', function (event, delta) {
                    var dir = delta > 0 ? 'Up' : 'Down';
                    if (dir == 'Up') {
                        console.log("向上滚");
                        if ($(".bigimg").innerWidth() > $("body").width() - 20) {
                            return;
                        }
                        if ($(".bigimg").innerHeight() > $("body").height() - 50) {
                            return;
                        }
                        //console.log('高' + $(this).innerHeight());
                        //console.log('宽' + $(this).innerWidth());
                        var zoomHeight = $(".bigimg").innerHeight() + 40;
                        var zoomWidth = $(".bigimg").innerWidth() + 40;

                        $(".bigimg").css({
                            height: zoomHeight + "px",
                            width: zoomWidth + "px"
                        })
                    } else {
                        console.log("向下滚动");
                        if ($(".bigimg").innerWidth() < 150) {
                            ".bigimg";
                        }
                        if ($(".bigimg").innerHeight() < 150) {
                            return
                        }
                        var zoomHeight = $(".bigimg").innerHeight() - 20;
                        var zoomWidth = $(".bigimg").innerWidth() - 20;
                        $(".bigimg").css({
                            height: zoomHeight + "px",
                            width: zoomWidth + "px"
                        });
                    }
                    return false;
                });

            });

            //最小化聊天窗
            xxim.chatbox.find('.layer_setmin').on('click', function () {
                var indexs = layero.attr('times');
                layero.hide();
                node.layimMin.text(xxim.nowchat.name).show();
            });

            //关闭窗口
            xxim.chatbox.find('.layim_close').on('click', function () {
                var indexs = layero.attr('times');
                layer.close(indexs);
                xxim.chatbox = null;
                config.chating = {};
                config.chatings = 0;
            });

            //关闭某个聊天
            log.chatlist.on('mouseenter', 'li', function () {
                $(this).find('em').show();
            }).on('mouseleave', 'li', function () {
                $(this).find('em').hide();
            });
            
                
            //触发关闭某个聊天窗口
            log.chatlist.on('click', 'li em', function (e) {
                var parents = $(this).parent(), dataType = parents.attr('type');
                var dataId = parents.attr('data-id'), index = parents.index();
                var chatlist = log.chatlist.find('li'), indexs;

                config.stopMP(e);
                delete config.chating[dataType + dataId];
                config.chatings--;
                parents.remove();
                $('#layim_area' + dataType + dataId).remove();
                if (dataType === 'group') {
                    $('#layim_group' + dataType + dataId).remove();
                }

                if (parents.hasClass('layim_chatnow')) {
                    if (index === config.chatings) {
                        indexs = index - 1;
                    } else {
                        indexs = index + 1;
                    }
                    xxim.tabchat(config.chating[chatlist.eq(indexs).attr('type') + chatlist.eq(indexs).attr('data-id')]);
                }

                if (log.chatlist.find('li').length === 1) {
                    log.chatlist.parent().hide();
                }
            });

            //聊天选项卡
            log.chatlist.on('click', 'li', function () {
                var othis = $(this), dataType = othis.attr('type'), dataId = othis.attr('data-id');
                xxim.tabchat(config.chating[dataType + dataId]);
            });
            

            //发送热键切换
            log.sendType = $('#layim_sendtype'), log.sendTypes = log.sendType.find('span');
            $('#layim_enter').on('click', function (e) {
                config.stopMP(e);
                log.sendType.show();
            });
            log.sendTypes.on('click', function () {
                log.sendTypes.find('i').text('')
                $(this).find('i').text('√');
            });

            //图片粘贴事件
            document.getElementById('layim_write').addEventListener('paste', function (e) {
                var clipboardData = e.clipboardData,items, item, types;
                if (clipboardData) {
                    items = clipboardData.items;
                    if (!items) {
                        return;
                    }
                    item = items[0];
                    types = clipboardData.types || [];

                    for (var i=0; i < types.length; i++) {
                        if (types[i] === 'Files') {
                            item = items[i];
                            break;
                        }
                    }
                    if (item && item.kind === 'file' && item.type.match(/^image\//i)) {
                        var blob = item.getAsFile(), reader = new FileReader();
                        reader.onload = function (e) {
                            //该事件在读取操作完成时触发。
                            var img = new Image();
                            img.src = e.target.result;
                            //document.body.appendChild(img);
                            AjaxJson('/Home/Upload', { basestr: e.target.result }, function (data) {
                                var code = $('.layim_move').next().next().attr('code');
                                $.connection.chatHub.server.send("img", xxim.nowchat.code, data.Path);
                            });
                        };
                        reader.readAsDataURL(blob);
                    }
                }
            });


            //上传图片事件绑定...
            $("#uploadImg").uploadify({
                buttonClass: "img_load",
                uploader: '/CommonModule/Base_CommonAccessory/CommonUpload',
                swf: '/Content/Scripts/uploadify/uploadify.swf',
                buttonText: "",
                fileTypeExts: '*.jpg;*.png;*.bmp;*.gif;*.jpeg;',
                height: 20,
                width: 20,
                onFallback: function () {
                    //alert("您未安装FLASH控件，无法上传！请安装FLASH控件后再试。");
                },
                onUploadSuccess: function (file, data, response) {
                    var DataJson = JSON.parse(data);
                    //var code = $('.layim_move').next().next().attr('code');
                    $.connection.chatHub.server.send("img", xxim.nowchat.code, DataJson.Path);
                }
            });

            //上传文件事件绑定...
            $("#uploadFile").uploadify({
                buttonClass: "file_load",
                uploader: '/CommonModule/Base_CommonAccessory/CommonUpload',
                swf: '/Content/Scripts/uploadify/uploadify.swf',
                buttonText: "",
                //fileTypeExts: '*.jpg;*.png;*.bmp;*.gif;*.jpeg;',
                height: 20,
                width: 20,
                onFallback: function () {
                    alert("您未安装FLASH控件，无法上传！请安装FLASH控件后再试。");
                },
                onUploadSuccess: function (file, data, response) {
                    var DataJson = JSON.parse(data);
                    //alert(DataJson.Path);
                    //var code = $('.layim_move').next().next().attr('code');
                    $.connection.chatHub.server.send("file", xxim.nowchat.code, DataJson.Name + '|' + DataJson.Path);
                }
            });

            //var obj = new zoom('mask', 'bigimg', 'smallimg');
            //obj.init();
            
            xxim.transmit();    //发送
        };

        //聊天窗口
        log.html = '<div class="layim_chatbox" style="width:620px;height:513px" id="layim_chatbox">'
                + '<h6>'
                + '<span class="layim_move"></span>'
                + '    <a href="' + param.url + '" class="layim_face" target="_blank"><img src="' + param.face + '" ></a>'
                + '    <a href="' + param.url + '" code="' + param.code + '" class="layim_names" target="_blank">' + param.name + '</a>'
                + '    <span class="layim_rightbtn">'
                + '        <i class="layer_setmin"></i>'
                + '        <i class="layim_close"></i>'
                + '    </span>'
                + '</h6>'
                + '<div class="layim_chatmore" id="layim_chatmore">'
                + '    <ul class="layim_chatlist"></ul>'
                + '</div>'
                + '<div class="layim_groups" id="layim_groups"></div>'
                + '<div class="layim_chat">'
                + '    <div class="layim_chatarea" id="layim_chatarea">'
                + '        <ul class="layim_chatview layim_chatthis"  id="layim_area' + param.type + param.code + '"></ul>'
                + '    </div>'
                + '    <div class="layim_tool">'
                //+'        <i class="layim_addface" title="发送表情"></i>'
                + '       <div class="upload" style="float:left;position:relative">'
                + '        <div style="width:30px;top:10px; float:left; position:relative"><i class="layim_addfile" id="uploadImg"> </i></div>'
                + '        <div style="width:30px;top:10px; float:left; position:relative"><i class="layim_addfile" id="uploadFile"> </i></div></div>'
                //+'        <a href="" target="_blank" class="layim_seechatlog"><i></i>聊天记录</a>'
                + '    </div>'
                + '    <textarea class="layim_write" id="layim_write"></textarea>'
                + '    <div class="layim_send">'
                + '        <div class="layim_sendbtn" id="layim_sendbtn">发送<span class="layim_enter" id="layim_enter"><em class="layim_zero"></em></span></div>'
                + '        <div class="layim_sendtype" id="layim_sendtype">'
                + '            <span><i>√</i>按Enter键发送</span>'
                + '            <span><i></i>按Ctrl+Enter键发送</span>'
                + '        </div>'
                + '    </div>'
                + '</div>'
                + '</div>';

        if (config.chatings < 1) {
            layer.open({
                type: 1,
                //border: [0],
                title: false,
                shade: 0,
                area:'620px',
                //area: ['620px', '493px'],
                //move: ['.layim_chatbox .layim_move', true],
                move:'.layim_move',
                moveType: 1,
                closeBtn: false,
                scrollbar: false,
                content: log.html,
                zIndex :500,
                success: function (layero) {
                    log.success(layero);
                }
            })
        } else {
            log.chatmore = xxim.chatbox.find('#layim_chatmore');
            log.chatarea = xxim.chatbox.find('#layim_chatarea');

            log.chatmore.show()

            log.chatmore.find('ul>li').removeClass('layim_chatnow');
            log.chatmore.find('ul').append('<li data-id="' + param.id + '" type="' + param.type + '" id="layim_user' + param.type + param.code + '" class="layim_chatnow"><span>' + param.name + '</span><em>×</em></li>');

            log.chatarea.find('.layim_chatview').removeClass('layim_chatthis');
            log.chatarea.append('<ul class="layim_chatview layim_chatthis" id="layim_area' + param.type + param.code + '"></ul>');

            xxim.tabchat(param);
        }

        //群组
        log.chatgroup = xxim.chatbox.find('#layim_groups');
        if (param.type === 'group') {
            log.chatgroup.find('ul').removeClass('layim_groupthis');
            log.chatgroup.append('<ul class="layim_groupthis" id="layim_group' + param.type + param.id + '"></ul>');
            xxim.getGroups(param);
        }
        //点击群员切换聊天窗
        log.chatgroup.on('click', 'ul>li', function () {
            var id = $(this).data('id');
            if (config.lastid === id) {
                //这里会重复弹框，尚未知道原因
                return;
            } else {
                config.lastid = id;
                xxim.popchatbox($(this));
            }
        });

        //id="layim_area' + param.type + param.id +
        //id="layim_group' + param.type + param.id
        //滚动加载历史记录
        var one = $('#layim_area' + param.type + param.code);
        var group = $('#layim_area' + param.type + param.code);
        //单条
        if (one.length && param.type == 'one') {

            var lastid = one.find('li').first().data('msgid') || '';
            var nScrollTop = $(this)[0].scrollTop;
            config.json(config.api.history, { code: param.code }, function (result) {
                xxim.loadhistory(one, result);
                if (result.length == 0) {
                    one.data('load', 1);//加载完毕
                }
            });

            /*
            one.scroll(function () {
              
                var lastid = one.find('li').first().data('msgid') || '';
                var nScrollTop = $(this)[0].scrollTop;
                if (nScrollTop == 0 && one.data('load') != 1) {
                    //顶部加载历史记录GetHistory(string lastid,string rid,string type, int groupid)
                    config.json(config.api.history, { lastid: lastid, rid: param.id, type: param.type, groupid: config.user.id }, function (result) {
                        xxim.loadhistory(one, result);
                        if (result.length == 0) {
                            one.data('load', 1);//加载完毕
                        }
                    });
                }
            });*/

        }
        //群组
        if (group.length&&param.type=='group') {
            group.scroll(function () {
                var nScrollTop = $(this)[0].scrollTop;
                var lastid = group.find('li').first().data('msgid') || '';
                if (nScrollTop == 0 && group.data('load')!=1) {
                    //顶部加载历史记录

                    config.json(config.api.history, { code: param.code }, function (result) {
                        xxim.loadhistory(group, result);
                        if (result.length == 0) {
                            group.data('load', 1);//加载完毕
                        }
                    });
                }
            });
        }
    };
    //ajax加载历史记录
    xxim.loadhistory = function (obj, msgs) {

        var l = {};
        l.html = function (param, type) {
            return '<li data-msgid="' + param.msgid + '" class="' + (type === 'me' ? 'layim_chateme' : '') + '">'
                //+ '<div class="layim_chatuser">'
                    + function () {
                        if (type === 'me') {
                            if (param.type == '2') {
                                return xxim.dom.chatImgMsg('layim_chateme', param.time, param.name, userData.face, 'http://localhost:3552' + param.imagePath.replace('~', ''));
                            } else if(param.type=='1'){
                                return xxim.dom.chatMsg('layim_chateme', param.time, param.name, userData.face, param.message);
                            } else if (param.type == '3') {
                                //文件
                                return xxim.dom.chatFileMsg('layim_chateme', param.time, param.name, userData.face, param.filePath, param.message);
                            }
                            
                        } else {
                            if (param.type == '2') {
                                return xxim.dom.chatImgMsgOther('layim_chatuser', param.time, param.name, param.face, 'http://localhost:3552' + param.imagePath.replace('~', ''));
                            } else if(param.type=='1'){
                                return xxim.dom.chatMsgOther('layim_chatuser', param.time, param.name, param.face, param.message);
                            } else if (param.type == '3') {
                                return xxim.dom.chatFileMsgOther('layim_chatuser', param.time, param.name, param.face, param.filePath, param.message);
                            }
                        }
                    }()
                //+ '</div>'
                //+ '<div class="layim_chatsay">' + param.content + '<em class="layim_zero"></em></div>'
            + '</li>';
        };
        var face = $('.layim_move').next().children('img').attr('src');
        var code = $('.layim_move').next().next().attr('code');
        $(msgs).each(function (i, result) {
            var type = result.fromid == config.selfCode ? "me" : "";
            //var type = "me";
            //拼接html 直接调用layim里的代码
            //这里要用prepend，因为，是往上一条一条插入
            obj.prepend(l.html({
                time: formatDate(result.CreateDate, 'yyyy-MM-dd hh:mm:ss'),       //time
                id: result.CreateUserId,      //id
                name: result.CreateUserName, //name
                face: face, //face
                msgid: result.id,        //msgid
                imagePath: result.imagepath,
                filePath:result.filepath,
                type:result.type,
                //content: replace_em(result.message)
                message: result.message     //message
            }, type));
        });
        document.getElementById('layim_areaone' + code).scrollTop = document.getElementById('layim_areaone' + code).scrollHeight;

    }

    //定位到某个聊天队列
    xxim.tabchat = function (param) {
        var node = xxim.node, log = {}, keys = param.type + param.code;
        xxim.nowchat = param;

        xxim.chatbox.find('#layim_user' + keys).addClass('layim_chatnow').siblings().removeClass('layim_chatnow');
        xxim.chatbox.find('#layim_area' + keys).addClass('layim_chatthis').siblings().removeClass('layim_chatthis');
        xxim.chatbox.find('#layim_group' + keys).addClass('layim_groupthis').siblings().removeClass('layim_groupthis');

        xxim.chatbox.find('.layim_face>img').attr('src', param.face);
        xxim.chatbox.find('.layim_face, .layim_names').attr('href', param.href);
        xxim.chatbox.find('.layim_names').text(param.name);

        xxim.chatbox.find('.layim_seechatlog').attr('href', config.chatlogurl + param.code);

        log.groups = xxim.chatbox.find('.layim_groups');
        if (param.type === 'group') {
            log.groups.show();
        } else {
            log.groups.hide();
        }

        $('#layim_write').focus();


        document.getElementById('layim_areaone' + param.code).scrollTop = document.getElementById('layim_areaone' + param.code).scrollHeight;

    };

    //弹出聊天窗
    xxim.popchatbox = function (othis) {
        //删除未读提示
        //
        //删除提示  
        var numTemp = othis.find('.layui-badge');
        if (numTemp.length > 0) {
            xxim.alertEvent(-(parseInt(numTemp.text())));
        }
        othis.find('.layui-badge').remove();

        var node = xxim.node, dataId = othis.attr('code'), param = {
            id: dataId, //用户ID
            type: othis.attr('type'),
            name: othis.find('.xxim_onename').text(),  //用户名
            face: othis.find('.xxim_oneface').attr('src'),  //用户头像
            code: othis.attr('code'),   //code
            href: config.hosts + 'user/' + dataId //用户主页
        }, key = param.type + dataId;
        if (!config.chating[key]) {
            //单聊连接服务器
            //csClient.server.ctoc(config.user.id, param.id, param.type);
            xxim.popchat(param);
            config.chatings++;
        } else {
            xxim.tabchat(param);
        }
        config.chating[key] = param;

        var chatbox = $('#layim_chatbox');
        if (chatbox[0]) {
            node.layimMin.hide();
            chatbox.parents('.xubox_layer').show();
        }
    };

    //请求群员
    xxim.getGroups = function (param) {
        var keys = param.type + param.id, str = '',
        groupss = xxim.chatbox.find('#layim_group' + keys);
        groupss.addClass('loading');
        config.json(config.api.groups, {}, function (datas) {
            if (datas.status === 1) {
                var ii = 0, lens = datas.data.length;
                if (lens > 0) {
                    for (; ii < lens; ii++) {
                        str += '<li data-id="' + datas.data[ii].id + '" type="one"><img data-img="img_face_'+datas.data[ii].id+'" src="' + datas.data[ii].face + '"><span class="xxim_onename">' + datas.data[ii].name + '</span></li>';
                    }
                } else {
                    str = '<li class="layim_errors">没有群员</li>';
                }

            } else {
                str = '<li class="layim_errors">' + datas.msg + '</li>';
            }
            groupss.removeClass('loading');
            groupss.html(str);
        }, function () {
            groupss.removeClass('loading');
            groupss.html('<li class="layim_errors">请求异常</li>');
        });
    };

    //消息传输
    xxim.transmit = function () {
        var node = xxim.node, log = {};
        node.sendbtn = $('#layim_sendbtn');
        node.imwrite = $('#layim_write');
        node.sendto = $('.layim_names'); 

        //发送事件
        log.send = function () {
            var data = {
                content: node.imwrite.val(),//消息内容
                id: xxim.nowchat.id,        //接收人id
                code: xxim.nowchat.code,    //code
                sign_key: '',   //密匙
                _: +new Date
            };
            console.log(data);

            if (data.content.replace(/\s/g, '') === '') {
                layer.tips('说点啥呗！', '#layim_write', 2);
                node.imwrite.focus();
            } else {
                //csClient.server.send(data.content, config.user.id, config.user.name, config.user.face, data.code, xxim.nowchat.type);
                csClient.server.send(data.content, config.selfCode, data.code, xxim.nowchat.type);
            }

        };
        node.sendbtn.on('click', log.send);

        node.imwrite.keyup(function (e) {
            if (e.keyCode === 13) {
                log.send(); 
            }
        });
    };

    //事件绑定
    xxim.event = function () {
        var node = xxim.node;

        //主界面tab
        node.tabs.eq(0).addClass('xxim_tabnow');
        node.tabs.on('click', function () {
            var othis = $(this), index = othis.index();
            xxim.tabs(index);
        });

        //列表展收
        node.list.on('click', 'h5', function () {
            var othis = $(this), chat = othis.siblings('.xxim_chatlist'), parentss = othis.parent();
            if (parentss.hasClass('xxim_liston')) {
                chat.hide();
                parentss.removeClass('xxim_liston');
            } else {
                chat.show();
                parentss.addClass('xxim_liston');
            }
        });

        //设置在线隐身 - 没有使用
        node.online.on('click', function (e) {
            config.stopMP(e);
            node.setonline.show();
        });
        node.setonline.find('span').on('click', function (e) {
            var index = $(this).index();
            config.stopMP(e);
            if (index === 0) {
                node.onlinetex.html('在线');
                node.online.removeClass('xxim_offline');
            } else if (index === 1) {
                node.onlinetex.html('隐身');
                node.online.addClass('xxim_offline');
            }
            node.setonline.hide();
        });

        node.xximon.on('click', xxim.expend);
        node.xximHide.on('click', xxim.expend);

        //搜索
        node.xximSearch.keyup(function () {
            var val = $(this).val().replace(/\s/g, '');
            var html = '<ul id="searchlist" style="display:block" class="xxim_chatlist"></ul>';
            node.list.eq(3).append(html);

            if (val !== '') {
                node.searchMian.show();
                node.closeSearch.show();
                //此处的搜索ajax参考xxim.getDates
                $('#searchlist').remove();
                
                var chatlist = node.list.eq(0).find('.xxim_chatlist').children();
                
                for (var i = 0; i < chatlist.length; i++) {
                    if (chatlist[i].innerText.indexOf(val) != -1) {
                        //node.list.eq(3).html('<li class="xxim_errormsg">找到了</li>');
                        //node.list.eq(3).append(chatlist[i].outerHTML);
                        $('#searchlist').append(chatlist[i].outerHTML);
                    }
                }
                if (chatlist.length == 0) {
                    node.list.eq(3).html('<li class="xxim_errormsg">没有符合条件的结果</li>');
                }
            } else {
                node.searchMian.hide();
                node.closeSearch.hide();
            }
        });
        node.closeSearch.on('click', function () {
            $(this).hide();
            node.searchMian.hide();
            node.xximSearch.val('').focus();
        });

        //弹出聊天窗
        config.chatings = 0;
        node.list.on('click', '.xxim_childnode', function () {
            var othis = $(this);
            xxim.popchatbox(othis);
        });

        //点击最小化栏    -   未实现
        node.layimMin.on('click', function () {
            $(this).hide();
            $('#layim_chatbox').parents('.layui-layer').show();
        });
        
        //document事件
        dom[1].on('click', function () {
            node.setonline.hide();  
            $('#layim_sendtype').hide();
        });
    };

    //请求列表数据
    xxim.getDates = function (index) {
        var api = [config.api.friend, config.api.group, config.api.chatlog],
            node = xxim.node, myf = node.list.eq(index);
        myf.addClass('loading');
        config.json(api[index], {}, function (datas) {
            //初始化未接受消息数量
            if (parseInt(datas.msgNum) == 0) {
                xxim.alertNum.hide();   //隐藏徽章
            } else {
                xxim.alert.addClass('animated');    //添加动画
            }
            xxim.alertNum.text(datas.msgNum);
            
            config.selfCode = datas.selfCode;
            if (datas.status === '1') {
                var i = 0, myflen = datas.data.length, str = '', item;
                if (myflen > 0) {
                    if (index !== 2) {
                        //遍历列表
                        for (; i < myflen; i++) {
                            str += '<li data-id="' + datas.data[i].id + '" class="xxim_parentnode">'
                                + '<h5><i></i><span class="xxim_parentname">' + datas.data[i].name + '</span><em class="xxim_nums">（' + datas.data[i].nums + '）</em></h5>'
                                + '<ul class="xxim_chatlist">';
                            item = datas.data[i].item;
                            //遍历成员
                            for (var j = 0; j < item.length; j++) {
                                str += '<li data-id="' + item[j].id + '" class="xxim_childnode" type="' + (index === 0 ? 'one' : 'group') + '" code="'+ item[j].code +'"><img data-img="img_face_' + item[j].id + '" src="' + item[j].face + '" class="xxim_oneface"><span class="xxim_onename">' + item[j].name + '</span>';
                                if (item[j].id != null) {
                                    //在线
                                    str += '<span class="layui-badge-dot layui-bg-green"></span>';
                                } else {
                                    //不在线
                                    str += '<span class="layui-badge-dot layui-bg-orange"></span>';
                                }
                                if (item[j].notReadNum != "0") {
                                    str += '<span class="layui-badge" id="msgNum '+ item[j].code +'">' + item[j].notReadNum + '</span>'
                                }
                                str +='</li>';
                            }
                            str += '</ul></li>';
                        }
                    } else {
                        str += '<li class="xxim_liston">'
                            + '<ul class="xxim_chatlist">';
                        for (; i < myflen; i++) {
                            str += '<li data-id="' + datas.data[i].id + '" class="xxim_childnode" type="one"><img data-img="img_face_' + datas.data[i].id + '" src="' + datas.data[i].face + '"  class="xxim_oneface"><span  class="xxim_onename">' + datas.data[i].name + '</span><em class="xxim_time" id="friend_apply_' + datas.data[i].id + '">' + datas.data[i].handle + '</em></li>';
                        }
                        str += '</ul></li>';
                    }
                    myf.html(str);
                } else {
                    myf.html('<li class="xxim_errormsg">没有任何数据</li>');
                }
                myf.removeClass('loading');
            } else {
                myf.html('<li class="xxim_errormsg">' + datas.msg + '</li>');
            }
        }, function () {
            myf.html('<li class="xxim_errormsg">请求失败</li>');
            myf.removeClass('loading');
        });
    };

    //渲染骨架  立即执行
    xxim.view = (function () {
        var xximNode = xxim.layimNode = $('<div id="xximmm" class="xxim_main">'
                + '<div class="xxim_top" id="xxim_top">'
                + '  <ul class="xxim_bottom"><div style="text-align:center"> 聊天界面 </div></ul>'
                + '  <div class="xxim_search"><i></i><input id="xxim_searchkey" /><span id="xxim_closesearch">×</span></div>'
                + '  <div class="xxim_tabs" id="xxim_tabs"><span class="xxim_tabfriend" title="好友"><i></i></span><span class="xxim_tabgroup" title="群组"><i></i></span><span class="xxim_latechat"  title="好友申请"><i></i></span></div>'
                + '  <ul id="chatList" class="xxim_list" style="display:block"></ul>'   //1
                + '  <ul class="xxim_list"></ul>'   //2
                + '  <ul class="xxim_list"></ul>'   //3
                + '  <ul class="xxim_list xxim_searchmain" id="xxim_searchmain"></ul>'

                + '<ul class="xxim_bottom" id="xxim_bottom">'
                + '<li class="xxim_seter" id="xxim_seter" title="更换头像">'
                    + '<i></i>'
                    + '<div class="upload">'
                    + '<form id="filePostUserPhoto" action="/Home/UploadFile" method="post" enctype="multipart/form-data"><input type="hidden" value="" id="hidden_current_user_id" name="userid"><input type="file" name="file" class="upload-input" accept="image/*" onchange="save(3)" value="" data-type="jpg,gif,png,bmp,jpeg" data-size="50" /></form>'
                    + '</div>'
                + '</li>'
                + '<li class="xxim_hide" id="xxim_hide"><i></i></li>'
                + '<li id="xxim_on" class="xxim_icon xxim_on"></li>'
                + '<div class="layim_min" id="layim_min"></div>'
                + '</ul>'

                + '</div>'
                
        + '</div>');
        dom[3].append(xximNode);    //添加主界面UI

        xxim.renode();
        var chatHub = $.connection.chatHub;     //
        chatHub.client.onlinePerson = function (msg) {
            xxim.getDates(0);   //得到信息
        };
        xxim.event();   
        xxim.layinit();

    }());
    
    win.currentUser = config.user;
    window.xxim = xxim;

}(window);






