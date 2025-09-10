using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AccountingSoftware.Models
{
    public class JournalEntryLine
    {
        public virtual int LineID { get; set; }
        
        public virtual decimal Debit { get; set; }
        public virtual decimal Credit { get; set; }
        public virtual string LF { get; set; }=String.Empty;
        public virtual DateTime CreatedAt { get; set; }=DateTime.Now;

        public virtual int JournalID { get; set; }
        public virtual int AccountID { get; set; }

        public virtual JournalEntry JournalEntry { get; set; }

        public virtual ChartOfAccounts ChartOfAccounts { get; set; }







    }
}