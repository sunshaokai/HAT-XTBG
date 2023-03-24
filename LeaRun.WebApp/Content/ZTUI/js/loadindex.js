
function loadview() {
	AjaxJson("/ZTUI/ZTUI/GetAttrInfo", { KeyValue: GetQuery("KeyValue") }, function (data) {
		deviced = JSON.parse(data.ztdpcontent);
		//jQuery 判断对象是否为空对象
		if ($.isEmptyObject(deviced)) {
			return false;
		} else {
			for (var i in deviced) {
				if (deviced[i].devIndex != "bg") {
					var pandHtml = dclick(deviced[i].devIndex);
					createDevLoad($("#resizeBox"), i, deviced, pandHtml, '');

                }
				
			}
		}
	});
	function createDevLoad($target, devId, deviced,html,DevFlag){
		if(falg){
			falg=false;
			$target.append(html);
			devId = devId;
			$('#' + devId).css({ position: 'absolute', left: deviced[devId].x, top: deviced[devId].y});
			var menuIndex = $('#'+devId).attr('data-index');
			var menuText = $('[id="a_'+menuIndex+'"]').text();

			$('#selele').append('<option data-Id="'+devId+'"value="'+menuIndex+'">'+menuText+'</option>');
			if (deviced[devId].devIndex == 8) {
				//开关图片属性
				//器件类型初始化
				saveType();
			} else if (deviced[devId].devIndex == 14) {
				//仪表盘属性
				setGauge(devId);
			} else if (deviced[devId].devIndex == 23) {//视频
				//视频开始预览
				$('#startPreview').click(function () {
					var title = $('.tabs-selected').text();
					if (title == "组态图设计") {
						return false;
					}
					var channel = Number($('#channel').val());
					var dId = $(this).attr('data-dev');
					if (deviced[dId].visionType == 'dh') {
						deviced[dId].ocx.ConnectRealVideo(channel, 1);//连接设备
					} else if (deviced[dId].visionType == 'hk') {
						m_bDVRControl.StartRealPlay(channel, m_iProtocolType, m_iStreamType);
					}
				});
				//停止预览
				$('#stopPreview').click(function () {
					var title = $('.tabs-selected').text();
					if (title == "组态图设计") {
						return false;
					}
					var channel = Number($('#channel').val());
					var dId = $(this).attr('data-dev');
					if (deviced[dId].visionType == 'dh') {
						deviced[dId].ocx.DisConnectRealVideo(channel);
					} else if (deviced[dId].visionType == 'hk') {
						m_bDVRControl.StopRealPlay();
					}
				});
			}
			$('#'+devId).draggable({
				handle:'#'+devId+'img',
				onStopDrag: function (e) {
					debugger
					var zoneId = $(this).attr('id');
					deviced[zoneId].x = parseInt($(this).position().left);
					deviced[zoneId].y = parseInt($(this).position().top);
					$('#i_x').val(deviced[zoneId].x);
					$('#i_y').val(deviced[zoneId].y);
					if (deviced[zoneId].devFlag == 'groupBox') {
						var zoneBox = $(this).parent().parent();
						var zoneLeft = zoneBox.position().left;
						var zoneTop = zoneBox.position().top;
						var zoneBoxWidth = zoneBox.width();
						var zoneBoxHeight = zoneBox.height();
						var devLeft = $(this).position().left;
						var devTop = $(this).position().top;
						var devWidth = -$(this).width();
						var devHeight = -$(this).height();

						if (zoneBoxHeight < (devLeft + 2) || zoneBoxWidth < (devTop + 2) || devLeft < devWidth || devTop < devHeight) {
							if (zoneBox.parent().parent().attr('data-index') != 20) {
								deviced[zoneId].devFlag = "";
								$('#resizeBox').append($(this));
							} else {
								deviced[zoneId].devFlag = "groupBox";
								zoneBox.parent().append($(this));
							}
							$(this).css({ left: (zoneLeft + devLeft) + 'px', top: (zoneTop + devTop) + 'px' });
						}
					}

					var Left = $(this).position().left;
					var Top = $(this).position().top;
					var devArr = $(this).siblings();
					for (var i = 0; i < devArr.length; i++) {
						if (deviced[devArr.eq(i).attr('id')].devIndex == 20) {
							if (devArr.eq(i).css('zIndex') < $(this).css('zIndex')) {
								var panelLeft = devArr.eq(i).position().left;
								var panelTop = devArr.eq(i).position().top;
								var panelRight = devArr.eq(i).width() + panelLeft;
								var panelBottom = devArr.eq(i).height() + panelTop;
								if (Left < panelRight && Left > panelLeft && Top > panelTop && Top < panelBottom) {
									devArr.eq(i).children(":first").append($(this));
									var x = Left - panelLeft;
									var y = Top - panelTop;
									$(this).css({ left: x + 'px', top: y + 'px' });
									deviced[zoneId].devFlag = 'groupBox';
								}
							}
						}
					}
					
					$(this).trigger('click');
				}
			});
			
			$('#'+devId).click(function(e){	
				e.stopPropagation();
				var title = $('.tabs-selected').text();  
				if(title=="预览"){
					return false;
				}
				var devAttr = $('.dev');
				for(var i=0;i<devAttr.length;i++){
					if(deviced[devAttr.eq(i).attr('id')].shape=='circle'){
						devAttr.eq(i).css({borderRadius:'50%'});
					}
					deviced[devAttr.eq(i).attr('id')].outlineStyle = 'none';
				}
				$('#contentBox').find('div').css({outline:'none'});
				$('.mapDrag').hide();
				
				$(this).css({outline:'2px dotted red'});

				
				if($(this).css('outline-style')!=='none'){
					if(deviced[$(this).attr('id')].devFlag=='groupBox'){
					//当选中的是分组面板里面的元素时，禁止分组面板的拖动
						$(this).parent().parent().draggable({
							disabled:true
						});	
						$(this).draggable({
							disabled:false
						});
					}else if(deviced[$(this).attr('id')].devFlag!='groupBox'){
						//当点击的不是分组面板里面的元素时，允许当前点击的元素进行拖动
						$('#resizeBox').draggable({
							disabled:true
						});
						$('#contentBox').draggable({
							disabled:true
						});
						$(this).draggable({
							disabled:false
						});
					}
					if(deviced[$(this).attr('id')].shape=='circle'){
						$(this).css({borderRadius:0});
						CircleResizable($(this).attr('id'));
														
					}else{
						RectResizable($(this).attr('id'));
					}
				}else{
					return false;
				}
				var dataId = $(this).attr('id');
				deviced[dataId].outlineStyle = "2px dotted red";
				$("#selele").find("[data-Id='"+dataId+"']").attr('selected','selected').siblings().removeAttr('selected');

				var title = $("#selele").find("[data-Id='"+dataId+"']").text();

	
				$('#eastBox').panel('setTitle','属性[　'+title+']');
				//select 器件类型中火狐对selected的解析不一样，导致出现错误。但不报错，网上搜索的解决方案在select中添加属性autocomplete="off"，但添加后未能解决问题

				var devIndex =$(this).attr('data-index');

				//属性列表的切换
				$('#t_property').find('tr').hide();
				$('.static').show();
				$('.fontStyle').show();
				if(devIndex==8){//开关图片
					$('#tr_i_deviceid').show();
					$('#tr_i_bjcolor').show();
					$('#tr_i_alarmbjcolor').show();
					$('#tr_xingwei').show();
					$('#tr_i_devtype').show();
					$('#tr_i_alarmshowvalue').show();
					$('#tr_i_inverse').show();
					if(deviced[dataId].devtype=="Definde"){
						$('#tr_i_userDefinde').show();
						$('#tr_i_dopenimgurl').show();
						$('#tr_i_dcloseimgurl').show();
						$('#tr_i_shape').show();
					}else if(deviced[dataId].devtype=="DefText"){
						$('#tr_i_devnameShowMode').show();
						$('#tr_i_userDefinde').show();
						$('#tr_i_dopenText').show();
						$('#tr_i_dcloseText').show();
						$('#tr_i_inverse').hide();
						$('#tr_i_textAlign').show();
						$('#tr_i_font').show();
						textAlign(dataId);
					}
				}else if(devIndex==14){//表盘

					$('#tr_i_lineStyle').show();
					$('#tr_i_deviceid').show();
					$('#tr_i_dmaxvalue').show();
					$('#tr_i_dminvalue').show();
					$('#tr_i_bjcolor').show();
					$('#tr_i_alarmbjcolor').show();
					$('#tr_i_panelStyle').show();
					$('#tr_i_panStyle').show();
					$('#tr_i_panelColor').show();
					$('#i_panelColor').spectrum({
						showInput: true,//颜色值input
						showAlpha: true,//透明度选择
						showPalette: true,//左边显示选过的颜色
						clickoutFiresChange: true,//点击色盘外部可选中颜色
						showInitial: true,//当前值与选中值对比
						chooseText: "应用",
				    	cancelText: "取消"
					});
					$('#tr_i_alarmMinValue').show();
					$('#tr_i_alarmMaxValue').show();
				}else if(devIndex==11){//控制按钮

					$('#tr_i_btnType').show();
					$('#tr_i_deviceid').show();
					$('#tr_i_confirm').show();
					$('#tr_i_shape').show();
					$('#tr_i_btnTogger').show();
					if(deviced[dataId].btnStyle=='text'){
						if(deviced[dataId].btnType=='general'){
							$('#tr_i_dopenText').show();
							$('#tr_i_dcloseText').show();
							$('#tr_i_bjcolor').show();
							$('#tr_i_alarmbjcolor').show();
						}else if(deviced[dataId].btnType=='ctrl'){
							$('#tr_i_tagtext').show();
							$('#tr_i_bjcolor').show();
							$('#tr_i_sendValue').show();
						}else if(deviced[dataId].btnType=='submit'){
							$('#tr_i_tagtext').show();
							$('#tr_i_bjcolor').show();
						}	
						$('#tr_i_font').show();
					}else if(deviced[dataId].btnStyle=='pic'){
						if(deviced[dataId].btnType=='general'){
							$('#tr_i_dopenimgurl').show();
							$('#tr_i_dcloseimgurl').show();
						}else if(deviced[dataId].btnType=='ctrl'){
							$('#tr_i_bj').show();
							$('#tr_i_sendValue').show();
						}else if(deviced[dataId].btnType=='submit'){
							$('#tr_i_bj').show();
						}	
						
					}else if(deviced[dataId].btnStyle=='group'){
						if(deviced[dataId].btnType=='general'){
							$('#tr_i_dopenText').show();
							$('#tr_i_dcloseText').show();
							$('#tr_i_dopenimgurl').show();
							$('#tr_i_dcloseimgurl').show();
						}else if(deviced[dataId].btnType=='ctrl'){
							$('#tr_i_tagtext').show();
							$('#tr_i_bj').show();
							$('#tr_i_sendValue').show();
						}else if(deviced[dataId].btnType=='submit'){
							$('#tr_i_tagtext').show();
							$('#tr_i_bj').show();
						}	
						$('#tr_i_font').show();
					}
				}else if(devIndex==20){//分组面板
					$('#tr_i_showmode').show();
					$('#tr_i_bj').show();
					$('#tr_i_bjcolor').show();
				}else if(devIndex==2){//静态标签
					$('#tr_i_tagtype').show();
					$('#tr_i_linkorgidstatus').show();
					$('#tr_i_textAlign').show();
					if(deviced[dataId].tagtype=='pic'){
						$('#tr_i_bj').show();
						$('#tr_i_linkorgid').show();
						$('#tr_i_showmode').show();
						$('#tr_i_textAlign').hide();

					}else if(deviced[dataId].tagtype=='text'){
						$('#tr_i_tagtext').show();
						$('#tr_i_font').show();
						$('#tr_i_bjcolor').show();
						textAlign(dataId);

					}else if(deviced[dataId].tagtype=='group'){
						$('#tr_i_bj').show();
						$('#tr_i_linkorgid').show();
						$('#tr_i_showmode').show();
						$('#tr_i_tagtext').show();
						$('#tr_i_font').show();
						$('#tr_i_linkorgidstatus').show();
						textAlign(dataId);
					}
				}else if(devIndex==5){//监测点信息
					$('#tr_i_deviceid').show();
					$('#tr_i_moniShowMode').show();
					$('#tr_i_font').show();
					$('#tr_i_bjcolor').show();
					$('#tr_i_alarmbjcolor').show();
					$('#tr_i_textAlign').show();

					if(deviced[dataId].moniShowMode=='0'){
						$('#tr_i_alarmbjcolor').hide();
					}else if(deviced[dataId].moniShowMode == '1'){			
						$('#tr_i_alarmMinValue').show();
						$('#tr_i_alarmMaxValue').show();
					}else if(deviced[dataId].moniShowMode=='2'){				
						$('#tr_i_alarmMinValue').show();
						$('#tr_i_alarmMaxValue').show();
						$('#tr_i_alarmMode').show();
					}
					textAlign(dataId);
				}else if(devIndex==15){//刻度盘

					$('#tr_i_deviceid').show();
					$('#tr_i_dmaxvalue').show();
					$('#tr_i_dminvalue').show();
					$('#tr_i_alarmMinValue').show();
					$('#tr_i_alarmMaxValue').show();
					$('#tr_i_bjcolor').show();
					$('#tr_i_alarmbjcolor').show();
					$('#tr_i_panelName').show();
					$('#tr_i_Unit').show();
					$('#tr_i_lineValue').show();
					$('#tr_i_panelColor').show();
					$('#i_panelColor').spectrum({
						showInput: true,//颜色值input
						showAlpha: true,//透明度选择
						showPalette: true,//左边显示选过的颜色
						clickoutFiresChange: true,//点击色盘外部可选中颜色
						showInitial: true,//当前值与选中值对比
						chooseText: "应用",
				    	cancelText: "取消"
					});
					$('#tr_i_alpanelColor').show();
					$('#i_alpanelColor').spectrum({
						showInput: true,//颜色值input
						showAlpha: true,//透明度选择
						showPalette: true,//左边显示选过的颜色
						clickoutFiresChange: true,//点击色盘外部可选中颜色
						showInitial: true,//当前值与选中值对比
						chooseText: "应用",
				    	cancelText: "取消"
					});
				}else if(devIndex==16){//门禁
					$('#tr_i_OpenStateValue').show();
					$('#tr_i_DoorState').show();
					$('#tr_i_OpenDoorState').show();
					$('#tr_i_CardReader').show();
				}else if(devIndex==22){//地图
					$('#tr_i_MapType').show();
					$('#tr_i_MapZoom').show();
					$('#tr_i_MapLng').show();
					$('#tr_i_MapLat').show();
					$('#tr_i_Marker').show();
					$('#tr_i_devGroupId').show();
					$('#tr_i_MarkerLng').show();
					$('#tr_i_MarkerLat').show();
					$('#tr_i_MarkerLable').show();
					$('#tr_i_bjcolor').show();
					$('#tr_i_alarmbjcolor').show();
					$('#i_MarkerLng').attr('readonly',true);
					$('#i_MarkerLat').attr('readonly',true);
					$('#'+dataId+'img').show();
					$('#tr_i_MarkerMove').show();
					if(markerID!==null){
						var MarkerMove=deviced[dataId].marker[markerID].MarkerMove;
						if(MarkerMove=='move'){
							$('#tr_i_moniDevId').show();
						}else if(MarkerMove=='fixed'){
							$('#tr_i_moniDevId').hide();
						}
					}
				}else if(devIndex==23){//视频
					$('#tr_dvr').show();
					$('#tr_dvr_host').show();
					$('#tr_dvr_port').show();
					$('#tr_dvr_account').show();
					$('#tr_dvr_password').show();
					// $('#tr_dvr_servertype').show();
					$('#'+dataId+'img').show();
					$('#tr_i_bjcolor').show();
					$('#tr_dvr_visionType').show();
					if(deviced[dataId].visionType=='hk'){
						$('#tr_dvr_row').show();
						$('#tr_dvr_col').show();
					}
				}else if(devIndex==24){//图表
					$('#tr_i_addMoniState').show();
					$('#tr_i_chartType').show();
					$('#tr_i_titleText').show();
					if(deviced[dataId].chartType=='line'){
						$('#tr_i_chartSplit').show();
					}
					if(deviced[dataId].moniIndex!==null){
						$('.tr_i_monis'+dataId).show();
					}
				}					
				
				if(deviced[dataId].devIndex==8){
					if(deviced[dataId].inverse=='1'){
						$('#i_inverse').prop("checked", true);
					}else if(deviced[dataId].inverse=='0'){
						$('#i_inverse').prop('checked',false);
					}
				}
				
			});
			$('#' + devId).trigger('click');
			loadclick(deviced[devId].devIndex, devId);
		}
	}

	function loadclick(index, devId) {
		for (var i in deviced[devId]) {
			$('[name="' + i + '"]').val(deviced[devId][i]);
			if ($('[name="' + i + '"]').is('.colorPicker')) {
				$('[name="' + i + '"]').spectrum('set', deviced[devId][i]);
			}
		}
		$('#i_w').trigger('blur');//宽度
		$('#i_h').trigger('blur');//高度
		$('#i_borderwidth').trigger('blur');//边框宽度
		$('#i_padding').trigger('blur');//边距
		$('#i_bordercolor').trigger('hide.spectrum');//边框颜色
		if (index == 8) {//开关量
			$('#i_devtype').trigger('change');//器件类型
			$('#i_bjcolor').trigger('hide.spectrum');//正常背景色
			$('#i_alarmbjcolor').trigger('hide.spectrum');//告警背景色
		}
		else if (index == 14) {//表盘

		} else if (index == 11) {//控制按钮
			$('#i_btnType').trigger('change');//按钮类型
			$('#i_btnTogger').trigger('change');//按钮显示模式
			$('#i_shape').trigger('change');//按钮显示形状
			$('#i_dopenText').trigger('blur');//值为0时打开
			$('#i_dcloseText').trigger('blur');//值为1时关闭
			$('#i_fontFamily').trigger('change');//文本字体
			$('#i_textWeight').trigger('change');//文本粗细
			$('#i_fontSize').trigger('blur');//文本大小
			$('#i_fontColor').trigger('hide.spectrum');//文本颜色
			$('#i_bjcolor').trigger('hide.spectrum');//正常背景色
			$('#i_alarmbjcolor').trigger('hide.spectrum');//告警背景色
		} else if (index == 20) {//分组面板
			$('#i_showmode').trigger('change');//文本字体
			$('#i_bjcolor').trigger('hide.spectrum');//正常背景色
		} else if (index == 2) {//静态标签
			
			$('#i_tagtype').trigger('change');//标签类型
			$('#i_tagtext').trigger('blur');//文本
			$('#i_fontFamily').trigger('change');//文本字体
			$('#i_textWeight').trigger('change');//文本粗细
			$('#i_fontSize').trigger('blur');//文本大小
			$('#i_textAlign').trigger('change');//文本位置
			$('#i_linkorgidstatus').trigger('change');//文本位置
			$('#i_fontColor').trigger('hide.spectrum');//文本颜色
			$('#i_bjcolor').trigger('hide.spectrum');//正常背景色
		} else if (index == 5) {//监测点
			$('#i_fontFamily').trigger('change');//文本字体
			$('#i_textWeight').trigger('change');//文本粗细
			$('#i_fontSize').trigger('blur');//文本大小
			$('#i_textAlign').trigger('change');//文本位置
			$('#i_linkorgidstatus').trigger('change');//文本位置
			$('#i_moniShowMode').trigger('change');//显示模式
			$('#i_bjcolor').trigger('hide.spectrum');//正常背景色
			$('#i_alarmbjcolor').trigger('hide.spectrum');//告警背景色
			$('#i_fontColor').trigger('hide.spectrum');//文本颜色
			
				//$('#i_addMoniState').trigger('click');
		} else if (index == 15) {//刻度盘
		

		} else if (index == 16) {//门禁
		
		} else if (index == 22) {//地图
	
		} else if (index == 23) {//视频

			
		} else if (index == 24) {//图表控件
	
		}
	}
}
