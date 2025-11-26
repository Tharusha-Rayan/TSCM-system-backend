// paymentManager/Models/SalesCharge.cs
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using paymentManager.Models;

namespace paymentManager.Models
{
    public class SalesCharge
    {
        [Key]
        [Display(Name = "Sales Charge ID")]
        public int SalesChargeId { get; set; }

        [Required]
        [Display(Name = "Invoice ID")]
        public int InvoiceId { get; set; }

        [ForeignKey("InvoiceId")]
        public Invoice? Invoice { get; set; }

        // REMOVED: SaleReference - this column doesn't exist in your database
        // [StringLength(100)]
        // [Display(Name = "Sale Reference")]
        // public string? SaleReference { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Charge Type")]
        public string ChargeType { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal Amount { get; set; }

        [Display(Name = "Charge Date")]
        public DateTime? ChargeDate { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}