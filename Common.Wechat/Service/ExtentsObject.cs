using Common.Wechat.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;

namespace Common.Wechat.Service
{
    public static class ExtentsObject
    {
        /// <summary>
        /// 比较两种自定义类型的对象，但是里面的属性必须是 常规类型，没有判断自定义类型属性 如果没有添加该特性则不作为比较的依据
        /// </summary>
        /// <param name="baseOjb">这个参数是加上CompareName特性的对象</param>
        /// <param name="compareOjb"></param>
        /// <returns></returns>
        public static bool? CompareObj(this object baseObj, object compareObj)
        {
            try
            {
                bool flag = true;//默认为true

                string baseObj_keyMappingname = "";//baseObj对象主键映射的与之比较的对象的属性名称
                string compareObj_keyvalue = "";//compareObj主键值
                string baseObj_keyvalue = "";//baseObj对象的主键值
                Type typeBase = baseObj.GetType();
                Type typeCompare = compareObj.GetType();
                PropertyInfo[] props = typeBase.GetProperties();
                foreach (PropertyInfo prop in props)
                {
                    object[] attributes = prop.GetCustomAttributes(false);
                    string name = "";


                    if (attributes == null || attributes.Length == 0)
                    {
                        continue;//没有添加特性，则不作为比较的依据   
                    }
                    bool iskeyvalue = false;//用于判断是否是主键
                    foreach (var item in attributes)//该.net framework版本中GetCustomAttributes方法获取的是一个数组
                    {
                        if (item is CompareNameAttribute)
                        {
                            name = (item as CompareNameAttribute).Name;
                            if (iskeyvalue)
                            {
                                baseObj_keyMappingname = name;
                                baseObj_keyvalue = prop.GetValue(baseObj, null) as string;
                            }
                        }
                        if (item is KeyValueAttribute)
                        {
                            iskeyvalue = (item as KeyValueAttribute).IsKeyValue;
                        }

                    }
                    foreach (PropertyInfo compareProp in typeCompare.GetProperties())
                    {
                        if (!string.IsNullOrEmpty(baseObj_keyMappingname) && string.IsNullOrEmpty(compareObj_keyvalue) && baseObj_keyMappingname == compareProp.Name)
                        {
                            compareObj_keyvalue = compareProp.GetValue(compareObj, null) as string;
                        }


                        else if (name == compareProp.Name)
                        {
                            if (compareProp.PropertyType == typeof(DateTime))
                            {
                                if (Convert.ToDateTime(prop.GetValue(baseObj, null)) != Convert.ToDateTime(compareProp.GetValue(compareObj, null)))
                                {
                                    flag = false;
                                }
                                break;
                            }
                            else if (compareProp.PropertyType == typeof(Int32))
                            {
                                if (Convert.ToInt32(prop.GetValue(baseObj, null)) != Convert.ToInt32(compareProp.GetValue(compareObj, null)))
                                {
                                    flag = false;
                                }
                                break;
                            }
                            else if (compareProp.PropertyType == typeof(Boolean))
                            {
                                if (Convert.ToBoolean(prop.GetValue(baseObj, null)) != Convert.ToBoolean(compareProp.GetValue(compareObj, null)))
                                {
                                    flag = false;
                                }
                                break;
                            }
                            else if (compareProp.PropertyType == typeof(Nullable<DateTime>))
                            {
                                if (prop.GetValue(baseObj, null) as Nullable<DateTime> != compareProp.GetValue(compareObj, null) as Nullable<DateTime>)
                                {
                                    flag = false;
                                }
                                break;
                            }
                            else if (compareProp.PropertyType == typeof(Nullable<Int32>))
                            {
                                if (prop.GetValue(baseObj, null) as Nullable<Int32> != compareProp.GetValue(compareObj, null) as Nullable<Int32>)
                                {
                                    flag = false;
                                }
                                break;
                            }
                            else if (compareProp.PropertyType == typeof(Nullable<Boolean>))
                            {
                                if (prop.GetValue(baseObj, null) as Nullable<Boolean> != compareProp.GetValue(compareObj, null) as Nullable<Boolean>)
                                {
                                    flag = false;
                                }
                                break;
                            }
                            else if (compareProp.PropertyType == typeof(String))
                            {
                                //企业微信中拉下的数据在反序列化成集合时 属性为string类型的空值 会变成string.Empty，在这里作比较时全部转化成string.Empty，则null值和string.Empty相等
                                string baseValue = prop.GetValue(baseObj, null) as String;
                                string compareValue = compareProp.GetValue(compareObj, null) as String;
                                if (string.IsNullOrEmpty(baseValue))
                                {
                                    baseValue = "";
                                }
                                if (string.IsNullOrEmpty(compareValue))
                                {
                                    compareValue = "";
                                }

                                if (Lower(baseValue) !=Lower(compareValue))
                                {
                                    flag = false;
                                }
                                break;
                            }
                            else
                            {
                                break;//其他数据类型不作为比较依据
                            }
                        }
                    }
                    if (!flag)
                    {
                        break;//跳出外层循环
                    }
                }
                if (flag == true && Lower(baseObj_keyvalue) == Lower(compareObj_keyvalue))//如果全部属性值都相等，则返回true
                {
                    return true;
                }
                if (flag == false && Lower(baseObj_keyvalue) == Lower(compareObj_keyvalue))//如果主键值相等，但是存在其他属性值不相等，则返回false
                {
                    return false;
                }
                else
                {
                    return null;//return null则表示主键值不相等，其他属性值也存在不相等
                }
                
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        private static string Lower(string varchar)
        {
            return varchar.ToLower();
        }

        /// <summary>
        /// 数组中存在与之一样的对象则返回true，存在主键一样但是其他属性值有不一样的则返回false， 否则返回null
        /// </summary>
        /// <param name="baseArray"></param>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static bool? ContiansObj(this object[] baseArray, object obj, out object outObj)
        {
            try
            {
                outObj = null;
                int trueIndex = 0;
                int falseIndex = 0;
                int nullIndex = 0;
                foreach (object item in baseArray)
                {
                    bool? flag = item.CompareObj(obj);
                    if (flag == true)
                    {
                        trueIndex++;
                    }
                    if (flag == false)
                    {
                        outObj = item;
                        falseIndex++;
                    }
                    if (flag == null)
                    {
                        nullIndex++;
                    }
                }
                bool? result = null;
                if (nullIndex == baseArray.Length)
                {
                    result = null;//集合中不存在与目标对象属性值相等的对象
                }
                if (falseIndex > 0)
                {
                    result = false;//集合中存在至少一个对象主键值与目标对象主键值相等
                }
                if (trueIndex > 0)
                {
                    result = true;//集合中存在至少一个对象与目标对象所有作判断的值都相等
                }
                return result;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        /// <summary>
        /// 将一个对象的属性值值换成另一个对象的属性值值，前提是必须加上CompareName特性，不加特性的属性值则不替换
        /// </summary>
        /// <param name="baseObj"></param>
        /// <param name="changeObj"></param>
        /// <returns></returns>
        public static object MemberEqualsOn(this object baseObj, object changeObj)
        {
            try
            {
                Type typeBaseObj = baseObj.GetType();
                Type typeChangeObj = changeObj.GetType();
                PropertyInfo[] props = typeBaseObj.GetProperties();
                foreach (PropertyInfo prop in props)
                {
                    object[] attributes = prop.GetCustomAttributes(typeof(CompareNameAttribute), false);
                    string name = "";
                    if (attributes == null || attributes.Length == 0)
                    {
                        continue;//没有添加该特性，则不作为比较的依据   
                    }

                    foreach (var item in attributes)//该.net framework版本中GetCustomAttributes方法获取的是一个数组
                    {
                        if (item is CompareNameAttribute)
                        {
                            name = (item as CompareNameAttribute).Name;
                        }
                    }
                    foreach (PropertyInfo typeChangeObjProp in typeChangeObj.GetProperties())
                    {
                        if (name == typeChangeObjProp.Name)
                        {
                            if (typeChangeObjProp.PropertyType == typeof(DateTime))
                            {
                                DateTime changeObjValue = Convert.ToDateTime(typeChangeObjProp.GetValue(changeObj, null));
                                prop.SetValue(baseObj, changeObjValue, null);//将changeObj中对应属性的值赋值到baseObj中
                                break;
                            }
                            else if (typeChangeObjProp.PropertyType == typeof(Nullable<DateTime>))
                            {
                                Nullable<DateTime> changeObjValue = typeChangeObjProp.GetValue(changeObj, null) as Nullable<DateTime>;
                                prop.SetValue(baseObj, changeObjValue, null);//将changeObj中对应属性的值赋值到baseObj中
                                break;
                            }
                            else if (typeChangeObjProp.PropertyType == typeof(Boolean))
                            {
                                Boolean changeObjValue = Convert.ToBoolean(typeChangeObjProp.GetValue(changeObj, null));
                                prop.SetValue(baseObj, changeObjValue, null);//将changeObj中对应属性的值赋值到baseObj中
                                break;
                            }
                            else if (typeChangeObjProp.PropertyType == typeof(Nullable<Boolean>))
                            {
                                Nullable<Boolean> changeObjValue = typeChangeObjProp.GetValue(changeObj, null) as Nullable<Boolean>;
                                prop.SetValue(baseObj, changeObjValue, null);//将changeObj中对应属性的值赋值到baseObj中
                                break;
                            }
                            else if (typeChangeObjProp.PropertyType == typeof(Int32))
                            {
                                Int32 changeObjValue = Convert.ToInt32(typeChangeObjProp.GetValue(changeObj, null));
                                prop.SetValue(baseObj, changeObjValue, null);//将changeObj中对应属性的值赋值到baseObj中
                                break;
                            }
                            else if (typeChangeObjProp.PropertyType == typeof(Nullable<Int32>))
                            {
                                Nullable<Int32> changeObjValue = typeChangeObjProp.GetValue(changeObj, null) as Nullable<Int32>;
                                prop.SetValue(baseObj, changeObjValue, null);//将changeObj中对应属性的值赋值到baseObj中
                                break;
                            }
                            else if (typeChangeObjProp.PropertyType == typeof(String))
                            {
                                String changeObjValue = Convert.ToString(typeChangeObjProp.GetValue(changeObj, null));
                                prop.SetValue(baseObj, changeObjValue, null);//将changeObj中对应属性的值赋值到baseObj中
                                break;
                            }
                            else
                            {
                                break;//替他数据类型不作替换
                            }
                        }
                    }
                }
                return baseObj;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }


        /// <summary>
        /// DataRow给实体对象赋值
        /// </summary>
        /// <param name="obj">实体类对象</param>
        /// <param name="mmDR">DataRow</param>
        public static void DataRowSetValue(this object obj, DataRow mmDR)
        {
            Type type = obj.GetType();//获取此实体类的类型
            PropertyInfo[] props = type.GetProperties();//获取此实体类中所有属性类型
            foreach (PropertyInfo prop in props)
            {
                if (prop.PropertyType == typeof(DateTime))
                {
                    DateTime changeObjValue = mmDR[prop.Name] != DBNull.Value ? Convert.ToDateTime(mmDR[prop.Name]) : DateTime.Now;
                    prop.SetValue(obj, changeObjValue, null);//将changeObj中对应属性的值赋值到baseObj中
                    continue;
                }
                else if (prop.PropertyType == typeof(Nullable<DateTime>))
                {
                    Nullable<DateTime> changeObjValue = mmDR[prop.Name] != DBNull.Value ? (DateTime?)mmDR[prop.Name] : null;
                    prop.SetValue(obj, changeObjValue, null);//将changeObj中对应属性的值赋值到baseObj中
                    continue;
                }
                else if (prop.PropertyType == typeof(Boolean))
                {
                    Boolean changeObjValue = mmDR[prop.Name] != DBNull.Value ? Convert.ToBoolean(mmDR[prop.Name]) : false;
                    prop.SetValue(obj, changeObjValue, null);//将changeObj中对应属性的值赋值到baseObj中
                    continue;
                }
                else if (prop.PropertyType == typeof(Nullable<Boolean>))
                {
                    Nullable<Boolean> changeObjValue = mmDR[prop.Name] != DBNull.Value ? (Boolean?)mmDR[prop.Name] : null;
                    prop.SetValue(obj, changeObjValue, null);//将changeObj中对应属性的值赋值到baseObj中
                    continue;
                }
                else if (prop.PropertyType == typeof(Int32))
                {
                    Int32 changeObjValue = mmDR[prop.Name] != DBNull.Value ? Convert.ToInt32(mmDR[prop.Name]) : 0;
                    prop.SetValue(obj, changeObjValue, null);//将changeObj中对应属性的值赋值到baseObj中
                    continue;
                }
                else if (prop.PropertyType == typeof(Nullable<Int32>))
                {
                    Nullable<Int32> changeObjValue = mmDR[prop.Name] != DBNull.Value ? (Int32?)mmDR[prop.Name] : null;
                    prop.SetValue(obj, changeObjValue, null);//将changeObj中对应属性的值赋值到baseObj中
                    continue;
                }
                else if (prop.PropertyType == typeof(String))
                {
                    String changeObjValue = mmDR[prop.Name] != DBNull.Value ? mmDR[prop.Name].ToString() : null;
                    prop.SetValue(obj, changeObjValue, null);//将changeObj中对应属性的值赋值到baseObj中
                    continue;
                }
                else
                {
                    continue;//替他数据类型不作替换
                }
            }
        }
    }
}
