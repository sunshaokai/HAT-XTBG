// -----------------------------------------------------------------------
//  <copyright file="DataConversionHelper.cs" CreatePerson="陈鑫铎">
//      Copyright (c) 2016-2017 营贵集团. All rights reserved.
//  </copyright>
//  <last-editor>陈鑫铎</last-editor>
//  <last-date>2016-01-09 15:35</last-date>
// -----------------------------------------------------------------------
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;

namespace LeaRun.Utilities
{
    public static class DataConversionHelper<T> where T : new()
    {
        /// <summary>
        ///  DataTable转换为List<T> 方向操作 看DataHelper 类
        /// </summary>
        /// <param name="dt"></param>
        /// <returns></returns>
        public static IList<T> ConvertToModel(DataTable dt)
        {
            //定义集合
            IList<T> ts = new List<T>();
            T t = new T();
            string tempName = "";
            //获取此模型的公共属性
            PropertyInfo[] propertys = t.GetType().GetProperties();
            foreach (DataRow row in dt.Rows)
            {
                t = new T();
                foreach (PropertyInfo pi in propertys)
                {
                    tempName = pi.Name;
                    //检查DataTable是否包含此列
                    if (dt.Columns.Contains(tempName))
                    {
                        //判断此属性是否有set
                        if (!pi.CanWrite)
                            continue;
                        object value = row[tempName];
                        try
                        {

                            if (value != DBNull.Value)
                            {
                                if (pi.PropertyType.FullName.Contains( "System.Decimal"))
                                {
                                    pi.SetValue(t, Convert.ToDecimal( value), null);
                                }
                                else if (pi.PropertyType.FullName.Contains("System.Single"))
                                {
                                    pi.SetValue(t, Convert.ToSingle(value), null);
                                }
                                else
                                {
                                    pi.SetValue(t, value, null);
                                }
                            }
                             //   pi.SetValue(t, value, null);
                        }
                        catch (Exception )
                        {
 
                        }
                      
                    }
                }
                ts.Add(t);
            }
            return ts;
        }
 
    }
}
