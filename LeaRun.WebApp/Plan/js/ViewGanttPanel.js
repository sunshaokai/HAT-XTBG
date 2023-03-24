TaskPriority = {
    Low: 0,
    Normal: 1,
    High: 2
};

/* 导入Project的弹出窗口 */
Ext.define('MSProjectImportPanel', {
    // extend : 'Ext.form.Panel',
    extend: 'Ext.window.Window',
    width: 400,
    frame: true,
    modal: 'true',
    title: '导入Project文件',
    bodyPadding: '10 10 0',
    layout: "fit",
    defaults: {
        anchor: '100%',
        allowBlank: false,
        //labelWidth: 50,
        msgTarget: 'side'

    },
    initComponent: function () {
        this.addEvents('dataavailable');
        var w = this;
        Ext.apply(this, {
            items: [new Ext.form.Panel(
                    {
                        items: [{
                            xtype: 'filefield',
                            id: 'form-file',
                            emptyText: '上传 .mpp 文件',
                            fieldLabel: '选择文件',
                            labelWidth: 60,
                            width: 360,
                            name: 'file',
                            buttonText: '选择文件',
                            buttonConfig: {
                                iconCls: 'upload-icon'
                            }
                        }],
                        buttons: [{
                            text: '上传',
                            handler: function () {
                                var panel = this.up('form');
                                var form = panel.getForm();
                                if (form.isValid()) {
                                    form.submit({
                                        url: APIVAR.url.upload + '&pid=' + pid,
                                        waitMsg: '正在加载数据...',
                                        failure: function (form, action) {
                                            msg('上传出错', '请确认上传文件格式是否正确. 错误位置: ' + action.result.msg);
                                        },
                                        success: function (form, action) {
                                            // w.fireEvent('dataavailable',
                                            // panel,
                                            // action.result.data);
                                            location.reload();
                                        }
                                    });
                                }
                            }
                        },
                        {
                            text: '重置',
                            handler: function () {
                                this.up('form').getForm().reset();
                            }
                        }]
                    })]

        });
        this.callParent(arguments);
    }
});

var pTypes = new Ext.data.SimpleStore({
    fields: ["Code", "FullName"],
    //autoLoad: true,

    proxy: {
        type: 'ajax',
        url: '/CommonModule/DataDictionary/BinDingItemsJson',
        reader: {
            type: 'json'
        },
        actionMethods: {
            read: 'POST'
        },

    }
});
pTypes.load({ params: { Code: 'jhjdlx' } });

var msg = function (title, msg) {
    Ext.Msg.show({
        title: title,
        msg: msg,
        minWidth: 200,
        modal: true,
        icon: Ext.Msg.INFO,
        buttons: Ext.Msg.OK
    });
};

