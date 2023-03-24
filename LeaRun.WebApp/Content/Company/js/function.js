/** apple event **/
$(function() {
	$("img[rel]").overlay({mask:'#3e3e3e', effect: 'apple'});
});
/** font-size **/
$(function(){
	$('#font a')
	   .css({cursor:'pointer', fontWeight:'normal'})
	   .click(function (){
		$(this)
		 .css('color','#ff6600') //µã»÷µÄÑÕÉ«
		 .siblings().css('color','#000');
		var FontSize = $(this).attr('title');
		$('#description').css('font-size', FontSize)
	   }
	)
});
$(document).ready(function(){
	var arrLinks = $(".total-font");
	arrLinks.each(function(){
		var s = $(this).text(),l=$(this).text().length,n=160;
		if(l>n){
			$(this).attr("title",s);
			s=$(this).text(s.substring(0,n)+"...");
		}
	});
});