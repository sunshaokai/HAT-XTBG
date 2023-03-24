using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LeaRun.Utilities
{
    public  class SaveMessage
    {
        public bool Success { get; set; }

        public string Code { get; set; }

        public string Message { get; set; }

        public object Entity { get; set; }
    }
}
