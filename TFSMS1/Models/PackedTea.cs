// paymentManager/Models/PackedTea.cs
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using paymentManager.Models; // Ensure this using directive is present for StockLedgerEntry model

namespace paymentManager.Models
{
    // This model represents the [dbo].[PackedTeas] table
    public class PackedTea
    {
        [Key]
        [Display(Name = "Packed Tea ID")]
        public int PackedTeaId { get; set; } // Primary key

        [Required]
        [StringLength(50)]
        public string Grade { get; set; } = string.Empty; // Tea Grade (e.g., BOPF, FBOP)

        [Required]
        [StringLength(100)]
        [Display(Name = "Garden Mark")]
        public string GardenMark { get; set; } = string.Empty; // Origin of the tea

        [Required]
        [Display(Name = "Financial Year")]
        public int FinancialYear { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Packing Type")]
        public string PackingType { get; set; } = string.Empty; // e.g., "Paper Sack", "Wooden Chest"

        [Required]
        [Column(TypeName = "decimal(18, 2)")]
        [Display(Name = "Initial Weight (Kg)")]
        public decimal InitialWeightKg { get; set; }

        [Required]
        [Display(Name = "Packing Date")]
        public DateTime PackingDate { get; set; }

        // Assuming these exist based on standard practice
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // NEW: Navigation property to StockLedgerEntry (for one-to-one relationship)
        // One PackedTea has one StockLedgerEntry
        public StockLedgerEntry? StockLedgerEntry { get; set; } // Nullable if StockLedgerEntry is created later
    }
}
