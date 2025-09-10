using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AccountingSoftware.Models
{
    public class JournalEntry
    {
        public virtual int JournalID { get; set; }
        public virtual string JournalNo { get; set; }
        public virtual DateTime EntryDate { get; set; }
        public virtual string Description { get; set; }
        public virtual DateTime CreatedAt { get; set; }

        
    }
}