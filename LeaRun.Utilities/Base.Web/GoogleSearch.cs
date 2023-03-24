using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace LeaRun.Utilities
{
    public class GoogleSearch
    {

        public List<Keyword> GetKeywords(string html, string word)
        {
            int i = 1;
            List<Keyword> keywords = new List<Keyword>();

            Regex regTable = new Regex("<h3 class=\"r\"><a.*?href=\"(?<url>.*?)\".*?>(?<content>.*?)</a>", RegexOptions.IgnoreCase);
            Regex regA = new Regex(@"(?is)<a/b[^>]*?href=(['""]?)(?<link>[^'""/s>]+)/1[^>]*>(?<title>.*?)</a>", RegexOptions.IgnoreCase);

            MatchCollection mcTable = regTable.Matches(html);
            foreach (Match mTable in mcTable)
            {
                if (mTable.Success)
                {
                    Keyword keyword = new Keyword();
                    string link = mTable.Groups["url"].Value.Replace("/url?q=", "").Replace("%3F", "?").Replace("%3D", "=").Replace("%26", "&").Replace("%25", "%");
                    if (link.Contains("&sa=U"))
                    {
                        link = link.Substring(0, link.IndexOf("&sa="));
                    }
                    keyword.ID = i++;
                    keyword.Title = Regex.Replace(mTable.Groups["content"].Value, "<[^>]*>", string.Empty);
                    keyword.Link = link;
                    keyword.Source = "Google";
                    if (keyword.Link.Contains("http"))
                    {
                        keywords.Add(keyword);
                    }
                }
            }
            return keywords;
        }
    }
}