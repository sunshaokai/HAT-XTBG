//上传文件
var index_uploadify = 1;
var iMaxUpdateFileSize = 0;//2048000
function uploadify() {
    $("#uploadify").uploadify({
        uploader: '/CommonModule/Base_CommonAccessory/CommonUpload',
        swf: '/Content/Scripts/uploadify/uploadify.swf',
        buttonText: "上传",
        height: 24,
        width: 70,
        fileSizeLimit: iMaxUpdateFileSize,
        onFallback: function () {
            alert("您未安装FLASH控件，无法上传！请安装FLASH控件后再试。");
        },
        onUploadSuccess: function (file, data, response) {
            var DataJson = JSON.parse(data);
            $("#FileUpList").append('<p style="padding-bottom: 5px;">' + index_uploadify + '、' + DataJson.Name + ' (' + DataJson.Size + ')<a id="' + DataJson.Id + '" FileName="' + DataJson.Name + '" FileSize="' + DataJson.Size + '" path="' + DataJson.Path + '" class="nui-txt-link" onclick="DeleteFile(this.id)">删除</a></p>');
            index_uploadify++;
        }
    });
}
function uploadifyTo() {
    $("#uploadifyTo").uploadify({
        uploader: '/CommonModule/Base_CommonAccessory/CommonUpload',
        swf: '/Content/Scripts/uploadify/uploadify.swf',
        buttonText: "上传",
        height: 24,
        width: 70,
        fileSizeLimit: iMaxUpdateFileSize,
        onFallback: function () {
            alert("您未安装FLASH控件，无法上传！请安装FLASH控件后再试。");
        },
        onUploadSuccess: function (file, data, response) {
            var DataJson = JSON.parse(data);
            $("#FileUpLists").append('<p style="padding-bottom: 5px;">' + index_uploadify + '、' + DataJson.Name + ' (' + DataJson.Size + ')<a id="' + DataJson.Id + '" FileName="' + DataJson.Name + '" FileSize="' + DataJson.Size + '" path="' + DataJson.Path + '" class="nui-txt-link" onclick="DeleteFile(this.id)">删除</a></p>');
            index_uploadify++;
        }
    });
}
function uploadifyToo() {
    $("#uploadifyToo").uploadify({
        uploader: '/CommonModule/Base_CommonAccessory/CommonUpload',
        swf: '/Content/Scripts/uploadify/uploadify.swf',
        buttonText: "上传",
        height: 24,
        width: 70,
        fileSizeLimit: iMaxUpdateFileSize,
        onFallback: function () {
            alert("您未安装FLASH控件，无法上传！请安装FLASH控件后再试。");
        },
        onUploadSuccess: function (file, data, response) {
            var DataJson = JSON.parse(data);
            $("#FileUpListss").append('<p style="padding-bottom: 5px;">' + index_uploadify + '、' + DataJson.Name + ' (' + DataJson.Size + ')<a id="' + DataJson.Id + '" FileName="' + DataJson.Name + '" FileSize="' + DataJson.Size + '" path="' + DataJson.Path + '" class="nui-txt-link" onclick="DeleteFile(this.id)">删除</a></p>');
            index_uploadify++;
        }
    });
}
//删除文件
function DeleteFile(id) {
    var $Id = $("#" + id);
    var path = $Id.attr('path');
    AjaxJson("/CommonModule/Base_CommonAccessory/CommonDeleteFile", { Path: path }, function (Data) {
        $Id.parent().remove();
    });
}
function SaveFile(KeyValue) {
    var AccessoryJson = new Array();
    $("#FileUpList").find("a").each(function () {
        var Accessory = {
            AccessoryId: $(this).attr('id'),
            FileName: $(this).attr('FileName'),
            FilePath: $(this).attr('path'),
            FileSize: $(this).attr('FileSize'),
        };
        AccessoryJson.push(JSON.stringify(Accessory));
    });
    var AccessoryData = {
        KeyValue:KeyValue,
        AccessoryJson: "[" + eval(AccessoryJson) + "]"
    }
    AjaxJson("/CommonModule/Base_CommonAccessory/SaveAccessoryCommon", AccessoryData);
}
function SaveFileSD(KeyValue) {
    var AccessoryJson = new Array();
    $("#FileUpLists").find("a").each(function () {
        var Accessory = {
            AccessoryId: $(this).attr('id'),
            FileName: $(this).attr('FileName'),
            FilePath: $(this).attr('path'),
            FileSize: $(this).attr('FileSize'),
        };
        AccessoryJson.push(JSON.stringify(Accessory));
    });
    var AccessoryData = {
        KeyValue: KeyValue,
        AccessoryJson: "[" + eval(AccessoryJson) + "]"
    }
    AjaxJson("/CommonModule/Base_CommonAccessory/SaveAccessoryCommon", AccessoryData);
}
function SaveFileSDS(KeyValue) {
    var AccessoryJson = new Array();
    $("#FileUpListss").find("a").each(function () {
        var Accessory = {
            AccessoryId: $(this).attr('id'),
            FileName: $(this).attr('FileName'),
            FilePath: $(this).attr('path'),
            FileSize: $(this).attr('FileSize'),
        };
        AccessoryJson.push(JSON.stringify(Accessory));
    });
    var AccessoryData = {
        KeyValue: KeyValue,
        AccessoryJson: "[" + eval(AccessoryJson) + "]"
    }
    AjaxJson("/CommonModule/Base_CommonAccessory/SaveAccessoryCommon", AccessoryData);
}
function SaveFile1(KeyValue) {
    var AccessoryJson = new Array();
    $("#FileUpList").find("a").each(function () {
        var Accessory = {
            AccessoryId: $(this).attr('id'),
            FileName: $(this).attr('FileName'),
            FilePath: $(this).attr('path'),
            FileSize: $(this).attr('FileSize'),
        };
        AccessoryJson.push(JSON.stringify(Accessory));
    });
    var AccessoryData = {
        KeyValue: KeyValue,
        AccessoryJson: "[" + eval(AccessoryJson) + "]"
    }
    AjaxJson1("/CommonModule/Base_CommonAccessory/SaveAccessoryCommon", AccessoryData);
}
function GetFile(KeyValue)
{
    AjaxJson("/CommonModule/Base_CommonAccessory/GetAccessoryCommon", { KeyValue: KeyValue }, function (data) {
        //附件
        var AccessoryJson = data.CommonAccessory;
        $.each(AccessoryJson, function (i) {
            //$("#FileUpList").append('<p style="padding-bottom: 5px;"><a href=\"javascript:btn_download(\'' + AccessoryJson[i].CommonAccessoryId + '\');\">' + AccessoryJson[i].FileName + ' (' + AccessoryJson[i].FileSize + ')</a></p>');
            $("#FileUpList").append('<p style="padding-bottom: 5px;"><a href=\"' + getRealPath()+AccessoryJson[i].FilePath.split('~')[1] + '\">' + AccessoryJson[i].FileName + ' (' + AccessoryJson[i].FileSize + ')</a></p>');
        });
    });
}

