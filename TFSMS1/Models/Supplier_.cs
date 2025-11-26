// paymentManager/Models/Supplier.cs
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace paymentManager.Models
{
    // This model represents data fetched from a simulated external supplier system
    public class Supplier_
    {
        [Key]
        public int SupplierId { get; set; } // Unique ID for the supplier (from external system)

        // Removed: public string SupplierName { get; set; } = string.Empty;

        // Initial weights for a specific date (simulated as coming with supplier data)
        [Column(TypeName = "decimal(18, 2)")]
        public decimal InitialNormalTeaLeafWeight { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public decimal InitialGoldenTipTeaLeafWeight { get; set; } // Can be 0 if not available

        public DateTime DataDate { get; set; } // The date for which these initial weights are valid/provided
    }
}
