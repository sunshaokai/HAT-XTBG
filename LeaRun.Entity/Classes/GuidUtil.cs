using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LeaRun.Entity.Classes
{
    public class GuidUtil
    {
        private static string strGuid36 = string.Empty;
        private static int iCurrentNum = 1;
        private static int iCurNo = 0;
        public static string NewGuid42()
        {
            string result;
            lock (new object())
            {
                if (StringUtil.IsNullOrEmpty(GuidUtil.strGuid36))
                {
                    GuidUtil.strGuid36 = GuidUtil.NewGuid36();
                }
                if (GuidUtil.iCurrentNum > 99999)
                {
                    GuidUtil.iCurrentNum = 1;
                    GuidUtil.strGuid36 = GuidUtil.NewGuid36();
                }
                string text = "0000" + GuidUtil.iCurrentNum.ToString();
                GuidUtil.iCurrentNum++;
                string text2 = GuidUtil.strGuid36 + "-" + text.Substring(text.Length - 5);
                result = text2;
            }
            return result;
        }
        public static string NewGuid36()
        {
            return System.Guid.NewGuid().ToString().ToUpper();
        }
        public static string NewGuid(int p_iLength)
        {
            if (p_iLength > 0)
            {
                System.Text.StringBuilder stringBuilder = new System.Text.StringBuilder();
                stringBuilder.Append(System.Guid.NewGuid().ToString().ToUpper());
                stringBuilder.Append(System.Guid.NewGuid().ToString().ToUpper());
                stringBuilder.Append(System.Guid.NewGuid().ToString().ToUpper());
                return stringBuilder.ToString().Replace("-", "").Substring(0, p_iLength);
            }
            throw new System.Exception("GUID的长度必须大于0");
        }
        public static string NewTimeTagGuid18()
        {
            string text = "000" + GuidUtil.iCurNo;
            string result = System.DateTime.Now.ToString("yyyyMMddHHmmss") + text.Substring(text.Length - 4, 4);
            if (GuidUtil.iCurNo < 9999)
            {
                GuidUtil.iCurNo++;
            }
            else
            {
                GuidUtil.iCurNo = 0;
            }
            return result;
        }
        public static string NewTimeGuid28()
        {
            return GuidUtil.NewTimeTagGuid18() + GuidUtil.NewGuid36().Replace("-", "").Substring(0, 10);
        }
        private static string CreateGuid(int p_iLength)
        {
            System.Text.StringBuilder stringBuilder = new System.Text.StringBuilder();
            System.Random random = new System.Random();
            for (int i = 0; i < p_iLength; i++)
            {
                switch (random.Next(16))
                {
                    case 10:
                        stringBuilder.Append("A");
                        break;
                    case 11:
                        stringBuilder.Append("B");
                        break;
                    case 12:
                        stringBuilder.Append("C");
                        break;
                    case 13:
                        stringBuilder.Append("D");
                        break;
                    case 14:
                        stringBuilder.Append("E");
                        break;
                    case 15:
                        stringBuilder.Append("F");
                        break;
                    default:
                        stringBuilder.Append(i.ToString());
                        break;
                }
            }
            return stringBuilder.ToString();
        }
    }
}
