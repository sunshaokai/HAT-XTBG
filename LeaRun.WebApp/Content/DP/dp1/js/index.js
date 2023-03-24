// 柱状图1模块
(function () {
  // 实例化对象
  var myChart = echarts.init(document.querySelector(".bar .chart"));
  // 指定配置和数据
  var option = {
    color: ["#2f89cf"],
    tooltip: {
      trigger: "axis",
      axisPointer: {
        // 坐标轴指示器，坐标轴触发有效
        type: "shadow" // 默认为直线，可选为：'line' | 'shadow'
      }
    },
    grid: {
      left: "0%",
      top: "10px",
      right: "0%",
      bottom: "4%",
      containLabel: true
    },
    xAxis: [
      {
        type: "category",
        data: [
          "旅游行业",
          "教育培训",
          "游戏行业",
          "医疗行业",
          "电商行业",
          "社交行业",
          "金融行业"
        ],
        axisTick: {
          alignWithLabel: true
        },
        axisLabel: {
          textStyle: {
            color: "rgba(255,255,255,.6)",
            fontSize: "12"
          }
        },
        axisLine: {
          show: false
        }
      }
    ],
    yAxis: [
      {
        type: "value",
        axisLabel: {
          textStyle: {
            color: "rgba(255,255,255,.6)",
            fontSize: "12"
          }
        },
        axisLine: {
          lineStyle: {
            color: "rgba(255,255,255,.1)"
            // width: 1,
            // type: "solid"
          }
        },
        splitLine: {
          lineStyle: {
            color: "rgba(255,255,255,.1)"
          }
        }
      }
    ],
    series: [
      {
        name: "直接访问",
        type: "bar",
        barWidth: "35%",
        data: [200, 300, 300, 900, 1500, 1200, 600],
        itemStyle: {
          barBorderRadius: 5
        }
      }
    ]
  };

  // 把配置给实例对象
  //myChart.setOption(option);
  window.addEventListener("resize", function () {
    myChart.resize();
  });

  // 数据变化
  var dataAll = [
    { year: "2019", data: [200, 300, 300, 900, 1500, 1200, 600] },
    { year: "2020", data: [300, 400, 350, 800, 1800, 1400, 700] }
  ];

  document.querySelector(".bar h2").addEventListener("click", function (e) {
    var i = e.target == this.children[0] ? 0 : 1;
    option.series[0].data = dataAll[i].data;
    myChart.setOption(option);
  });
})();

// 折线图定制
(function () {
  // 基于准备好的dom，初始化echarts实例
  var myChart = echarts.init(document.querySelector(".line .chart"));

  // (1)准备数据
  var data = {
    year: [
      [24, 40, 101, 134, 90, 230, 210, 230, 120, 230, 210, 120],
      [40, 64, 191, 324, 290, 330, 310, 213, 180, 200, 180, 79]
    ]
  };

  // 2. 指定配置和数据
  var option = {
    color: ["#00f2f1", "#ed3f35"],
    tooltip: {
      // 通过坐标轴来触发
      trigger: "axis"
    },
    legend: {
      // 距离容器10%
      right: "10%",
      // 修饰图例文字的颜色
      textStyle: {
        color: "#4c9bfd"
      }
      // 如果series 里面设置了name，此时图例组件的data可以省略
      // data: ["邮件营销", "联盟广告"]
    },
    grid: {
      top: "20%",
      left: "3%",
      right: "4%",
      bottom: "3%",
      show: true,
      borderColor: "#012f4a",
      containLabel: true
    },

    xAxis: {
      type: "category",
      boundaryGap: false,
      data: [
        "1月",
        "2月",
        "3月",
        "4月",
        "5月",
        "6月",
        "7月",
        "8月",
        "9月",
        "10月",
        "11月",
        "12月"
      ],
      // 去除刻度
      axisTick: {
        show: false
      },
      // 修饰刻度标签的颜色
      axisLabel: {
        color: "rgba(255,255,255,.7)"
      },
      // 去除x坐标轴的颜色
      axisLine: {
        show: false
      }
    },
    yAxis: {
      type: "value",
      // 去除刻度
      axisTick: {
        show: false
      },
      // 修饰刻度标签的颜色
      axisLabel: {
        color: "rgba(255,255,255,.7)"
      },
      // 修改y轴分割线的颜色
      splitLine: {
        lineStyle: {
          color: "#012f4a"
        }
      }
    },
    series: [
      {
        name: "新增项目",
        type: "line",
        stack: "总量",
        // 是否让线条圆滑显示
        smooth: true,
        data: data.year[0]
      },
      {
        name: "新增技能",
        type: "line",
        stack: "总量",
        smooth: true,
        data: data.year[1]
      }
    ]
  };
  // 3. 把配置和数据给实例对象
  myChart.setOption(option);

  // 重新把配置好的新数据给实例对象
  myChart.setOption(option);
  window.addEventListener("resize", function () {
    myChart.resize();
  });
})();

