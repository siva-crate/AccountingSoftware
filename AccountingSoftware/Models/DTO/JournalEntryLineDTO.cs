using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace AccountingSoftware.Models.DTO
{
    public class JournalEntryLineDTO
    {
        public int LineID { get; set; }  // Used for Get/Update/Delete

        [Required(ErrorMessage = "JournalID is required.")]
        public int JournalID { get; set; }

        [Required(ErrorMessage = "AccountID is required.")]
        public int AccountID { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Debit must be >= 0.")]
        public decimal Debit { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Credit must be >= 0.")]
        public decimal Credit { get; set; }

        [StringLength(50, ErrorMessage = "LF cannot exceed 50 characters.")]
        public string LF { get; set; } = String.Empty;

        
        [DataType(DataType.Date, ErrorMessage = "Invalid date format.")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}