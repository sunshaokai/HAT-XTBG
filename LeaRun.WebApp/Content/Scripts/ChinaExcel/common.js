function hiddenmine() {
    document.getElementById("minelabeltd").style.display = "none";
    document.getElementById("minelisttd").style.display = "none";
}

function InsertTableCell(id, count) {
    var selectRow = document.getElementById(id);
    for (var i = 0; i < count; i++) {
        selectRow.insertCell();
    }
}

function changecolor(obj)
{ 
    obj.style.cursor="hand";
	obj.style.color="#FF0000";
	obj.style.textDecoration="underline";
 } 
 function returncolor(obj)
{ 
	obj.style.color = "#000000"; 
	obj.style.textDecoration="none";
 }  

///弹出出口并返回ID,Name
function getChildValue(JScriptUrl,ControlID,ControlIDHidden,ModalUrl,OpenTitle,MWidth,MHeight,ParamSend)
{
    if(ParamSend=="")
    {
        ParamSend = "?";
    }
    var getSelected=window.showModalDialog(JScriptUrl+"OpenPage_Info.htm?LinkName=../"+ModalUrl+ParamSend+"%26TitleName="+OpenTitle+"%26onClickSystemID="+ControlID+"%26"+Date.parse(new Date()),null,"status:no;center:yes;help:no;minimize:no;maximize:no;dialogWidth:"+MWidth+"px;scroll:no;dialogHeight:"+MHeight+"px;scroll:no;edge:raised;");
	if(getSelected!=null)
	{
		document.all[ControlID].value=getSelected[0];
		document.all[ControlIDHidden].value=getSelected[1];
	}
}

function getAlertPerson(JScriptUrl,ControlID,ControlIDHidden,ModalUrl,OpenTitle,MWidth,MHeight,ParamSend)
        {
            if(ParamSend=="")
            {
                ParamSend = "?";
            }
            var getSelected=window.showModalDialog(JScriptUrl+"OpenPage_Info.htm?LinkName=../"+ModalUrl+ParamSend+"%26TitleName="+OpenTitle+"%26onClickSystemID="+ControlID+"%26"+Date.parse(new Date()),null,"status:no;center:yes;help:no;minimize:no;maximize:no;dialogWidth:"+MWidth+"px;scroll:no;dialogHeight:"+MHeight+"px;scroll:no;edge:raised;");
	        if(getSelected!=null)
	        {
		            document.all[ControlID].value=getSelected[0];
		            if(getSelected[0].length>0)
		            {
		                getSelected[0]=getSelected[0].substring(0,getSelected[0].length-1);
		                var phoneEmployeeName=CariAttemperNet.Common.MessageSendConfigAdd.GetPhoneEmployeeNameArray(getSelected[0]).value;

		                document.getElementById("ReceivePersonPhone").value=phoneEmployeeName[0].substring(0,phoneEmployeeName[0].length-1);		            
		             }
	        }
     } 


