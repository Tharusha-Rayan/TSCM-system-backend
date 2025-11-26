// Models/GrowerOrder.cs
using System.ComponentModel.DataAnnotations;

namespace TfactoryMng.Model
{
    public class GrowerOrder
    {
        [Key]
        public int GrowerOrderId { get; set; }

        public decimal SuperTeaQuantity { get; set; }
        public decimal GreenTeaQuantity { get; set; }

        [Required]
        public DateTime PlaceDate { get; set; }

        [Required]
        [MaxLength(50)]
        public string TransportMethod { get; set; }

        [Required]
        [MaxLength(50)]
        public string PaymentMethod { get; set; }

        [Required]
        [MaxLength(50)]
        public string OrderStatus { get; set; } // "Received", "NotReceived", etc.

        [Required]
        [MaxLength(255)]
        public string GrowerEmail { get; set; }

        [MaxLength(255)]
        public string? CollectorEmail { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}



namespace TfactoryMng.Model
{
    public class GrowerLocation
    {
        [Key]
        public int LocationId { get; set; }

        [Required]
        [MaxLength(255)]
        public string GrowerEmail { get; set; }

        [Required]
        [MaxLength(255)]
        public string AddressLine1 { get; set; }

        [MaxLength(255)]
        public string? AddressLine2 { get; set; }

        [Required]
        [MaxLength(100)]
        public string City { get; set; }

        [MaxLength(20)]
        public string? PostalCode { get; set; }

        public double? Latitude { get; set; }
        public double? Longitude { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}

// DTOs/GrowerLocationDto.cs
namespace TfactoryMng.DTOs
{
    public class GrowerLocationDto
    {
        public int LocationId { get; set; }
        public string GrowerEmail { get; set; }
        public string AddressLine1 { get; set; }
        public string? AddressLine2 { get; set; }
        public string City { get; set; }
        public string? PostalCode { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string FullAddress => $"{AddressLine1}, {City}" +
            (!string.IsNullOrEmpty(PostalCode) ? $", {PostalCode}" : "");
    }

    public class PendingGrowerOrderDto
    {
        public int GrowerOrderId { get; set; }
        public string GrowerEmail { get; set; }
        public decimal SuperTeaQuantity { get; set; }
        public decimal GreenTeaQuantity { get; set; }
        public DateTime PlaceDate { get; set; }
        public string TransportMethod { get; set; }
        public string PaymentMethod { get; set; }
        public GrowerLocationDto? Location { get; set; }
    }

    public class GrowerMapPointDto
    {
        public string GrowerEmail { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string Address { get; set; }
        public int PendingOrdersCount { get; set; }
        public decimal TotalSuperTea { get; set; }
        public decimal TotalGreenTea { get; set; }
    }
}