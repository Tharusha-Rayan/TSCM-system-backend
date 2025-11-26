// paymentManager/Models/SalesEntry.cs
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using paymentManager.Models; // Ensure this using directive is present for Invoice model

namespace paymentManager.Models
{
    public class SalesEntry
    {
        [Key]
        public int Id { get; set; } // Primary key for sales record

        [Display(Name = "Invoice ID")]
        public int? InvoiceId { get; set; } // Nullable for existing entries, but should be set for new ones

        [ForeignKey("InvoiceId")]
        public Invoice? Invoice { get; set; } // Navigation property to the Invoice

        [Required]
        [StringLength(100)]
        public string InvoiceNumber { get; set; } = string.Empty;

        [Required]
        public DateTime SaleDate { get; set; } // Date of the sale

        [Required]
        [StringLength(100)]
        public string CustomerName { get; set; } = string.Empty; // Customer who bought the tea

        [Required]
        [StringLength(100)]
        public string TeaGrade { get; set; } = string.Empty; // Specific tea grade sold

        [Required]
        [Column(TypeName = "decimal(18, 2)")] // Quantity in Kilograms
        public decimal QuantityKg { get; set; }

        [Required]
        [Column(TypeName = "decimal(18, 2)")] // Price per Kilogram
        public decimal UnitPriceKg { get; set; }

        [Required]
        [Column(TypeName = "decimal(18, 2)")] // Total amount for this line item
        public decimal TotalAmount { get; set; }

        // REMOVED: Remarks property
        // [StringLength(255)]
        // public string? Remarks { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}