///弹出出口并返回ID,Name
function getChildValue1(ControlID,ControlIDHidden,ModalUrl,OpenTitle,MWidth,MHeight,ParamSend)
{
    if(ParamSend=="")
    {
        ParamSend = "?";
    }
    var getSelected=window.showModalDialog("../SystemManage/JScript/OpenPage_Info.htm?LinkName=../../"+ModalUrl+ParamSend+"%26TitleName="+OpenTitle+"%26onClickSystemID="+ControlID+"%26"+Date.parse(new Date()),null,"status:no;center:yes;help:no;minimize:no;maximize:no;dialogWidth:"+MWidth+"px;scroll:no;dialogHeight:"+MHeight+"px;scroll:no;edge:raised;");
	if(getSelected!=null)
	{
		document.all[ControlID].value=getSelected[0];
		document.all[ControlIDHidden].value=getSelected[1];
	}
}
function PopupPicker(w,h,pathLevel)
{
var ctlID = event.srcElement.id;
var popX = event.screenX;
var popY = event.screenY;
if(popY>(window.screen.height-300))
{
popY = window.screen.height-300;
}
if(popX>(window.screen.width-300))
{
popX = window.screen.width-300;
}
var PopupWindow=null;
var date = event.srcElement.value;
var settings='width='+ w + ',height='+ h + ',left='+popX+',top='+popY+',location=no,directories=no,menubar=no,toolbar=no,status=no,scrollbars=no,resizable=no,dependent=no';
PopupWindow=window.open(pathLevel+'CommonInfo/DatePicker.aspx?Ctl=' + ctlID + '&UDateValue=' +date,'Date', settings);
PopupWindow.focus();

}
///DataGrid中复选框的全部选择,用于新的无需要TextBox1的全选和单选
var IsClickFlag=false;
function SelectAllChecked()
{
   
	var count=0;
	var obj =document.getElementsByTagName("input");
	if(!IsClickFlag)
	{
		for(var j=0;j<obj.length;j++)
		{
		
			if((obj[j].type=="checkbox")&&(obj[j].id.indexOf("Selected")!=-1))
			{
				obj[j].checked=true;
				IsClickFlag=true
				ChangeAllColor(true);
			}
		}
		
	}else
	{
		for(var j=0;j<obj.length;j++)
		{
			if((obj[j].type=="checkbox")&&(obj[j].id.indexOf("Selected")!=-1))
			{
				obj[j].checked=false;
				IsClickFlag=false
				ChangeAllColor(false);
			}
		}
	}
}
//------Open a form with default size ------------------------
//TargetUrl: A form need to be open
//Type: Two type ,one is "Add" ,the other is "Modify"
//ParamString: Many parameters ,Such as &EmployeeID=cs001&EmployeeName=chenxiao
function openWin(TargetUrl,Type,ParamString,OpenTitle,SWidth,SHeight)
{ 
    var iHeight =SHeight;
    var iWidth =SWidth;
    var iTop = 310;
    var iLeft = 270;
    var sURL ; 
    if(TargetUrl.indexOf("?")>0)
 	    sURL = TargetUrl+"&Type="+Type+ParamString;
 	else
 	    sURL = TargetUrl+"?Type="+Type+ParamString;
    var arrayURL=sURL.substring(sURL.indexOf("?")+1).split("&");
 	var newURL = sURL.substring(0,sURL.indexOf("?")+1);

  
    for(var i=0;i<arrayURL.length;i++)
    {
        newURL+=arrayURL[i].split("=")[0]+"="+escape(arrayURL[i].split("=")[1])+"&";
    }
    newURL=newURL.substring(0,newURL.length-1);
  
  	window.open(newURL,OpenTitle,"width="+SWidth+"px, height="+SHeight+"px, top="+iTop+", left="+iLeft+",toolbar=no, menubar=no, scrollbars=no, resizable=yes, location=no, status=no");
}

window.onerror = function() {}
//来打开一个新的页面,共定义三种大小，默认大小模式框，小模式框，大模式框，当录入单元小于22称为小模式框，当录入框大于103时候属于大模式框，介于这两者之间属于小模式
function openWinModal(TargetUrl,Type,ParamString,OpenTitle,SWidth,SHeight)
{

    var iHeight = SHeight;
    var iWidth =SWidth;
    var iTop = 205;
    var iLeft = 150;
    var ControlID="";

	try {
		var modalUrl = TargetUrl+"?Type="+Type+ParamString;
		var isNormalClose = window.showModalDialog("../JScript/OpenPage_Info.htm?LinkName=../"+modalUrl+"%26TitleName="+OpenTitle,null,"status:no;center:yes;help:no;minimize:no;maximize:no;dialogTop:"+iTop+"px;dialogWidth:"+iLeft+"px;dialogWidth:"+iWidth+"px;scroll:no;dialogHeight:"+iHeight+"px;scroll:no;edge:raised;");
		if(isNormalClose==true)
		{	
			SearchPanel.style.display='block';
			document.all("ButtonQuery").click();
		}
		else
		{
			SearchPanel.style.display='none';
		}

  }
  catch(e) {
  		SearchPanel.style.display='none';
		alert("请选择查询条件");
  }
}

//Open a form with specical size -------------------------------------/
//TargetUrl: A form need to be open

