
var isOpera = Object.prototype.toString.call(window.opera) == '[object Opera]',

	guiValuePairs = [
		["size", "px"],
		["minversion", ""],
		["quiet", "modules"],
		["radius", "%"],
		["fontsize", "%"],
		["imagesize", "%"]
	],

	updateGui = function () {

	    for (var idx in guiValuePairs) {

	        var pair = guiValuePairs[idx],
				$label = $('label[for="' + pair[0] + '"]');

	        $label.text($label.text().replace(/:.*/, ': ' + $('#' + pair[0]).val() + pair[1]));
	    }
	},

	updateQrCode = function () {

	    //var options = {
	    //    render: $("#render").val(),
	    //    ecLevel: $("#eclevel").val(),
	    //    minVersion: parseInt($("#minversion").val(), 10),
	    //    color: $("#color").val(),
	    //    bgColor: $("#bg-color").val(),
	    //    text: $("#text").val(),
	    //    size: parseInt($("#size").val(), 10),
	    //    radius: parseInt($("#radius").val(), 10) * 0.01,
	    //    quiet: parseInt($("#quiet").val(), 10),

	    //    mode: parseInt($("#mode").val(), 10),

	    //    label: $("#label").val(),
	    //    labelsize: parseInt($("#fontsize").val(), 10) * 0.01,
	    //    fontname: $("#font").val(),
	    //    fontcolor: $("#fontcolor").val(),

	    //    image: $("#img-buffer")[0],
	    //    imagesize: parseInt($("#imagesize").val(), 10) * 0.01
	    //};
	    var options = {
	        bgColor: "#ffffff",
	        color: "#333333",
	        ecLevel: "H",
	        fontcolor: "#ff9818",
	        fontname: "Ubuntu",
	        image: $("#img-buffer")[0],
	        imagesize: 0.23,
	        label: "常州大学",
	        labelsize: 0.11,
	        minVersion: 6,
	        mode: 4,//2是文字4是图片logo
	        quiet: 1,
	        radius: 0.5,
	        render: "image",
	        size: 206,
	        text: text
	    };
        
	    $("#"+id).empty().qrcode(options);
	},

	update = function () {

	    updateGui();
	    updateQrCode();
	},

	onImageInput = function () {

	    var input = $("#image")[0];

	    if (input.files && input.files[0]) {

	        var reader = new FileReader();

	        reader.onload = function (event) {
	            $("#img-buffer").attr("src", event.target.result);
	            $("#mode").val("4");
	            setTimeout(update, 250);
	        };
	        reader.readAsDataURL(input.files[0]);
	    }
	},

	download = function (event) {

	    var data = $("#container canvas")[0].toDataURL('image/png');
	    $("#download").attr("href", data);
	};