Ext
		.define(
				"MyApp.DemoGanttPanel",
				{
				    extend: "Gnt.panel.Gantt",
				    requires: ['Gnt.plugin.TaskContextMenu',
							'Gnt.column.StartDate', 'Gnt.column.EndDate',
							'Gnt.column.Duration', 'Gnt.column.PercentDone',
							'Gnt.column.ResourceAssignment',
							'Sch.plugin.TreeCellEditing', 'Sch.plugin.Pan'],
				    rightLabelField: 'Responsible',
				    highlightWeekends: true,
				    showTodayLine: true,
				    readOnly: true,
				    loadMask: true,
				    enableProgressBarResize: true,

				    initComponent: function () {

				        Ext
								.apply(
										this,
										{
										    enableBaseline: true,
										    baselineVisible: false,
										    lockedGridConfig: {
										        width: 650,
										        title: '任务列表',
										        collapsible: true
										    },

										    // Experimental
										    schedulerConfig: {
										        collapsible: true,
										        title: '甘特图'
										    },

										    leftLabelField: {
										        dataIndex: 'Name',
										        editor: {
										            xtype: 'textfield'
										        }
										    },

										    // Define an HTML template for the
										    // tooltip
										    tooltipTpl: new Ext.XTemplate(
													'<h4 class="tipHeader">{Name}</h4>',
													'<table class="taskTip">',
													'<tr><td>开始:</td> <td align="right">{[Ext.Date.format(values.StartDate, "y-m-d")]}</td></tr>',
													'<tr><td>结束:</td> <td align="right">{[Ext.Date.format(Ext.Date.add(values.EndDate, Ext.Date.MILLI, -1), "y-m-d")]}</td></tr>',
													'<tr><td>进度:</td><td align="right">{PercentDone}%</td></tr>',
													'</table>').compile(),

										    eventRenderer: function (task) {
										        return {
										            style: 'background-color: #' + task.data.TaskColor
										        };
										    },

										    // Define the static columns
										    columns: [
													// column displaying task
													// color
													{
													    header: 'Color',
													    xtype: 'templatecolumn',
													    header: "标记",
													    width: 50,
													    tdCls: 'sch-column-color',
													    // locked: true,
													    field: {
													        allowBlank: false
													    },
													    tpl: '<div class="color-column-inner" style="background-color:#{TaskColor}">&nbsp;</div>',
													    listeners: {
													        click: function (
																	panel, el,
																	a, b,
																	event,
																	record) {
													            event
																		.stopEvent();
													            this.rec = record;
													            this
																		.showColumnMenu(
																				el,
																				event,
																				record);
													        }
													    },
													    showColumnMenu: function (
																el, event, rec) {
													        // if color menu is
													        // not present,
													        // create a new
													        // Ext.menu.Menu
													        // instance
													        if (!this.colorMenu) {
													            this.colorMenu = new Ext.menu.Menu(
																		{
																		    cls: 'gnt-locked-colormenu',
																		    plain: true,
																		    items: [{
																		        text: '修改任务颜色',
																		        menu: {
																		            showSeparator: false,
																		            items: [Ext
																							.create(
																									'Ext.ColorPalette',
																									{
																									    listeners: {
																									        select: function (
																													cp,
																													color) {
																									            this.tpl
																														.apply({
																														    TaskColor: color
																														});
																									            // 'TaskColor'必须在model里面定义好
																									            this.rec
																														.set(
																																'TaskColor',
																																color);
																									        },
																									        scope: this
																									    }
																									})]
																		        }
																		    }]
																		});
													        }

													        this.colorMenu
																	.showAt(event.xy);
													    }
													},
													// wbs列有问题
													new Gnt.column.WBS(),

													{
													    xtype: 'treecolumn',
													    header: '任务名称',
													    sortable: true,
													    dataIndex: 'Name',
													    width: 200,
													    // locked: true,
													    field: {
													        allowBlank: false
													    },
													    renderer: function (v,
																meta, r) {
													        if (!r.data.leaf)
													            meta.tdCls = 'sch-gantt-parent-cell';

													        return v;
													    }
													},
													/*
													 * { xtype :
													 * 'startdatecolumn',
													 * header: '开始时间' },
													 */
													new Gnt.column.StartDate({
													    // xtype:
													    // 'startdatecolumn',
													    format: 'Y-m-d',
													    header: '计划开始时间'
													}),
													/*
													 * { xtype :
													 * 'enddatecolumn', hidden :
													 * true, header: '结束时间' },
													 */
													new Gnt.column.EndDate({
													    // xtype:
													    // 'startdatecolumn',
													    format: 'Y-m-d',
													    header: '计划结束时间'

													}),
													{
													    xtype: 'durationcolumn',
													    width: 50,
													    header: '工期'
													},
                                                    {
                                                        width: 100,
                                                        header: '节点类型',
                                                        dataIndex: 'ptype',
                                                        editor: {
                                                            xtype: 'combobox',
                                                            queryMode: 'local',
                                                            valueField: 'Code',
                                                            displayField: 'FullName',
                                                            store: pTypes,
                                                            Editable: false,
                                                            width: 150
                                                        },
                                                        renderer: function (Code) {
                                                            var recordIndex = pTypes.find('Code', Code);

                                                            if (recordIndex === -1) {
                                                                return Code;
                                                            }
                                                            return pTypes.getAt(recordIndex).get('FullName');
                                                        }
                                                    },
													//{
													//    xtype: 'percentdonecolumn',
													//    width: 50,
													//    header: '完成率'
													//},

													// 前置任务， 工期， 部门，负责人，资源
                                                    //{

                                                    //    width: 50,
                                                    //    header: '责任人'

                                                    //},

													//{
													//    width: 50,
													//    header: '前置任务',
													//    xtype: 'predecessorcolumn'
													//},

													//{
													//    width: 50,
													//    header: '后继任务',
													//    xtype: 'successorcolumn'
													//}
										    ],

										    // Define the buttons that are
										    // available for user interaction
										    tbar: this.createToolbar()

										});

				        this.callParent(arguments);
				    },

				    createToolbar: function () {
				        return [
								{
								    xtype: 'buttongroup',
								    title: '视图',
								    columns: 3,
								    items: [{
								        iconCls: 'icon-prev',
								        text: '后退',
								        scope: this,
								        handler: function () {
								            this.shiftPrevious();
								        }
								    }, {
								        iconCls: 'icon-next',
								        text: '前进',
								        scope: this,
								        handler: function () {
								            this.shiftNext();
								        }
								    }, {
								        text: '折叠所有',
								        iconCls: 'icon-collapseall',
								        scope: this,
								        handler: function () {
								            this.collapseAll();
								        }
								    }, {
								        text: '全屏',
								        iconCls: 'icon-fullscreen',
								        disabled: !this._fullScreenFn,
								        handler: function () {
								            this.showFullScreen();
								        },
								        scope: this
								    }, {
								        text: '合适屏幕',
								        iconCls: 'zoomfit',
								        handler: function () {
								            this.zoomToFit();
								        },
								        scope: this
								    }, {
								        text: '展开所有',
								        iconCls: 'icon-expandall',
								        scope: this,
								        handler: function () {
								            this.expandAll();
								        }
								    }]
								},
								{
								    xtype: 'buttongroup',
								    title: '缩放',
								    columns: 2,
								    items: [
											{
											    text: '6 周',
											    scope: this,
											    handler: function () {
											        var sp = this.taskStore
															.getTotalTimeSpan();
											        this.switchViewPreset(
															'weekAndMonth',
															sp.start, sp.end);
											    }
											},
											{
											    text: '10 周',
											    scope: this,
											    handler: function () {
											        var sp = this.taskStore
															.getTotalTimeSpan();
											        this.switchViewPreset(
															'weekAndDayLetter',
															sp.start, sp.end);
											    }
											},
											{
											    text: '1 年',
											    scope: this,
											    handler: function () {
											        var sp = this.taskStore
															.getTotalTimeSpan();
											        this.switchViewPreset(
															'monthAndYear',
															sp.start, sp.end);
											    }
											},
											{
											    text: '5 年',
											    scope: this,
											    handler: function () {
											        var sp = this.taskStore
															.getTotalTimeSpan();

											        this.switchViewPreset(
															'monthAndYear',
															sp.start, sp.end);
											    }
											}]
								},
								{
								    xtype: 'buttongroup',
								    title: '可扩展功能',
								    columns: 1,
								    items: [
											{
											    iconCls: 'action',
											    text: '高亮显示7天以上的任务',
											    scope: this,
											    handler: function (btn) {
											        /*this.taskStore
															.getRootNode()
															.cascadeBy(
																	function(
																			task) {
																		if (Sch.util.Date
																				.getDurationInDays(
																						task
																								.get('StartDate'),
																						task
																								.get('EndDate')) > 7) {
																			var el = this
																					.getSchedulingView()
																					.getElementFromEventRecord(
																							task);
																			el
																					&& el
																							.frame('lime');
																		}
																	}, this);*/
											        this.taskStore.queryBy(function (task) {
											            if (task.data.leaf && task.getDuration() > 7) {
											                var el = this.getSchedulingView().getElementFromEventRecord(task);
											                el && el.frame('lime');
											            }
											        }, this);
											    }
											}, {
											    xtype: 'textfield',
											    emptyText: '按关键字查找',
											    scope: this,
											    width: 150,
											    height: 16,
											    enableKeyEvents: true,
											    listeners: {
											        keyup: {
											            fn: function (field, e) {
											                var value = field.getValue();
											                var regexp = new RegExp(Ext.String.escapeRegex(value), 'i')

											                if (value) {
											                    this.taskStore.filterTreeBy(function (task) {
											                        return regexp.test(task.get('Name'))
											                    });
											                } else {
											                    this.taskStore.clearTreeFilter();
											                }
											            },
											            buffer: 200,
											            scope: this
											        },
											        specialkey: {
											            fn: function (field, e) {
											                if (e.getKey() === e.ESC) {
											                    field.reset();

											                    this.taskStore.clearTreeFilter();
											                }
											            },
											            scope: this
											        }
											    }
											}
								    ]
								}
				        ];
				    },

				    applyPercentDone: function (value) {
				        this.getSelectionModel().selected.each(function (task) {
				            task.setPercentDone(value);
				        });
				    },

				    showFullScreen: function () {
				        this.el.down('.x-panel-body').dom[this._fullScreenFn]();
				    },

				    // Experimental, not X-browser
				    _fullScreenFn: (function () {
				        var docElm = document.documentElement;

				        if (docElm.requestFullscreen) {
				            return "requestFullscreen";
				        } else if (docElm.mozRequestFullScreen) {
				            return "mozRequestFullScreen";
				        } else if (docElm.webkitRequestFullScreen) {
				            return "webkitRequestFullScreen";
				        }
				    })()
				});