//Type: Two type ,one is "Add" ,the other is "Modify"
//ParamString: Many parameters ,Such as &EmployeeID=cs001&EmployeeName=chenxiao
function oPenSpecWin(TargetUrl,Type,ParamString,CHeight,CWidth,CTop,CLeft)
{
	var sURL = TargetUrl+"?Type="+Type+ParamString;
	window.open(sURL,"","height="+CHeight+", width="+CWidth+", top="+CTop+", left="+CLeft+",toolbar=no, menubar=no, scrollbars=no, resizable=no, location=no, status=no");
}		


function showModalSize(JScriptUrl,ModalUrl,MWidth,MHeight,OpenTitle)
		{
		    window.showModalDialog(JScriptUrl+"OpenPage_Info.htm?LinkName="+ModalUrl+"&TitleName="+OpenTitle+"&"+Date.parse(new Date()),null,"status:no;center:yes;help:no;minimize:no;maximize:no;dialogWidth:"+MWidth+"px;scroll:no;dialogHeight:"+MHeight+"px;scroll:no;edge:sunken");
				
        }
        function showModalSize2(JScriptUrl,ModalUrl,MWidth,MHeight,OpenTitle)
		{
		    window.showModalDialog(JScriptUrl+"OpenPage_Info2.htm?LinkName="+ModalUrl+"&TitleName="+OpenTitle+"&"+Date.parse(new Date()),null,"status:no;center:yes;help:no;minimize:no;maximize:no;dialogWidth:"+MWidth+"px;scroll:no;dialogHeight:"+MHeight+"px;scroll:no;edge:sunken");
				
        }        
 
//------------------------------------------------------
// Change color, this will be called by the mouseover event of the datagrid
function CG(obj) 
{
	/*if (event.type.toLowerCase()=="dblclick")
	{
		DblClickRow(obj);
	}
	else if(event.type.toLowerCase()=="click")
	{
		ClickRow(obj);
	}
	*/
	//var checkobject=obj.getElementsByTagName("input");			
	//if (checkobject(0) != null && checkobject(0) != undefined)
	//{
	//	if (event.srcElement.tagName != "input" && event.srcElement.tagName != "INPUT"){
	//		if(checkobject(0).disabled!=true)
	//		checkobject(0).checked=!checkobject(0).checked;
	//	}
	//}								
}


function ClickRow(_row)
{
	var obj =document.getElementsByTagName("input");
	var pTable = MainGridView;
	var count=0;
	if (pTable != null)
	{
		if(!_row.checkstatus)
		{
			_row.oldBgColor=_row.style.backgroundColor;
			_row.style.backgroundColor="#dae2e9";
			_row.checkstatus =true;
		}
		else
		{
			_row.style.backgroundColor=_row.oldBgColor;
			_row.checkstatus = false;
		}
	}
	
	for(var j=0;j<obj.length;j++)
	{
		if((obj[j].type=="checkbox")&&(obj[j].id.indexOf("Selected")!=-1))
		{
			if(obj[j].checked)
			{
				count++
			}
		}
	}

	if((pTable.rows.length-2)==count)
	{
		IsClickFlag=true
	}
}




function DblClickRow(_row)
{
	var pTable = MainGridView;
	if (pTable != null)
	{ 
		var rowArr = pTable.rows;
		var rowCount = rowArr.length;
		
		for (i=0; i<rowArr.length; i++)
		{
			var tmpRow = rowArr[i];
			if (tmpRow.getAttribute("onmouseout") != null 
				&& tmpRow.getAttribute("onmouseout") != undefined)
			{
				tmpRow.style.backgroundColor="white";
				tmpRow.checkstatus = null;
			}
		}
		_row.style.backgroundColor="#DDE3FF";
		_row.checkstatus = "1";
	}
}
   
//-----------------------------------------------------        		
var oldBackgroundColor;
function onMouseOver(row) {
		with(row) 
		{
			
			if(style.backgroundColor != "#dae2e9")
			{
				    oldBackgroundColor = style.backgroundColor;
					style.backgroundColor='#E0E7ED';
			}
		}
}

