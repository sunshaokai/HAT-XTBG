using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LeaRun.Entity.WX.Models
{
    public class QywxEmail
    {
        public EmailAddress to { get; set; }
        public EmailAddress cc { get; set; }
        public EmailAddress bcc { get; set; }
        
        public string subject { get; set; }
        
        public string content { get; set; }
       
        public IList<attachment> attachment_list { get; set; }
    }
   public class EmailAddress
    {
        public IList<string> emails { get; set; }
        public IList<string> userids { get; set; }
    }
    
    public class attachment {
        public string file_name { get; set; }
        public string content { get; set; }
    }
}
