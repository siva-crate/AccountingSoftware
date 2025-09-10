using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace AccountingSoftware.Models.DTO
{
    public class AddJournalEntryLineDTO
    {
        [Required(ErrorMessage = "AccountID is required.")]
        public int AccountID { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Debit must be >= 0.")]
        public decimal Debit { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Credit must be >= 0.")]
        public decimal Credit { get; set; }

        
    }
}