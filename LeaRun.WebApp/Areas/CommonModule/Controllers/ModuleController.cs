using LeaRun.Business;
using LeaRun.Entity;
using LeaRun.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace LeaRun.WebApp.Areas.CommonModule.Controllers
{
    /// <summary>
    /// 模块管理控制器
    /// </summary>
    public class ModuleController : PublicController<Base_Module>
    {
        public Base_ModuleBll base_modulebll = new Base_ModuleBll();

        /// <summary>
        /// 【模块管理】返回树JONS
        /// </summary>否
        /// <returns></returns>
        public ActionResult TreeJson()
        {
            List<Base_Module> list = base_modulebll.GetList();
            List<TreeJsonEntity> TreeList = new List<TreeJsonEntity>();
            foreach (Base_Module item in list)
            {
                TreeJsonEntity tree = new TreeJsonEntity();
                bool hasChildren = false;
                List<Base_Module> childnode = list.FindAll(t => t.ParentId == item.ModuleId);
                if (childnode.Count > 0)
                {
                    hasChildren = true;
                }
                tree.id = item.ModuleId;
                tree.text = item.FullName;
                tree.value = item.ModuleId;
                tree.isexpand = item.Isexpand == 1 ? true : false;
                tree.complete = true;
                tree.hasChildren = hasChildren;
                tree.parentId = item.ParentId;
                tree.img = item.Icon != null ? "/Content/Images/Icon16/" + item.Icon : item.Icon;
                TreeList.Add(tree);
            }
            return Content(TreeList.TreeToJson());
        }
        /// <summary>
        /// 【模块管理】返回对象JSON
        /// </summary>
        /// <param name="KeyValue">主键值</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult SetFormControl(string KeyValue)
        {
            Base_Module entity = repositoryfactory.Repository().FindEntity(KeyValue);
            string JsonData = entity.ToJson();
            JsonData = JsonData.Insert(1, "\"ParentName\":\"" + base_modulebll.Repository().FindEntity(entity.ParentId).FullName + "\",");
            return Content(JsonData);
        }

        public Base_ButtonBll base_buttonBll = new Base_ButtonBll();

        [HttpPost]
        [ValidateInput(false)]
        [LoginAuthorize]
        public ActionResult SubmitFormNew(Base_Module module, string KeyValue,string url,string button)
        {
            try
            {
                //1. 创建module
                int IsOk = 0;
                module.CommonUrl = url;
                string Message = KeyValue == "" ? "新增成功。" : "编辑成功。";
                if (!string.IsNullOrEmpty(KeyValue))
                {
                    //编辑
                    Base_Module Oldentity = repositoryfactory.Repository().FindEntity(KeyValue);//获取没更新之前实体对象
                    string btn = Oldentity.CommonBtn;   //
                    string[] btnArr = button.Split('|');    //按|分割，获取每个按钮的信息
                    for (int i = 0; i < btnArr.Length; i++)
                    {
                        if (btnArr[i][0] == '1')    //如果第一个字符为1
                        {
                            //判断是否已经存在，存在修改，不存在就添加
                            if(Oldentity.CommonBtn[i] == '0')
                            {
                                //添加
                                //0位判断是否增加，1位为类型，2位为中文名,3位为Action后缀
                                base_buttonBll.AddCommonButton(Oldentity.ModuleId, btnArr[i].Split('-')[1], btnArr[i].Split('-')[2], url + btnArr[i].Split('-')[3]);
                            }
                            else
                            {
                                //先删除，再添加
                                base_buttonBll.DeleteCommonBtn(Oldentity.ModuleId, btnArr[i].Split('-')[1]);
                                base_buttonBll.AddCommonButton(Oldentity.ModuleId, btnArr[i].Split('-')[1], btnArr[i].Split('-')[2], url + btnArr[i].Split('-')[3]);
                            }
                        }
                        else if(btnArr[i][0] == '0')
                        {
                            //删除
                            base_buttonBll.DeleteCommonBtn(Oldentity.ModuleId, btnArr[i].Split('-')[1]);
                        }

                    }
                    module.Modify(KeyValue);
                    IsOk = repositoryfactory.Repository().Update(module);
                    this.WriteLog(IsOk, module, Oldentity, KeyValue, Message);
                    

                }
                else    //新增按钮
                {
                    
                    module.Create();
                    IsOk = repositoryfactory.Repository().Insert(module);
                    this.WriteLog(IsOk, module, null, KeyValue, Message);
                    //增加默认按钮
                    string[] btnArr = button.Split('|');
                    for (int i = 0; i < btnArr.Length; i++)
                    {
                        if (btnArr[i][0] == '1')
                        {
                            //0位判断是否增加，1位为类型，2位为中文名,3位为Action后缀
                            base_buttonBll.AddCommonButton(module.ModuleId, btnArr[i].Split('-')[1], btnArr[i].Split('-')[2], url + btnArr[i].Split('-')[3]);

                        }
                    }

                }
                return Content(new JsonMessage { Success = true, Code = IsOk.ToString(), Message = Message }.ToString());
            }
            catch (Exception ex)
            {
                return Content(new JsonMessage { Success = false, Code = "-1", Message = "操作失败：" + ex.Message }.ToString());
            }
        }




    }
}
