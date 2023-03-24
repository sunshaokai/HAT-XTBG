window.onload=function(){
	//最新内容
	var mySwiper = new Swiper('.switch_new', {
	autoplay:500000,//可选选项，自动滑动
	autoplayDisableOnInteraction:false,//对其操作之后继续自动播放
	onlyExternal:true,//pc拖动事件
	prevButton:'.nex_p',//切换按钮
	nextButton:'.nex_n',//切换按钮
	loop:true,//无缝轮播
	lazyLoading : true,//图片懒加载
	})
	//最新影廊
	var mySwiper1 = new Swiper('.move_box', {
	effect:'fade',
	fade:{crossFade:true},	
	onlyExternal:true,//pc拖动事件
	lazyLoading : true,//图片懒加载
	})
	$('#sjsy').click(function(){
		mySwiper1.slideTo(8, 500, false);//切换到第一个slide，速度为1秒
	})
	$('#rx').click(function(){
		mySwiper1.slideTo(0, 500, false);//切换到第一个slide，速度为1秒
	})
	$('#js').click(function(){
		mySwiper1.slideTo(1, 500, false);//切换到第一个slide，速度为1秒
	})
	$('#sh').click(function(){
		mySwiper1.slideTo(2, 500, false);//切换到第一个slide，速度为1秒
	})
	$('#fg').click(function(){
		mySwiper1.slideTo(3, 500, false);//切换到第一个slide，速度为1秒
	})
	$('#ys').click(function(){
		mySwiper1.slideTo(4, 500, false);//切换到第一个slide，速度为1秒
	})
	$('#jp').click(function(){
		mySwiper1.slideTo(5, 500, false);//切换到第一个slide，速度为1秒
	})
	$('#jw').click(function(){
		mySwiper1.slideTo(6, 500, false);//切换到第一个slide，速度为1秒
	})
	$('#hb').click(function(){
		mySwiper1.slideTo(7, 500, false);//切换到第一个slide，速度为1秒
	})
	//最新影廊之人像
	var move_rx1=new Swiper('.move_rx',{//子swiper
		nested:true,
		resistanceRatio: 0,
		prevButton:'.nex_rx_l',//切换按钮
		nextButton:'.nex_rx_r',//切换按钮
	})
	//最新影廊之纪实
	var move_rx2=new Swiper('.move_js',{//子swiper
		nested:true,
		resistanceRatio: 0,
		prevButton:'.nex_js_l',//切换按钮
		nextButton:'.nex_js_r',//切换按钮
	})
	//最新影廊之生活
	var move_rx3=new Swiper('.move_sh',{//子swiper
		nested:true,
		resistanceRatio: 0,
		prevButton:'.nex_sh_l',//切换按钮
		nextButton:'.nex_sh_r',//切换按钮
	})
	//最新影廊之风光
	var move_rx4=new Swiper('.move_fg',{//子swiper
		nested:true,
		resistanceRatio: 0,
		prevButton:'.nex_fg_l',//切换按钮
		nextButton:'.nex_fg_r',//切换按钮
	})
	//最新影廊之艺术
	var move_rx5=new Swiper('.move_ys',{//子swiper
		nested:true,
		resistanceRatio: 0,
		prevButton:'.nex_ys_l',//切换按钮
		nextButton:'.nex_ys_r',//切换按钮
	})
	//最新影廊之胶片
	var move_rx6=new Swiper('.move_jp',{//子swiper
		nested:true,
		resistanceRatio: 0,
		prevButton:'.nex_jp_l',//切换按钮
		nextButton:'.nex_jp_r',//切换按钮
	})
	//最新影廊之静物
	var move_rx7=new Swiper('.move_jw',{//子swiper
		nested:true,
		resistanceRatio: 0,
		prevButton:'.nex_jw_l',//切换按钮
		nextButton:'.nex_jw_r',//切换按钮
	})
	//最新影廊之黑白
	var move_rx8=new Swiper('.move_hb',{//子swiper
		nested:true,
		resistanceRatio: 0,
		prevButton:'.nex_hb_l',//切换按钮
		nextButton:'.nex_hb_r',//切换按钮
	})
	//最新影廊之黑白
	var move_rx9=new Swiper('.move_sjsy',{//子swiper
		nested:true,
		resistanceRatio: 0,
		prevButton:'.nex_sjsy_l',//切换按钮
		nextButton:'.nex_sjsy_r',//切换按钮
	})
}









