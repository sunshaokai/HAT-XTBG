
(function($) {
	$.fn.validationEngineLanguage = function() {};
	$.validationEngineLanguage = {
		newLang: function() {
			$.validationEngineLanguage.allRules = 	{"required":{    			// Add your regex rules here, you can take telephone as an example
					"regex":"none",
					"alertText": "* \u975e\u7a7a\u9009\u9879.",//非空选项
					"alertTextCheckboxMultiple": "* \u8bf7\u9009\u62e9\u4e00\u4e2a\u5355\u9009\u6846.",//请选择一个单选框
					"alertTextCheckboxe": "* \u8bf7\u9009\u62e9\u4e00\u4e2a\u590d\u9009\u6846."//请选择一个复选框
			        },
					"length":{
						"regex":"none",
						"alertText": "*\u957f\u5ea6\u5fc5\u987b\u5728 ",//长度必须在
						"alertText2": " \u81f3 ",//至
						"alertText3": " \u4e4b\u95f4."//之间
					},
					"maxCheckbox":{
						"regex":"none",
						"alertText": "* \u6700\u591a\u9009\u62e9 ",//最多选择
						"alertText2": " \u9879."//项
					},
					"minCheckbox":{
					    "regex": "none",
					    "alertText": "* \u81f3\u5c11\u9009\u62e9 ",//至少选择
					    "alertText2": " \u9879."//项
					},
					"equals":{
						"regex":"none",
						"alertText": "* \u4e24\u6b21\u8f93\u5165\u4e0d\u4e00\u81f4,\u8bf7\u91cd\u65b0\u8f93\u5165."//两次输入不一致,请重新输入
					},
					"phone":{
						// credit: jquery.h5validate.js / orefalo
						"regex": /^([\+][0-9]{1,3}[ \.\-])?([\(]{1}[0-9]{2,6}[\)])?([0-9 \.\-\/]{3,20})((x|ext|extension)[ ]?[0-9]{1,4})?$/,
						"alertText": "* \u8bf7\u8f93\u5165\u6709\u6548\u7684\u7535\u8bdd\u53f7\u7801."//请输入有效的电话号码
					},
					"email":{
						// Shamelessly lifted from Scott Gonzalez via the Bassistance Validation plugin http://projects.scottsplayground.com/email_address_validation/
						"regex": /^((([a-z]|\d|[!#\$%&'\*\+\-\/=\?\^_`{\|}~]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])+(\.([a-z]|\d|[!#\$%&'\*\+\-\/=\?\^_`{\|}~]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])+)*)|((\x22)((((\x20|\x09)*(\x0d\x0a))?(\x20|\x09)+)?(([\x01-\x08\x0b\x0c\x0e-\x1f\x7f]|\x21|[\x23-\x5b]|[\x5d-\x7e]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])|(\\([\x01-\x09\x0b\x0c\x0d-\x7f]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF]))))*(((\x20|\x09)*(\x0d\x0a))?(\x20|\x09)+)?(\x22)))@((([a-z]|\d|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])|(([a-z]|\d|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])([a-z]|\d|-|\.|_|~|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])*([a-z]|\d|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])))\.)+(([a-z]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])|(([a-z]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])([a-z]|\d|-|\.|_|~|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])*([a-z]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])))\.?$/,
						"alertText": "* \u8bf7\u8f93\u5165\u6709\u6548\u7684\u90ae\u4ef6\u5730\u5740."//请输入有效的邮件地址
					},
					"integer":{
						"regex": /^[\-\+]?\d+$/,
						"alertText": "* \u8bf7\u8f93\u5165\u6709\u6548\u7684\u6574\u6570."//请输入有效的整数
					},
					"number":{
						// Number, including positive, negative, and floating decimal. Credit: bassistance
						"regex": /^[\-\+]?(?:\d+|\d{1,3}(?:,\d{3})+)(?:\.\d+)$/,
						"alertText": "* \u8bf7\u8f93\u5165\u6709\u6548\u7684\u6d6e\u70b9\u6570."//请输入有效的浮点数
					},
					"date":{
						// Date in ISO format. Credit: bassistance
                         "regex":/^\d{4}[\/\-]\d{1,2}[\/\-]\d{1,2}$/,
                         "alertText": "* \u8bf7\u8f93\u5165\u6709\u6548\u7684\u65e5\u671f,\u5982:2008-08-08."//请输入有效的日期,如:2008-08-08
					},
                         
                    "ipv4":{
                    	"regex": /^([1-9][0-9]{0,2})+\.([1-9][0-9]{0,2})+\.([1-9][0-9]{0,2})+\.([1-9][0-9]{0,2})+$/,
                    	"alertText": "* \u8bf7\u8f93\u5165\u6709\u6548\u7684IP."//请输入有效的
                    },
                    "url":{
                    	"regex":/^(https?|ftp):\/\/(((([a-z]|\d|-|\.|_|~|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])|(%[\da-f]{2})|[!\$&'\(\)\*\+,;=]|:)*@)?(((\d|[1-9]\d|1\d\d|2[0-4]\d|25[0-5])\.(\d|[1-9]\d|1\d\d|2[0-4]\d|25[0-5])\.(\d|[1-9]\d|1\d\d|2[0-4]\d|25[0-5])\.(\d|[1-9]\d|1\d\d|2[0-4]\d|25[0-5]))|((([a-z]|\d|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])|(([a-z]|\d|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])([a-z]|\d|-|\.|_|~|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])*([a-z]|\d|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])))\.)+(([a-z]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])|(([a-z]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])([a-z]|\d|-|\.|_|~|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])*([a-z]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])))\.?)(:\d*)?)(\/((([a-z]|\d|-|\.|_|~|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])|(%[\da-f]{2})|[!\$&'\(\)\*\+,;=]|:|@)+(\/(([a-z]|\d|-|\.|_|~|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])|(%[\da-f]{2})|[!\$&'\(\)\*\+,;=]|:|@)*)*)?)?(\?((([a-z]|\d|-|\.|_|~|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])|(%[\da-f]{2})|[!\$&'\(\)\*\+,;=]|:|@)|[\uE000-\uF8FF]|\/|\?)*)?(\#((([a-z]|\d|-|\.|_|~|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])|(%[\da-f]{2})|[!\$&'\(\)\*\+,;=]|:|@)|\/|\?)*)?$/,
                    	"alertText": "* \u8bf7\u8f93\u5165\u6709\u6548\u7684\u7f51\u5740."//请输入有效的网址
                    },
					"onlyNumber":{
						"regex":/^[0-9\ ]+$/,
						"alertText": "* \u8bf7\u8f93\u5165\u6570\u5b57."//请输入数字
					},
					"noSpecialCaracters":{
						"regex":/^[0-9a-zA-Z]+$/,
						"alertText": "* \u8bf7\u8f93\u5165\u82f1\u6587\u5b57\u6bcd\u548c\u6570\u5b57."//请输入英文字母和数字
					},
					"ajaxUser":{
						"file":"validateUser.php",
						"extraData":"name=eric",
						"alertTextOk": "* \u5e10\u53f7\u53ef\u4ee5\u4f7f\u7528.",//帐号可以使用
						"alertTextLoad": "* \u68c0\u67e5\u4e2d, \u8bf7\u7a0d\u540e...",//检查中, 请稍后..
						"alertText": "* 帐号不能使用."//帐号不能使用
					},
					"ajaxName":{
						"file":"validateUser.php",
						"alertText": "* \u540d\u5b57\u5df2\u88ab\u5360\u7528.",//名字已被占用
						"alertTextOk": "* \u540d\u5b57\u53ef\u7528.",//名字可用
						"alertTextLoad": "* \u68c0\u67e5\u4e2d, \u8bf7\u7a0d\u540e..."//检查中, 请稍后...
					},
					"onlyLetter":{
						"regex":/^[a-zA-Z\ \']+$/,
						"alertText": "* \u53ea\u5141\u8bb8\u4f7f\u7528\u5b57\u6bcd."//只允许使用字母
					},
					"validate2fields":{
    					"nname":"validate2fields",
    					"alertText": "* \u5fc5\u987b\u6307\u5b9a\u540d\u5b57\u548c\u59d3\u6c0f."//必须指定名字和姓氏
					},
    				"validate2time":{ 
         				"nname":"validate2time", 
         				"alertText": "* \u7ed3\u675f\u65f6\u95f4\u5fc5\u987b\u665a\u4e8e\u5f00\u59cb\u65f6\u95f4."//结束时间必须晚于开始时间
    				}
				};
					
		}
	};
})(jQuery);

$(document).ready(function() {	
	$.validationEngineLanguage.newLang();
});