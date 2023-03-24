Gnt.view.Gantt.override({
    // private
    columnRenderer: function (value, meta, taskModel) {

        var taskStart = taskModel.getStartDate(),
            ta = this.timeAxis,
            D = Sch.util.Date,
            tplData = {},
            cellResult = '',
            ctcls = '',
            viewStart = ta.getStart(),
            viewEnd = ta.getEnd(),
            isMilestone = taskModel.isMilestone(),
            isLeaf = taskModel.isLeaf(),
            userData, startsInsideView, endsOutsideView;

        if (taskStart) {
            var taskEnd = taskModel.getEndDate() || Sch.util.Date.add(taskStart, taskModel.getDurationUnit() || Sch.util.Date.DAY, 1),
                doRender = Sch.util.Date.intersectSpans(taskStart, taskEnd, viewStart, viewEnd);

            if (doRender) {
                endsOutsideView = taskEnd > viewEnd;
                startsInsideView = D.betweenLesser(taskStart, viewStart, viewEnd);

                var taskStartX = Math.floor(this.getXFromDate(startsInsideView ? taskStart : viewStart)),
                    taskEndX = Math.floor(this.getXFromDate(endsOutsideView ? viewEnd : taskEnd)),
                    itemWidth = isMilestone ? 0 : taskEndX - taskStartX,
                    lField = this.leftLabelField,
                    rField = this.rightLabelField,
                    tField = this.topLabelField,
                    bField = this.bottomLabelField,
                    tpl = this.getTemplateForTask(taskModel);

                if (!isMilestone && !isLeaf) {
                    if (endsOutsideView) {
                        itemWidth += this.parentTaskOffset; // Compensate for the parent arrow offset (6px on left side)
                    } else {
                        itemWidth += 2 * this.parentTaskOffset; // Compensate for the parent arrow offset (6px on both sides)
                    }
                }

                // Data provided to the Task XTemplate is composed in these steps
                //
                // 1. Get the default data from the Task Model
                // 2. Apply internal rendering properties: id, sizing, position etc
                // 3. Allow user to add extra properties at runtime using the eventRenderer template method
                tplData = Ext.apply({}, {
                    // Core properties
                    id: taskModel.internalId,
                    offset: isMilestone ? (taskEndX || taskStartX) - this.getXOffset(taskModel) : taskStartX,
                    width: Math.max(1, itemWidth),
                    ctcls: '',
                    cls: '',
                    print: this._print,
                    record: taskModel,
                    // Percent complete
                    percentDone: Math.min(taskModel.getPercentDone() || 0, 100)
                }, taskModel.data);

                // Get data from user "renderer"
                userData = this.eventRenderer.call(this.eventRendererScope || this, taskModel, tplData, taskModel.store) || {};

                if (lField) {
                    // Labels
                    tplData.leftLabel = Ext.util.Format.htmlEncode(lField.renderer.call(lField.scope || this, taskModel.data[lField.dataIndex], taskModel));
                }

                if (rField) {
                    tplData.rightLabel = Ext.util.Format.htmlEncode(rField.renderer.call(rField.scope || this, taskModel.data[rField.dataIndex], taskModel));
                }

                if (tField) {
                    tplData.topLabel = Ext.util.Format.htmlEncode(tField.renderer.call(tField.scope || this, taskModel.data[tField.dataIndex], taskModel));
                }

                if (bField) {
                    tplData.bottomLabel = Ext.util.Format.htmlEncode(bField.renderer.call(bField.scope || this, taskModel.data[bField.dataIndex], taskModel));
                }

                Ext.apply(tplData, userData);

                var dataCls = ' sch-event-resizable-' + taskModel.getResizable();

                if (isMilestone) {
                    tplData.side = Math.round((this.enableBaseline ? 0.4 : 0.5) * this.getRowHeight());
                    ctcls += " sch-gantt-milestone";
                } else {
                    tplData.width = Math.max(1, itemWidth);

                    if (endsOutsideView) {
                        ctcls += ' sch-event-endsoutside ';
                    }

                    if (!startsInsideView) {
                        ctcls += ' sch-event-startsoutside ';
                    }

                    if (isLeaf) {
                        ctcls += " sch-gantt-task";
                    } else {
                        ctcls += " sch-gantt-parent-task";
                    }
                }

                if (taskModel.dirty) dataCls += ' sch-dirty ';
                if (taskModel.isDraggable() === false) dataCls += ' sch-event-fixed ';

                tplData.cls = (tplData.cls || '') + (taskModel.getCls() || '') + dataCls;
                tplData.ctcls += ' ' + ctcls;

                cellResult += tpl.apply(tplData);
            }
        }

        if (this.enableBaseline) {

            var taskBaselineStart = taskModel.getBaselineStartDate(),
                taskBaselineEnd = taskModel.getBaselineEndDate();

            if (!userData) {
                userData = this.eventRenderer.call(this, taskModel, tplData, taskModel.store) || {};
            }

            if (taskBaselineStart && taskBaselineEnd && Sch.util.Date.intersectSpans(taskBaselineStart, taskBaselineEnd, viewStart, viewEnd)) {
                endsOutsideView = taskBaselineEnd > viewEnd;
                startsInsideView = D.betweenLesser(taskBaselineStart, viewStart, viewEnd);

                var isBaselineMilestone = taskModel.isBaselineMilestone(),
                    baseStartX = Math.floor(this.getXFromDate(startsInsideView ? taskBaselineStart : viewStart)),
                    baseEndX = Math.floor(this.getXFromDate(endsOutsideView ? viewEnd : taskBaselineEnd)),
                    baseWidth = isBaselineMilestone ? 0 : baseEndX - baseStartX,
                    baseTpl = this.getTemplateForTask(taskModel, true),
                    data = {
                        progressBarStyle: userData.baseProgressBarStyle || '',
                        id: taskModel.internalId + '-base',
                        percentDone: taskModel.getBaselinePercentDone(),
                        offset: isBaselineMilestone ? (baseEndX || baseStartX) - this.getXOffset(taskModel, true) : baseStartX,
                        print: this._print,
                        width: Math.max(1, baseWidth),
                        baseline: true
                    };

                ctcls = '';

                if (isBaselineMilestone) {
                    data.side = Math.round(0.40 * this.getRowHeight());
                    ctcls = "sch-gantt-milestone-baseline sch-gantt-baseline-item";
                } else if (taskModel.isLeaf()) {
                    ctcls = "sch-gantt-task-baseline sch-gantt-baseline-item";
                } else {
                    ctcls = "sch-gantt-parenttask-baseline sch-gantt-baseline-item";
                }

                if (endsOutsideView) {
                    ctcls += ' sch-event-endsoutside ';
                }

                if (!startsInsideView) {
                    ctcls += ' sch-event-startsoutside ';
                }

                // HACK, a bit inconsistent. 'basecls' should probably end up on the task el instead of the wrapper.
                data.ctcls = ctcls + ' ' + (userData.basecls || '');


                //-------------------------pach------------------------------------
                //no task start and end 
                if (!taskStart) {
                    var lField = this.leftLabelField,
                    rField = this.rightLabelField,
                    tField = this.topLabelField,
                    bField = this.bottomLabelField;
                    if (lField) {
                        // Labels
                        data.leftLabel = Ext.util.Format.htmlEncode(lField.renderer.call(lField.scope || this, taskModel.data[lField.dataIndex], taskModel));
                    }

                    if (rField) {
                        data.rightLabel = Ext.util.Format.htmlEncode(rField.renderer.call(rField.scope || this, taskModel.data[rField.dataIndex], taskModel));
                    }

                    if (tField) {
                        data.topLabel = Ext.util.Format.htmlEncode(tField.renderer.call(tField.scope || this, taskModel.data[tField.dataIndex], taskModel));
                    }

                    if (bField) {
                        data.bottomLabel = Ext.util.Format.htmlEncode(bField.renderer.call(bField.scope || this, taskModel.data[bField.dataIndex], taskModel));
                    }
                }

                //-------------------------------------------------------------
                cellResult += baseTpl.apply(data);
            }
        }

        return cellResult;
    }
});
var msg = function(title, msg) {
	Ext.Msg.show( {
		title : title,
		msg : msg,
		minWidth : 200,
		modal : true,
		icon : Ext.Msg.INFO,
		buttons : Ext.Msg.OK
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
				    loadMask: true,
				    //一个完全只读的甘特图
				    readOnly: true,
				    enableProgressBarResize: false,
				    enableDependencyDragDrop: false,
				    enableTaskDragDrop: false,
				    enableDragCreation: false,

				    initComponent: function () {

				        Ext
								.apply(
										this,
										{
										    enableBaseline: true,
										    baselineVisible: true,
										    lockedGridConfig: {
										        width: 300,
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
													{
													    header: '告警',
													    width: 50,
													    dataIndex: 'BaselineStartDate',
													    renderer: function (v, m, r) {
													        var bgColor = "#ffffff";
													        //baseline中有值
													        if (v) {
													            var today = new Date().getTime();
													            var planTime = v.getTime();
													            //获取提前天数
													            var wdays = r.get("warningDays"), warningImportant = r.get("warningImportant");
													            if (planTime > today && (planTime - today) / (24 * 3600 * 1000) < wdays) {
													                //按照优先级
													                if (warningImportant == 0) bgColor = "#ff0000";
													                if (warningImportant == 1) bgColor = "#00ff00";
													                if (warningImportant == 2) bgColor = "#0000ff";
													            }
													        }
													        return '<div class="color-column-inner" style="background-color:' + bgColor + '">&nbsp;</div>';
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

													new Gnt.column.StartDate({
													    format: 'Y-m-d',
													    header: '开始时间'
													}),
													new Gnt.column.EndDate({
													    format: 'Y-m-d',
													    header: '结束时间'

													}),
                                                    new Gnt.column.BaselineStartDate({
                                                        format: 'Y-m-d',
                                                        header: '计划开始',
                                                        editor: {
                                                            xtype: 'datefield',
                                                            allowBlank: true
                                                        }
                                                    }),
                                                    new Gnt.column.BaselineEndDate({
                                                        format: 'Y-m-d',
                                                        header: '计划结束',
                                                        editor: {
                                                            xtype: 'datefield',
                                                            allowBlank: true
                                                        }

                                                    }),
													{
													    xtype: 'durationcolumn',
													    header: '工期'
													},
													{
													    xtype: 'percentdonecolumn',
													    width: 50,
													    header: '完成率'
													},

										    // 前置任务， 工期， 部门，负责人，资源
													{

													width: 50,
													header: '前置任务',
													xtype: 'predecessorcolumn'
									},

													{

													    width: 50,
													    header: '后继任务',
													    xtype: 'successorcolumn'
													},

													{

													    width: 50,
													    header: '部门'

													},

													{

													    width: 50,
													    header: '负责人'

													},

													{
													    header: '计划工期',
													    width: 50,
													    renderer: function (v,
																m, r) {
													        //													        var e = Ext.util.Format.date(r.data.BaselineEndDate, 'Y,m,d'); //格式化日期控件值 
													        //													        var s = Ext.util.Format.date(r.data.BaselineStartDate, 'Y,m,d'); //格式化日期控件值 
													        var end = new Date(r.data.BaselineEndDate);
													        var start = new Date(r.data.BaselineStartDate);
													   //     var elapsed = Math.round((end.getTime() - start.getTime()) / (86400000)); // 计算间隔天数 


													        var elapsed = r.taskStore.getCalendar().calculateDuration(start, end, Sch.util.Date.DAY);

													        return elapsed  + " 天";

													        //   debugger;

													    }
													},
													{
													    xtype: 'booleancolumn',
													    width: 50,

													    header: '人工',

													    dataIndex: 'ManuallyScheduled',

													    field: {
													        xtype: 'combo',
													        store: ['true',
																	'false']
													    }
													},

													{
													    // xtype : 'text',
													    width: 50,
													    header: '自定义的列',
													    renderer: function () {
													        return '自定义的列';
													    }
													}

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
											    text: '1 一年',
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

								}];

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