// 饼形图定制
// 折线图定制
(function () {
  // 基于准备好的dom，初始化echarts实例
  var myChart = echarts.init(document.querySelector(".pie .chart"));
    var dataInfo = new Array();
    var titlename = new Array();
    AjaxJson("/dorm/building_area/GetEmpAgeList?areaid=2", {}, function (data) {
        $.each(data.rows, function (key, val) {
            dataInfo.push({ value: val.value, name: val.name },);
            titlename.push(val.name);
        });
    });
  option = {
    tooltip: {
      trigger: "item",
      formatter: "{a} <br/>{b}: {c} ({d}%)",
      position: function (p) {
        //其中p为当前鼠标的位置
        return [p[0] + 10, p[1] - 10];
      }
    },
    legend: {
      top: "90%",
      itemWidth: 10,
      itemHeight: 10,
        data: titlename,
      textStyle: {
        color: "rgba(255,255,255,.5)",
        fontSize: "12"
      }
    },
    series: [
      {
        name: "年龄分布",
        type: "pie",
        center: ["50%", "42%"],
        radius: ["40%", "60%"],
        color: [
          "#065aab",
          "#066eab",
          "#0682ab",
          "#0696ab",
          "#06a0ab",
          "#06b4ab",
          "#06c8ab",
          "#06dcab",
          "#06f0ab"
        ],
        label: { show: false },
        labelLine: { show: false },
            data: dataInfo
      }
    ]
  };

  // 使用刚指定的配置项和数据显示图表。
  myChart.setOption(option);
  window.addEventListener("resize", function () {
    myChart.resize();
  });
})();
// 学习进度柱状图模块
(function () {
  // 基于准备好的dom，初始化echarts实例
  var myChart = echarts.init(document.querySelector(".bar1 .chart"));
    var dataInfo = new Array();
    var titlename = new Array();
   
    AjaxJson("/dorm/building_area/GetbuildingList?areaid=2", {}, function (data) {
        $.each(data.rows, function (key, val) {
            dataInfo.push(val.rzl);
            titlename.push(val.name);
        });
    });
    var valdata = ["", "", "", "", "", "", "", ""];
    var myColor = ["#1089E7", "#F57474", "#56D0E3", "#F8B448", "#8B78F6", "#1089E7", "#F57474", "#56D0E3"];
  option = {
    //图标位置
    grid: {
      top: "10%",
      left: "22%",
      bottom: "10%"
    },
    xAxis: {
      show: false
    },
    yAxis: [
      {
        show: true,
        data: titlename,
        inverse: true,
        axisLine: {
          show: false
        },
        splitLine: {
          show: false
        },
        axisTick: {
          show: false
        },
        axisLabel: {
          color: "#fff",

          rich: {
            lg: {
              backgroundColor: "#339911",
              color: "#fff",
              borderRadius: 15,
              // padding: 5,
              align: "center",
              width: 15,
              height: 15
            }
          }
        }
      },
      {
        show: true,
        inverse: true,
        data: valdata,
        axisLabel: {
          textStyle: {
            fontSize: 12,
            color: "#fff"
          }
        }
      }
    ],
    series: [
      {
        name: "条",
        type: "bar",
        yAxisIndex: 0,
            data: dataInfo,
        barCategoryGap: 50,
        barWidth: 10,
        itemStyle: {
          normal: {
            barBorderRadius: 20,
            color: function (params) {
              var num = myColor.length;
              return myColor[params.dataIndex % num];
            }
          }
        },
        label: {
          normal: {
            show: true,
            position: "inside",
            formatter: "{c}%"
          }
        }
      },
      {
        name: "框",
        type: "bar",
        yAxisIndex: 1,
        barCategoryGap: 50,
          data: [100, 100, 100, 100, 100, 100, 100, 100],
        barWidth: 15,
        itemStyle: {
          normal: {
            color: "none",
            borderColor: "#00c1de",
            borderWidth: 3,
            barBorderRadius: 15
          }
        }
      }
    ]
  };

  // 使用刚指定的配置项和数据显示图表。
  myChart.setOption(option);
  window.addEventListener("resize", function () {
    myChart.resize();
  });
})();

