using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace AccountingSoftware.Models.DTO
{
    public class LedgerDTO
    {
        public int LedgerID { get; set; }

        [Required(ErrorMessage = "AccountID is required.")]
        public int AccountID { get; set; }

        [Required(ErrorMessage = "JournalID is required.")]
        public int JournalID { get; set; }

        [Required(ErrorMessage = "EntryDate is required.")]
        [DataType(DataType.Date, ErrorMessage = "Invalid date format.")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime EntryDate { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Debit must be >= 0.")]
        public decimal Debit { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Credit must be >= 0.")]
        public decimal Credit { get; set; }

        [Range(double.MinValue, double.MaxValue, ErrorMessage = "RunningBalance must be a valid number.")]
        public decimal RunningBalance { get; set; }
    }
}