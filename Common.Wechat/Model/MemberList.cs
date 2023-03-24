using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Common.Wechat.Model
{
    public class MemberList
    {
        public MemberList()
        {
            this.userlist = new List<Member>();
        }

        public int errcode { get; set; }

        public string errmsg { get; set; }

        public List<Member> userlist { get; set; }

    }
}
