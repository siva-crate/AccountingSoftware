using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AccountingSoftware.Models
{
    public class Ledger
    {

        public virtual int LedgerID { get; set; }
        public virtual int AccountID { get; set; }
        public virtual int JournalID { get; set; }
        public virtual DateTime EntryDate { get; set; }
        public virtual decimal Debit { get; set; }
        public virtual decimal Credit { get; set; }
        public virtual decimal RunningBalance { get; set; }

       

    }
}