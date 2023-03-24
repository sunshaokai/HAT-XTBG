//创建柱状图
function GetHistogram(data) {
    //debugger
    Highcharts.setOptions({
        lang: {
            printChart: "打印图表",
            downloadJPEG: "下载JPEG 图片",
            downloadPDF: "下载PDF文档",
            downloadPNG: "下载PNG 图片",
            downloadSVG: "下载SVG 矢量图",
            exportButtonTitle: "导出图片"
        }
    });
    var chart = new Highcharts.Chart({
        //chart: {
        //    renderTo: 'container',
        //    type: 'column',
        //    margin: 75,
        //    options3d: {
        //        enabled: true,
        //        alpha: 15,
        //        beta: 15,
        //        depth: 50,
        //        viewDistance: 25
        //    }
        //},
        chart: data.chartInfo,
        title: {
            text: data.title
        },

        subtitle: {
            text: data.subtitle
        },
        credits: {
            enabled: false
        },
        //exporting: {
        //    enabled: true
        //},
        //plotOptions: {
        //    column: {
        //        depth: 25
        //    }
        //},
        //plotOptions: {
        //    pie: {
        //        allowPointSelect: true,
        //        cursor: 'pointer',
        //        depth: 35,
        //        dataLabels: {
        //            enabled: true,
        //            format: '{point.name}'
        //        }
        //    }
        //},
        plotOptions: data.plotOptions,
        yAxis: {
            min: 0,
            title: {
                text: data.yAxisInfo.Title
            }
        },
         xAxis: data.xAxisInfo,
        //xAxis: {
        //    categories: ['Apples', 'Oranges']
        //},
        series: data.SeriesList
    });
    //debugger
    //chart.reflow();

    return chart;
}