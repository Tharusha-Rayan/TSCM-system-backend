// paymentManager/Models/ClaimEntry.cs
using System;
using System.ComponentModel.DataAnnotations;

namespace paymentManager.Models
{
    public class ClaimEntry
    {
        [Key]
        public int Id { get; set; }

        public string ClaimType { get; set; } = string.Empty;
        public string InvoiceNumber { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public DateTime? ReturnDate { get; set; }
        public string Remark { get; set; } = string.Empty;

        // NEW: Add ResolutionType property
        [StringLength(100)] // Max length for resolution type
        public string? ResolutionType { get; set; } // Can be null if not yet resolved
    }
}
