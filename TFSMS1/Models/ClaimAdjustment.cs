// paymentManager/Models/ClaimAdjustment.cs
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace paymentManager.Models
{
    public class ClaimAdjustment
    {
        [Key]
        public int Id { get; set; } // Primary key for the adjustment

        [Required]
        public string ClaimReference { get; set; } = string.Empty; // Reference to the original claim (e.g., Invoice Number or Claim ID)

        [Required]
        public string AdjustmentType { get; set; } = string.Empty; // e.g., "Full Credit", "Partial Refund", "Reshipment", "Exchange"

        public string AdjustmentDetails { get; set; } = string.Empty; // Detailed description of the adjustment

        public DateTime AdjustmentDate { get; set; } // Date the adjustment was made

        // NEW: Add ResolutionType property to ClaimAdjustment as well
        // This allows the adjustment itself to carry the resolution type if it's the final action
        [StringLength(100)] // Max length for resolution type
        public string? ResolutionType { get; set; } // Can be null if not applicable or not yet set

        // Optional: Link to the ClaimEntry if you want a direct relationship
        // public int ClaimEntryId { get; set; }
        // [ForeignKey("ClaimEntryId")]
        // public ClaimEntry ClaimEntry { get; set; }
    }
}