// 学习进度柱状图模块
(function () {
    // 基于准备好的dom，初始化echarts实例
    var myChart = echarts.init(document.querySelector(".line1 .chart"));
    var dataInfo = new Array();
    var titlename = new Array();

    AjaxJson("/dorm/building_area/GetCatalogList?areaid=2", {}, function (data) {
        $.each(data.rows, function (key, val) {
            
            dataInfo.push(val.FullName);
            titlename.push(val.Code);
        });
    });
    var valdata = ["", "", "", "", "", "", "", "", "", ""];
    var myColor = ["#1089E7", "#F57474", "#56D0E3", "#F8B448", "#8B78F6", "#1089E7", "#F57474", "#56D0E3", "#F57474", "#56D0E3"];
    option = {
        //图标位置
        grid: {
            top: "10%",
            left: "22%",
            bottom: "10%"
        },
        xAxis: {
            show: false
        },
        yAxis: [
            {
                show: true,
                data: titlename,
                inverse: true,
                axisLine: {
                    show: false
                },
                splitLine: {
                    show: false
                },
                axisTick: {
                    show: false
                },
                axisLabel: {
                    color: "#fff",

                    rich: {
                        lg: {
                            backgroundColor: "#339911",
                            color: "#fff",
                            borderRadius: 15,
                            // padding: 5,
                            align: "center",
                            width: 15,
                            height: 15
                        }
                    }
                }
            },
            {
                show: true,
                inverse: true,
                data: valdata,
                axisLabel: {
                    textStyle: {
                        fontSize: 12,
                        color: "#fff"
                    }
                }
            }
        ],
        series: [
            {
                name: "条",
                type: "bar",
                yAxisIndex: 0,
                data: dataInfo,
                barCategoryGap: 50,
                barWidth: 10,
                itemStyle: {
                    normal: {
                        barBorderRadius: 20,
                        color: function (params) {
                            var num = myColor.length;
                            return myColor[params.dataIndex % num];
                        }
                    }
                },
                label: {
                    normal: {
                        show: true,
                        position: "inside",
                        formatter: "{c}%"
                    }
                }
            },
            {
                name: "框",
                type: "bar",
                yAxisIndex: 1,
                barCategoryGap: 50,
                data: [100, 100, 100, 100, 100, 100, 100, 100, 100, 100],
                barWidth: 15,
                itemStyle: {
                    normal: {
                        color: "none",
                        borderColor: "#00c1de",
                        borderWidth: 3,
                        barBorderRadius: 15
                    }
                }
            }
        ]
    };

    // 使用刚指定的配置项和数据显示图表。
    myChart.setOption(option);
    window.addEventListener("resize", function () {
        myChart.resize();
    });
})();

// 折线图 优秀作品
//(function () {
//  // 基于准备好的dom，初始化echarts实例
//  var myChart = echarts.init(document.querySelector(".line1 .chart"));

//  option = {
//    tooltip: {
//      trigger: "axis",
//      axisPointer: {
//        lineStyle: {
//          color: "#dddc6b"
//        }
//      }
//    },
//    legend: {
//      top: "0%",
//      textStyle: {
//        color: "rgba(255,255,255,.5)",
//        fontSize: "12"
//      }
//    },
//    grid: {
//      left: "10",
//      top: "30",
//      right: "10",
//      bottom: "10",
//      containLabel: true
//    },

//    xAxis: [
//      {
//        type: "category",
//        boundaryGap: false,
//        axisLabel: {
//          textStyle: {
//            color: "rgba(255,255,255,.6)",
//            fontSize: 12
//          }
//        },
//        axisLine: {
//          lineStyle: {
//            color: "rgba(255,255,255,.2)"
//          }
//        },

//        data: [
//          "01",
//          "02",
//          "03",
//          "04",
//          "05",
//          "06",
//          "07",
//          "08",
//          "09",
//          "11",
//          "12",
//          "13",
//          "14",
//          "15",
//          "16",
//          "17",
//          "18",
//          "19",
//          "20",
//          "21",
//          "22",
//          "23",
//          "24",
//          "25",
//          "26",
//          "27",
//          "28",
//          "29",
//          "30"
//        ]
//      },
//      {
//        axisPointer: { show: false },
//        axisLine: { show: false },
//        position: "bottom",
//        offset: 20
//      }
//    ],

