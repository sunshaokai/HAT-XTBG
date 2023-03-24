//上传文件
var index_uploadify = 1;
var iMaxUpdateFileSize = 0;//2048000
function uploadifyAuto(name, displayName) {
    $("input[name='" + name + "']").uploadify({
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
            $("#" + displayName).append('<p style="padding-bottom: 5px;">' + index_uploadify + '、' + DataJson.Name + ' (' + DataJson.Size + ')<a id="' + DataJson.Id + '" FileName="' + DataJson.Name + '" FileSize="' + DataJson.Size + '" path="' + DataJson.Path + '" class="nui-txt-link" onclick="DeleteFileAuto(this.id)">删除</a></p>');
            index_uploadify++;
        }
    });
}
//删除文件
function DeleteFileAuto(id) {
    alert(1111)
    var $Id = $("#" + id);
    var path = $Id.attr('path');
    AjaxJson("/CommonModule/Base_CommonAccessory/CommonDeleteFile", { Path: path }, function (Data) {
        $Id.parent().remove();
    });
}


function SaveFileAuto(KeyValue, displayId) {
    var AccessoryJson = new Array();
    $("#" + displayId).find("a").each(function () {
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

function GetFileAuto(KeyValue,displayId) {
    AjaxJson("/CommonModule/Base_CommonAccessory/GetAccessoryCommon", { KeyValue: KeyValue }, function (data) {
        //附件
        var AccessoryJson = data.CommonAccessory;
        $.each(AccessoryJson, function (i) {
            $("#" + displayId).append('<p style="padding-bottom: 5px;"><a href=\"' + getRealPath() + AccessoryJson[i].FilePath.split('~')[1] + '\">' + AccessoryJson[i].FileName + ' (' + AccessoryJson[i].FileSize + ')</a></p>');
        });
    });
}
function GetFileFormAuto(value, displayId) {
    AjaxJson("/CommonModule/Base_CommonAccessory/GetAccessoryCommon", { KeyValue: value }, function (data) {
        var AccessoryJson = data.CommonAccessory;
        $.each(AccessoryJson, function (i) {
            $("#" + displayId).append('<p style="padding-bottom: 5px;">' + index_uploadify + '、' + AccessoryJson[i].FileName + ' (' + AccessoryJson[i].FileSize + ')<a id="' + AccessoryJson[i].CommonAccessoryId + '" FileName="' + AccessoryJson[i].FileName + '" FileSize="' + AccessoryJson[i].FileSize + '" path="' + AccessoryJson[i].FilePath + '" class="nui-txt-link" onclick="DeleteFile(this.id)">删除</a>&nbsp;&nbsp;&nbsp;  ' + "<a href='#' style='color:red' onclick='javascript:SelecAFile(\"" + AccessoryJson[i].CommonAccessoryId + "\");'>下载</a>");
            index_uploadify++;
        });
    });
}

function SelecAFile(id)
{
    var url = '/OA/OA_HatAutomation/selectFr?id=' + id;
    location.href = url;

}
function GetFileAuto(value, displayId) {
    AjaxJson("/CommonModule/Base_CommonAccessory/GetAccessoryCommon", { KeyValue: value }, function (data) {
        //附件
        var AccessoryJson = data.CommonAccessory;
        $.each(AccessoryJson, function (i) {
            $("#" + displayId).append('<p style="padding-bottom: 5px;"><a href=\"' + getRealPath() + AccessoryJson[i].FilePath.split('~')[1] + '\">' + AccessoryJson[i].FileName + ' (' + AccessoryJson[i].FileSize + ')</a></p>');
        });
    });
}


function ShowFile(id) {
    debugger
    var KeyValue = id;
    if (IsChecked(KeyValue)) {
        var url = '/PMC/PMC_MFileFroduction/Download?KeyValue=' + KeyValue;
        location.href = url;
    }
}