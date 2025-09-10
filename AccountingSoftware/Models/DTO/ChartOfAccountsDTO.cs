using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace AccountingSoftware.Models.DTO
{
    public class ChartOfAccountsDTO
    {
        
        public int AccountID { get; set; }   // Will be ignored for create, used for update/delete

        [Required(ErrorMessage = "Account Code is required.")]
        [Range(1000, 999999, ErrorMessage = "Account Code must be between 1000 and 999999.")]
        public int AccountCode { get; set; }

        [Required(ErrorMessage = "Account Name is required.")]
        [StringLength(100, ErrorMessage = "Account Name cannot exceed 100 characters.")]
        public string AccountName { get; set; }

        [Required(ErrorMessage = "Account Type is required.")]
        [RegularExpression("^(Asset|Liability|Equity|Revenue|Expense)$",
           ErrorMessage = "Account Type must be one of: Asset, Liability, Equity, Revenue, Expense.")]
        public string AccountType { get; set; }

        public bool IsActive { get; set; } = true;

        [Range(0, double.MaxValue, ErrorMessage = "Opening Balance must be greater than or equal to 0.")]
        public decimal OpeningBalance { get; set; }

        [StringLength(250, ErrorMessage = "Description cannot exceed 250 characters.")]
        public string Description { get; set; }

        [Required(ErrorMessage = "CreatedAt is required.")]
        [DataType(DataType.Date, ErrorMessage = "Invalid date format.")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime CreatedAt { get; set; }

    }
}