//    yAxis: [
//      {
//        type: "value",
//        axisTick: { show: false },
//        axisLine: {
//          lineStyle: {
//            color: "rgba(255,255,255,.1)"
//          }
//        },
//        axisLabel: {
//          textStyle: {
//            color: "rgba(255,255,255,.6)",
//            fontSize: 12
//          }
//        },

//        splitLine: {
//          lineStyle: {
//            color: "rgba(255,255,255,.1)"
//          }
//        }
//      }
//    ],
//    series: [
//      {
//        name: "流入",
//        type: "line",
//        smooth: true,
//        symbol: "circle",
//        symbolSize: 5,
//        showSymbol: false,
//        lineStyle: {
//          normal: {
//            color: "#0184d5",
//            width: 2
//          }
//        },
//        areaStyle: {
//          normal: {
//            color: new echarts.graphic.LinearGradient(
//              0,
//              0,
//              0,
//              1,
//              [
//                {
//                  offset: 0,
//                  color: "rgba(1, 132, 213, 0.4)"
//                },
//                {
//                  offset: 0.8,
//                  color: "rgba(1, 132, 213, 0.1)"
//                }
//              ],
//              false
//            ),
//            shadowColor: "rgba(0, 0, 0, 0.1)"
//          }
//        },
//        itemStyle: {
//          normal: {
//            color: "#0184d5",
//            borderColor: "rgba(221, 220, 107, .1)",
//            borderWidth: 12
//          }
//        },
//        data: [
//          30,
//          40,
//          30,
//          40,
//          30,
//          40,
//          30,
//          60,
//          20,
//          40,
//          20,
//          40,
//          30,
//          40,
//          30,
//          40,
//          30,
//          40,
//          30,
//          60,
//          20,
//          40,
//          20,
//          40,
//          30,
//          60,
//          20,
//          40,
//          20,
//          40
//        ]
//      },
//      {
//        name: "流出",
//        type: "line",
//        smooth: true,
//        symbol: "circle",
//        symbolSize: 5,
//        showSymbol: false,
//        lineStyle: {
//          normal: {
//            color: "#00d887",
//            width: 2
//          }
//        },
//        areaStyle: {
//          normal: {
//            color: new echarts.graphic.LinearGradient(
//              0,
//              0,
//              0,
//              1,
//              [
//                {
//                  offset: 0,
//                  color: "rgba(0, 216, 135, 0.4)"
//                },
//                {
//                  offset: 0.8,
//                  color: "rgba(0, 216, 135, 0.1)"
//                }
//              ],
//              false
//            ),
//            shadowColor: "rgba(0, 0, 0, 0.1)"
//          }
//        },
//        itemStyle: {
//          normal: {
//            color: "#00d887",
//            borderColor: "rgba(221, 220, 107, .1)",
//            borderWidth: 12
//          }
//        },
//        data: [
//          50,
//          30,
//          50,
//          60,
//          10,
//          50,
//          30,
//          50,
//          60,
//          40,
//          60,
//          40,
//          80,
//          30,
//          50,
//          60,
//          10,
//          50,
//          30,
//          70,
//          20,
//          50,
//          10,
//          40,
//          50,
//          30,
//          70,
//          20,
//          50,
//          10,
//          40
//        ]
//      }
//    ]
//  };

//  // 使用刚指定的配置项和数据显示图表。
//  myChart.setOption(option);
//  window.addEventListener("resize", function () {
//    myChart.resize();
//  });
//})();

