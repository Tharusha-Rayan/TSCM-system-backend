// Models/ReturnEntry.cs (Optional, but good practice)
using System;

namespace paymentManager.Models // Adjust namespace
{
    public class ReturnEntry
    {
        public int Id { get; set; }
        public string Season { get; set; }
        public string GardenMark { get; set; }
        public string InvoiceNumber { get; set; }
        public DateTime ReturnDate { get; set; }
        public decimal KilosReturned { get; set; }
        public string Reason { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}