function onMouseOut(row) {
	with(row) {
		if(style.backgroundColor != "#dae2e9")
		{
				style.backgroundColor=oldBackgroundColor;
				style.backgroundColor="white";
		}
	}
}


	///使用YearMonthDayDownDropList自定义控件作为日期选择,解决闰年问题
		function viewDisenableDivLeap()
		{
	        
			CurrentControlID.value=frames["DatePopFrame"].document.forms[0].YearMonthDayDownDropList1_TextBoxDateTime.value;
        	document.all["DateList"].style.visibility='hidden';
		}
				
		function viewEnableDiv(TWidth,THeight,ControlID,SrcPage)
		{   
		   
			CurrentControlID=ControlID;
			var rightedge=document.body.clientWidth-event.clientX;
			var bottomedge=document.body.clientHeight-event.clientY;
			if (rightedge<DateList .offsetWidth)
			DateList .style.left=document.body.scrollLeft+event.clientX-DateList .offsetWidth;
			else
			DateList .style.left=document.body.scrollLeft+event.clientX;
			if (bottomedge<DateList.offsetHeight)
			DateList.style.top=document.body.scrollTop+event.clientY-DateList.offsetHeight;
			else
			DateList.style.top=document.body.scrollTop+event.clientY;
			DateList.style.width=TWidth;
			DateList.style.height=THeight;
			DateList.style.visibility="visible"
			document.all["DatePopFrame"].height=THeight-20;
			
			document.all["DatePopFrame"].src=SrcPage;

			return false;
		}


function onCbClickEvent(obj, fNoEvent)
{
	if( null != event )
	{
		event.cancelBubble=true;
	}
	// Regular push button
	onCbClick(obj.id, true);
	return(false);
}

function OnListChange()
{
	filename = SelectFile.value;
	if(filename=="")
		return(false);
	else
	{
		var strURL;
		strURL = "http://localhost/renshi/" + filename;
		ChinaExcel.ReadHttpTabFile(strURL);
	}
	
	return(true);
}

function onCbClick(szCommand, fState)
{
	//开始命令
	switch(szCommand.toUpperCase())
	{
		case "CMDPRINTSETUP"://打印设置文档
			document.all.ChinaExcel.OnPrintSetup();			
			break;
		case "CMDFILEPRINT"://打印文档
			document.all.ChinaExcel.OnFilePrint();			
			break;
		case "CMDFILEPRINTPREVIEW"://打印预览文档
			document.all.ChinaExcel.OnFilePrintPreview();
			break;
		case "CMDABOUT"://关于超级报表插件
			document.all.ChinaExcel.AboutBox();
			break;
	}
}


function ChangeAllColor(flag)
{
    //var pTable = GetParentTable(flag);
	if(flag)
	{
		for(i=0;i<MainGridView.rows.length-2;i++) 
		{
			MainGridView.rows[i+1].style.backgroundColor="#E0E7ED";
			MainGridView.rows[i+1].checkstatus =true;

		}
	}
	else
	{
		for(i=0;i<MainGridView.rows.length-2;i++) 
		{
			MainGridView.rows[i+1].checkstatus =false;
			MainGridView.rows[i+1].style.backgroundColor="";
		}
	}
}

function ShowBlankDialog(ModalUrl,OpenTitle)
		{
		    window.showModalDialog(ModalUrl+"&TitleName="+OpenTitle+"&"+Date.parse(new Date()),null,"status:no;center:yes;help:no;minimize:no;maximize:no;dialogWidth:1024px;scroll:no;dialogHeight:768px;scroll:no;edge:sunken");
				
        }
        
        
        
//创建不要激活的空际
function CreateControl(DivID, CLSID, ObjectID,
                       WIDTH, HEIGHT)
{
  var d = document.getElementById(DivID);
  d.innerHTML = 
    '<object classid=' + CLSID + '  codeBase="../chinaexcelweb.cab#version=3,8,3,5" id=' + ObjectID + 
    ' width=' + WIDTH + ' height=' + HEIGHT +'><param name="_Version"  VALUE="131072"><PARAM NAME="_ExtentX" VALUE="25215"><PARAM NAME="_ExtentY" VALUE="10213"><PARAM NAME="_StockProps" VALUE="0">';
}

    