// 点位分布统计模块
(function () {
  // 1. 实例化对象
    var myChart = echarts.init(document.querySelector(".pie1  .chart"));
    var dataInfo = new Array();
    var titlename = new Array();
    AjaxJson("/dorm/building_area/GetEmpXBList?areaid=2", {}, function (data) {
        $.each(data.rows, function (key, val) {
            dataInfo.push({ value: val.value, name: val.name },);
            titlename.push(val.name);
        });
    });
  // 2. 指定配置项和数据
  var option = {
    legend: {
      top: "90%",
      itemWidth: 10,
      itemHeight: 10,
      textStyle: {
        color: "rgba(255,255,255,.5)",
        fontSize: "12"
      }
    },
    tooltip: {
      trigger: "item",
      formatter: "{a} <br/>{b} : {c} ({d}%)"
    },
    // 注意颜色写的位置
    color: [
      "#006cff",
      "#60cda0"
    ],
    series: [
      {
        name: "性别统计",
        type: "pie",
        // 如果radius是百分比则必须加引号
        radius: ["10%", "70%"],
        center: ["50%", "42%"],
        roseType: "radius",
            data: dataInfo,
        // 修饰饼形图文字相关的样式 label对象
        label: {
          fontSize: 10
        },
        // 修饰引导线样式
        labelLine: {
          // 连接到图形的线长度
          length: 10,
          // 连接到文字的线长度
          length2: 10
        }
      }
    ]
  };

  // 3. 配置项和数据给我们的实例化对象
  myChart.setOption(option);
  // 4. 当我们浏览器缩放的时候，图表也等比例缩放
  window.addEventListener("resize", function () {
    // 让我们的图表调用 resize这个方法
    myChart.resize();
  });
})();


//各种图形需要的数据结构：
// 
//pie图：
/* [
    { name: 'Firefox', value: 45.0 },
    { name: 'IE', value: 26.8 },
    { name: 'Safari', value: 8.5 },
    { name: 'Opera', value: 6.2 },
    { name: '其他', value: 0.7 }];

  Line图、Bar图：
[
    { group: 'Beijing', name: '1月', value: 10 },
    { group: 'Beijing', name: '2月', value: 15 },
    { group: 'Beijing', name: '3月', value: 12 },
    { group: 'Beijing', name: '4月', value: 14 },
    { group: 'Tokyo', name: '1月', value: 12 },
    { group: 'Tokyo', name: '2月', value: 15 },
    { group: 'Tokyo', name: '3月', value: 2 },
    { group: 'Tokyo', name: '4月', value: 14 }];

//散点图
        var dataAll = [
        [
            [10.0, 8.04],
            [8.0, 6.95],
            [13.0, 7.58],
            [9.0, 8.81],
            [11.0, 8.33],
            [14.0, 9.96],
            [6.0, 7.24],
            [4.0, 4.26],
            [12.0, 10.84],
            [7.0, 4.82],
            [5.0, 5.68]
        ],
        [
            [10.0, 9.14],
            [8.0, 8.14],
            [13.0, 8.74],
            [9.0, 8.77],
            [11.0, 9.26],
            [14.0, 8.10],
            [6.0, 6.13],
            [4.0, 3.10],
            [12.0, 9.13],
            [7.0, 7.26],
            [5.0, 4.74]
        ],
        [
            [10.0, 7.46],
            [8.0, 6.77],
            [13.0, 12.74],
            [9.0, 7.11],
            [11.0, 7.81],
            [14.0, 8.84],
            [6.0, 6.08],
            [4.0, 5.39],
            [12.0, 8.15],
            [7.0, 6.42],
            [5.0, 5.73]
        ],
        [
            [8.0, 6.58],
            [8.0, 5.76],
            [8.0, 7.71],
            [8.0, 8.84],
            [8.0, 8.47],
            [8.0, 7.04],
            [8.0, 5.25],
            [19.0, 12.50],
            [8.0, 5.56],
            [8.0, 7.91],
            [8.0, 6.89]
        ]
        ];

    */

//判断数组中是否包含某个元素
Array.prototype.contains = function (obj) {
    var i = this.length;
    while (i--) {
        if (this[i] === obj) {
            return true;
        }
    }
    return false;
}

