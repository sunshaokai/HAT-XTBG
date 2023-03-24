var FormRepeater = function () {

    return {
        //main function to initiate the module
        init: function () {
        	$('.mt-repeater').each(function(){
        		$(this).repeater({
        			show: function () {
	                	$(this).slideDown();
                        $('.date-picker').datepicker({
                            rtl: App.isRTL(),
                            orientation: "left",
                            autoclose: true
                        });
                        BindDropItem("select[name*='product_category']", "shipment_category", "\u65e0");//нч
		            },

		            hide: function (deleteElement) {
		                if (confirm('\u786e\u8ba4\u5220\u9664?')) {//Are you sure you want to delete this element  //х╥хои╬ЁЩ
		                    $(this).slideUp(deleteElement);
		                }
		            },

		            ready: function (setIndexes) {

		            }

        		});
        	});
        }

    };

}();

jQuery(document).ready(function() {
    FormRepeater.init();
});
