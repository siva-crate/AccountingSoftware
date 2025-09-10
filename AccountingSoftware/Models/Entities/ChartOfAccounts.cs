using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AccountingSoftware.Models
{
    public class ChartOfAccounts
    {
        public virtual int AccountID { get; set; }
        public virtual int AccountCode { get; set; }
        public virtual string AccountName { get; set; }
        public virtual string AccountType { get; set; }
        public virtual bool IsActive { get; set; }
        public virtual DateTime CreatedAt { get; set; }
        public virtual decimal OpeningBalance { get; set; }
        public virtual string Description { get; set; }

        


    }
}