// paymentManager/Models/StockLedgerEntry.cs
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using paymentManager.Models; // Ensure this using directive is present

namespace paymentManager.Models
{
    // This model represents the [dbo].[StockLedgerEntries] table from your friend's schema
    public class StockLedgerEntry
    {
        [Key]
        [Display(Name = "Stock Ledger Entry ID")]
        public int StockLedgerEntryId { get; set; } // Primary key

        [Required]
        [Display(Name = "Packed Tea ID")]
        public int PackedTeaId { get; set; } // Foreign Key to PackedTea table

        [ForeignKey("PackedTeaId")]
        public PackedTea? PackedTea { get; set; } // Navigation property to the PackedTea

        [Required]
        [StringLength(50)]
        public string Status { get; set; } = "Unsold"; // e.g., "Unsold", "Invoiced", "Sold"

        [Required]
        [Column(TypeName = "decimal(18, 2)")]
        [Display(Name = "Current Weight (Kg)")]
        public decimal CurrentWeightKg { get; set; } // Current weight (decreases on sale/dispatch)

        // Nullable FK to Invoice if this stock ledger entry is linked to an invoice
        [Display(Name = "Invoice ID")]
        public int? InvoiceId { get; set; } // Foreign Key to Invoice table (nullable)

        [ForeignKey("InvoiceId")]
        public Invoice? Invoice { get; set; } // Navigation property to the Invoice (nullable)

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}
