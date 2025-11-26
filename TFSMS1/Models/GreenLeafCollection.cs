// paymentManager/Models/GreenLeafCollection.cs
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace paymentManager.Models
{
    public class GreenLeafCollection
    {
        [Key]
        public int CollectionId { get; set; } // Primary Key (auto-generated integer)

        [Required]
        public DateTime CollectionDate { get; set; }

        // Foreign Key to the Supplier (conceptual link, as Supplier is external)
        public int SupplierId { get; set; }

        // Store the original initial weights from the external system for comparison
        [Column(TypeName = "decimal(18, 2)")]
        public decimal InitialNormalTeaLeafWeight { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public decimal InitialGoldenTipTeaLeafWeight { get; set; }

        // Store the actual, potentially edited, weights entered by the factory manager
        [Column(TypeName = "decimal(18, 2)")]
        public decimal NormalTeaLeafWeight { get; set; } // This is the final weight

        [Column(TypeName = "decimal(18, 2)")]
        public decimal GoldenTipTeaLeafWeight { get; set; } // This is the final weight

        // Flag to indicate if there was any difference between initial and actual weights
        public bool HasDifference { get; set; }
    }
}