var MyECharts = {
    //格式化数据
    ChartDataFormate: {
        FormateNOGroupData: function (data) {
            var categories = [];
            var colors = [];
            var datas = [];
            for (var i = 0; i < data.length; i++) {
                categories.push(data[i].name || '');
                colors.push(data[i].otherA || '');
                temp_series = { value: data[i].value || 0, name: data[i].name };
                datas.push(temp_series);
            }
            return { category: categories, color: colors, data: datas };
        },
        //处理分组数据，数据格式：group：XXX，name：XXX，value：XXX用于折线图、柱形图（分组，堆积）
        //参数：数据、展示类型
        FormatGroupData: function (data, type) {
            var groups = new Array();
            var names = new Array();
            var types = new Array();
            var otherA = new Array();
            var markPoint = new Array();
            var markLine = new Array();
            var series = new Array();
            for (var i = 0; i < data.length; i++) {
                if (!groups.contains(data[i].group)) {
                    groups.push(data[i].group);
                }
                if (!names.contains(data[i].name)) {
                    names.push(data[i].name);
                }
                //if (!types.contains(data[i].type)) {
                types.push(data[i].type);
                //}
                if (!markPoint.contains(data[i].markPoint)) {
                    markPoint.push(data[i].markPoint);
                }
                if (!otherA.contains(data[i].otherA)) {
                    otherA.push(data[i].otherA);
                }
                if (!markLine.contains(data[i].markLine)) {
                    markLine.push(data[i].markLine);
                }
            }
            for (var i = 0; i < groups.length; i++) {
                var temp_series = {};
                var temp_data = new Array();
                var temp_otherA = new Array();
                for (var j = 0; j < data.length; j++) {
                    for (var k = 0; k < names.length; k++)
                        if (groups[i] == data[j].group && data[j].name == names[k]) {
                            temp_data.push(data[j].value);
                            temp_otherA.push(data[j].otherA);
                        }
                }
                temp_series = {
                    name: groups[i], type: types[i], data: temp_data, markPoint: markPoint[i], otherA: temp_otherA, markLine: markLine[i], itemStyle: {
                        normal: {
                            label: {
                                show: true, //开启显示
                                position: 'top', //在上方显示
                                textStyle: { //数值样式
                                    color: 'black',
                                    fontSize: 8
                                }
                            }
                        }
                    }
                };
                series.push(temp_series);
            }

            return { legend: groups, category: names, series: series };
        }
    },
    //生成图形
    ChartOptionTemplates: {
        //柱状图
        Bar: function (title, subtext, data) {
            var datas = MyECharts.ChartDataFormate.FormatGroupData(data, 'bar');
            var option = {
                title: {
                    text: title || '',
                    subtext: subtext || ''
                },
                legend: {
                    data: datas.legend,
                    y: 'bottom'
                },
                tooltip: {
                    trigger: 'axis',
                    transitionDuration: 0
                },
                calculable: true,
                toolbox: {
                    show: true,
                    feature: {
                        mark: { show: true },
                        dataView: { show: true, readOnly: false },
                        magicType: { show: true, type: ['line', 'bar'] },
                        restore: { show: true },
                        saveAsImage: { show: true }
                    }
                },
                xAxis: [
                    {
                        type: 'category',
                        data: datas.category,

                    }
                ],
                yAxis: [
                    {
                        type: 'value'
                    }
                ],
                series: datas.series
            };
            return option;
        },
        //折线图
        Line: function (title, subtext, data) {
            var datas = MyECharts.ChartDataFormate.FormatGroupData(data, 'line');
            var option = {
                title: {
                    text: title || '',
                    subtext: subtext || ''
                },
                legend: {
                    data: datas.legend,
                    y: 'bottom'
                },
                tooltip: {
                    show: true,
                    trigger: 'axis'//是否将所有的提示框整合到一起

                },
                toolbox: {
                    show: true,
                    feature: {
                        mark: { show: true },
                        dataView: { show: true, readOnly: false },
                        magicType: { show: true, type: ['line', 'bar'] },
                        restore: { show: true },
                        saveAsImage: { show: true }
                    }
                },
                xAxis: [
                    {
                        type: 'category',
                        data: datas.category,
                        boundaryGap: false,//是否在竖线上显示
                        //显示网格线
                        splitLine: {
                            show: true
                        }
                    }
                ],
                yAxis: [
                    {
                        type: 'value'
                    }
                ],
                series: datas.series
            };
            return option;
        },
        //饼图
        Pie: function (title, subtext, data) {
            var datas = MyECharts.ChartDataFormate.FormateNOGroupData(data);
            var option = {
                color: datas.color,

               
                tooltip: {
                    show: true,
                    trigger: 'item',
                    formatter: "{a} <br/>{b} : {c} ({d}%)"
                },
                
                legend: {
                    //orient: 'vertical',
                    y: 'bottom',
                    textStyle: {
                        color: "rgba(255,255,255,.5)",
                        fontSize: "12"
                    },
                    data: datas.category
                },
                series: [
                    {
                        name: title,
                        type: 'pie',
                        radius: '55%',
                        center: ['50%', '60%'],
                        //label: {
                        //    //{c|{c}}   前面的c代表样式可以在rich中自定义样式，后面的{c}代表数值，中间需要用|符号隔开
                        //    formatter: '{a|{a}}{abg|}\n{hr|}\n  {b|{b}：}{c|{c}}  {per|{d}%}  ',
                        //    backgroundColor: '#F6F8FC',
                        //    borderColor: '#8C8D8E',
                        //    borderWidth: 1,
                        //    borderRadius: 4,
                        //    rich: {
                        //        a: {
                        //            color: '#6E7079',
                        //            lineHeight: 22,
                        //            align: 'center'
                        //        },
                        //        hr: {
                        //            borderColor: '#8C8D8E',
                        //            width: '100%',
                        //            borderWidth: 1,
                        //            height: 0
                        //        },
                        //        b: {
                        //            color: '#4C5058',
                        //            fontSize: 14,
                        //            fontWeight: 'bold',
                        //            lineHeight: 33
                        //        },
                        //        c: {
                        //            color: 'black',
                        //            fontSize: 14,
                        //            fontWeight: 'bold',
                        //            lineHeight: 33
                        //        },
                        //        per: {
                        //            color: '#fff',
                        //            backgroundColor: '#4C5058',
                        //            padding: [3, 4],
                        //            borderRadius: 4
                        //        }
                        //    }
                        //},
                        data: datas.data,
                        itemStyle: {
                            emphasis: {
                                shadowBlur: 10,
                                shadowOffsetX: 0,
                                shadowColor: 'rgba(0, 0, 0, 0.5)'
                            }
                        }
                    }
                ]
            };
            return option;
        },
        //散点图
        Scatter: function (title, subtext, data) {
            var markLineOpt = {
                animation: false,
                label: {
                    normal: {
                        formatter: 'y = 0.5 * x + 3',
                        textStyle: {
                            align: 'right'
                        }
                    }
                },
                lineStyle: {
                    normal: {
                        type: 'solid'
                    }
                },
                tooltip: {
                    formatter: 'y = 0.5 * x + 3'
                },
                data: [[{
                    coord: [0, 3],
                    symbol: 'none'
                }, {
                    coord: [20, 13],
                    symbol: 'none'
                }]]
            };


            var option = {
                title: {
                    text: 'Anscombe\'s quartet',
                    x: 'center',
                    y: 0
                },
                grid: [
                    { x: '7%', y: '7%', width: '38%', height: '38%' },
                    { x2: '7%', y: '7%', width: '38%', height: '38%' },
                    { x: '7%', y2: '7%', width: '38%', height: '38%' },
                    { x2: '7%', y2: '7%', width: '38%', height: '38%' }
                ],
                tooltip: {
                    formatter: 'Group {a}: ({c})'
                },
                xAxis: [
                    { gridIndex: 0, min: 0, max: 20 },
                    { gridIndex: 1, min: 0, max: 20 },
                    { gridIndex: 2, min: 0, max: 20 },
                    { gridIndex: 3, min: 0, max: 20 }
                ],
                yAxis: [
                    { gridIndex: 0, min: 0, max: 15 },
                    { gridIndex: 1, min: 0, max: 15 },
                    { gridIndex: 2, min: 0, max: 15 },
                    { gridIndex: 3, min: 0, max: 15 }
                ],
                series: [
                    {
                        name: 'I',
                        type: 'scatter',
                        xAxisIndex: 0,
                        yAxisIndex: 0,
                        data: data[0],
                        markLine: markLineOpt
                    },
                    {
                        name: 'II',
                        type: 'scatter',
                        xAxisIndex: 1,
                        yAxisIndex: 1,
                        data: data[1],
                        markLine: markLineOpt
                    },
                    {
                        name: 'III',
                        type: 'scatter',
                        xAxisIndex: 2,
                        yAxisIndex: 2,
                        data: data[2],
                        markLine: markLineOpt
                    },
                    {
                        name: 'IV',
                        type: 'scatter',
                        xAxisIndex: 3,
                        yAxisIndex: 3,
                        data: data[3],
                        markLine: markLineOpt
                    }
                ]
            };
            return option;
        },

    },
    //图形展示
    //参数：图形option、图形显示区域id
    RenderChart: function (option, containerId) {
        var container = eval("document.getElementById('" + containerId + "');");//获取图形显示区域
        var myChart = echarts.init(container);
        myChart.clear();//为echarts清空画布缓存
        myChart.setOption(option);// 为echarts对象加载数据 
    }
};