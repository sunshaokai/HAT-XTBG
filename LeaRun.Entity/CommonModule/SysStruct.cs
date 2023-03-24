using System;
using System.Collections.Generic;
namespace LeaRun.Entity
{
    public partial class SysStruct
    {
        public SysStruct()
        {
            this.SysPosition = new HashSet<Base_Post>();
            this.SysStruct1 = new HashSet<SysStruct>();
            this.SysUser = new HashSet<Base_User>();
        }
    
        public string Id { get; set; }
        public string Name { get; set; }
        public string ParentId { get; set; }
        public int Sort { get; set; }
        public string Higher { get; set; }
        public bool Enable { get; set; }
        public string Remark { get; set; }
        public System.DateTime CreateTime { get; set; }
    
        public virtual ICollection<Base_Post> SysPosition { get; set; }
        public virtual ICollection<SysStruct> SysStruct1 { get; set; }
        public virtual SysStruct SysStruct2 { get; set; }
        public virtual ICollection<Base_User> SysUser { get; set; }
    }
}
