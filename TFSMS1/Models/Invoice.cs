// paymentManager/Models/Invoice.cs
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic; // For ICollection
using paymentManager.Models; // Ensure this using directive is present for StockLedgerEntry model

namespace paymentManager.Models
{
    // This model now precisely matches the [dbo].[Invoices] table from your friend's SELECT query
    public class Invoice
    {
        [Key]
        [Display(Name = "Invoice ID")]
        public int InvoiceId { get; set; } // Primary key, matching friend's column name

        [Required]
        [StringLength(50)]
        [Display(Name = "Invoice Number")]
        public string InvoiceNumber { get; set; } = string.Empty; // Unique human-readable invoice number

        [Required]
        [Display(Name = "Stock Ledger Entry ID")]
        public int StockLedgerEntryId { get; set; } // Foreign Key to StockLedgerEntries table

        [ForeignKey("StockLedgerEntryId")] // This attribute belongs on the FK property
        public StockLedgerEntry? StockLedgerEntry { get; set; } // Navigation property to StockLedgerEntry

        [Required]
        [StringLength(100)]
        [Display(Name = "Broker Name")]
        public string BrokerName { get; set; } = string.Empty; // Matches friend's schema

        [Required]
        [Display(Name = "Invoice Date")]
        public DateTime InvoiceDate { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Status")]
        public string Status { get; set; } = "Pending"; // Matches friend's single 'Status' field (e.g., Pending, Dispatched, Paid)

        [Required]
        [Column(TypeName = "decimal(18, 2)")]
        [Display(Name = "Sold Price Per Kg")]
        public decimal SoldPricePerKg { get; set; } // Matches friend's schema

        [Required]
        [Column(TypeName = "decimal(18, 2)")]
        [Display(Name = "Total Amount")]
        public decimal TotalAmount { get; set; } // Sum of all line items on this invoice

        [StringLength(100)] // Assuming max length for BuyerName
        [Display(Name = "Buyer Name")]
        public string? BuyerName { get; set; } // Matches friend's schema, made nullable

        // Assuming CreatedAt and UpdatedAt exist in actual table based on standard practice
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // Navigation property for SalesEntries (One Invoice can have many SalesEntries)
        public ICollection<SalesEntry>? SalesEntries { get; set; } 

        // Navigation property for Sales Charges (One Invoice can have many SalesCharges)
        public ICollection<SalesCharge>? SalesCharges { get; set; } 

        // Navigation property for Dispatches (One Invoice can have many Dispatches)
        //public ICollection<Dispatch>? Dispatches { get; set; } 
    }
}
