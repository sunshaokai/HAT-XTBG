using LeaRun.DataAccess;
using LeaRun.Entity;
using LeaRun.Repository;
using LeaRun.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using System.Drawing;

namespace LeaRun.Business
{
    public class Base_ChatMessageBll: RepositoryFactory<Base_ChatMessage>
    {
        /// <summary>
        /// 得到用户数据
        /// </summary>
        /// <param name="Filter">筛选条件。格式"code|code"</param>
        public DataTable GetUserData(string Filter = "")
        {
            string[] codeArr = Filter.Split('|');
            StringBuilder builder = new StringBuilder();
            builder.Append("select DepartmentName,RealName,Gender,Code,zp from Base_User where State!='已离职' and DepartmentId!= 'null' ");

            for (int i = 0; i < codeArr.Length; i++)
            {
                builder.AppendFormat(" and code!='{0}' ", codeArr[i]);
            }
            builder.Append(" order by DepartmentId");
            
            return DataFactory.Database().FindTableBySql(builder.ToString());
        }

        /// <summary>
        /// base64编码的文本 转为   图片
        /// </summary>
        /// <param name="basestr">base64字符串</param>
        /// <returns>转换后的Bitmap对象</returns>
        public Bitmap Base64StringToImage(string basestr)
        {
            Bitmap bitmap = null;
            byte[] arr = Convert.FromBase64String(basestr);
            MemoryStream ms = new MemoryStream(arr);
            Bitmap bmp = new Bitmap(ms);
            ms.Close();
            bitmap = bmp;
            return bitmap;
        }
        

    }
}
