using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AccountingSoftware.Models.DTO
{
    public class JournalEntryRowDto
    {
        public string JournalEntryNumber { get; set; }
        public DateTime Date { get; set; }
        public string Particulars { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }

        
       
    }
}