// paymentManager/Models/GratisIssue.cs
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace paymentManager.Models
{
    public class GratisIssue
    {
        [Key] // Primary Key
        public int Id { get; set; }

        [Required]
        public DateTime IssueDate { get; set; } // Date of issue

        [Required]
        [StringLength(100)]
        public string Purpose { get; set; } // e.g., Sample, Donation, Internal Consumption

        [Required]
        [StringLength(255)]
        public string Receiver { get; set; } // Who received the issue

        [Required]
        [Column(TypeName = "decimal(18, 2)")] // Ensure correct decimal precision for Kilos
        public decimal QuantityKg { get; set; } // Quantity in Kilograms

        [Required]
        [StringLength(100)]
        public string TeaGrade { get; set; } // Specific type/grade of tea (e.g., BOPF, Green Tea Sencha)

        [StringLength(100)]
        public string BatchLotNumber { get; set; } // Optional: For traceability

        [StringLength(255)]
        public string ReferenceMemo { get; set; } // Optional: Internal reference number/memo

        [StringLength(500)]
        public string Remarks { get; set; } // Optional: Additional notes

        public DateTime CreatedAt { get; set; } = DateTime.Now; // Automatically set on creation
        public DateTime UpdatedAt { get; set; } = DateTime.Now; // Automatically set on update
    }
}
