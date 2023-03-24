<?php
	header("Content-type: text/html; charset=gb2312"); 
	$Attr = $_POST;
	$str = json_encode($Attr);
	$num = file_put_contents("../data/AttrInfo.json",$str);
	echo json_encode($num);
	//,FILE_APPEND