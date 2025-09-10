using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace AccountingSoftware.Models.DTO
{
    public class AddJournalEntryDTO
    {
        public int JournalID { get; set; }

        [Required(ErrorMessage = "Journal Number is required.")]
        [StringLength(50, ErrorMessage = "Journal Number cannot exceed 50 characters.")]
        public string JournalNo { get; set; }

        [Required(ErrorMessage = "Entry Date is required.")]
        [DataType(DataType.Date, ErrorMessage = "Invalid date format.")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime EntryDate { get; set; }

        [StringLength(250, ErrorMessage = "Description cannot exceed 250 characters.")]
        public string Description { get; set; }

        //[Required(ErrorMessage = "CreatedAt is required.")]
        [DataType(DataType.Date, ErrorMessage = "Invalid date format.")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Accept JournalEntryLines as well
        public List<AddJournalEntryLineDTO> JournalEntryLines { get; set; }
    }
}