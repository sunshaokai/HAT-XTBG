using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
namespace LeaRun.Entity
{
    public partial class Flow_TypeModel : BaseEntity
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public DateTime? CreateTime { get; set; }
        public string Remark { get; set; }
        public int? Sort { get; set; }
        public List<Flow_Form> formList { get; set; }

    }
}
