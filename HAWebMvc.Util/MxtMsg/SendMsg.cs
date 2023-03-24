using System;
namespace HAWebMvc.Util.MxtMsg
{
    public class SendMsg
    {
        public virtual string ErrPhones
        {
            get;
            set;
        }
        public virtual int JobID
        {
            get;
            set;
        }
        public virtual int OKPhoneCounts
        {
            get;
            set;
        }
        public virtual string RetCode
        {
            get;
            set;
        }
        public virtual int StockReduced
        {
            get;
            set;
        }
        public virtual string Message
        {
            get;
            set;
        }
        public virtual string Rtustr
        {
            get;
            set;
        }
    }
}