function getRealPath() {
    //获取当前网址，如： http://localhost:8083/myproj/view/my.jsp
    var curWwwPath = window.document.location.href;
    //获取主机地址之后的目录，如： myproj/view/my.jsp
    var pathName = window.document.location.pathname;
    var pos = curWwwPath.indexOf(pathName);
    //获取主机地址，如： http://localhost:8083
    var localhostPaht = curWwwPath.substring(0, pos);
    //获取带"/"的项目名，如：/myproj
    var projectName = pathName.substring(0, pathName.substr(1).indexOf('/') + 1);

    //得到了 http://localhost:8083/myproj
    //var realPath = localhostPaht + projectName;
    return localhostPaht;
}

function GetFileForm()
{
    AjaxJson("/CommonModule/Base_CommonAccessory/GetAccessoryCommon", { KeyValue: KeyValue }, function (data) {
        var AccessoryJson = data.CommonAccessory;
        $.each(AccessoryJson, function (i) {
            $("#FileUpList").append('<p style="padding-bottom: 5px;">' + index_uploadify + '、' + AccessoryJson[i].FileName + ' (' + AccessoryJson[i].FileSize + ')<a id="' + AccessoryJson[i].CommonAccessoryId + '" FileName="' + AccessoryJson[i].FileName + '" FileSize="' + AccessoryJson[i].FileSize + '" path="' + AccessoryJson[i].FilePath + '" class="nui-txt-link" onclick="DeleteFile(this.id)">删除</a></p>');
            index_uploadify++;
        });
    });
}


function btn_download(KeyValue) {
    if (IsChecked(KeyValue)) {
        var url = '/CommonModule/Base_CommonAccessory/Download?KeyValue=' + KeyValue;
        location.href = url;
    }
}

//删除文件
function DeleteFile(id) {
    var $Id = $("#" + id);
    var path = $Id.attr('path');
    AjaxJson("/CommonModule/Base_CommonAccessory/CommonDeleteFile", { Path: path }, function (Data) {
        $Id.parent().remove();
    });
}