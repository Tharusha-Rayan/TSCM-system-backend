using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TfactoryMng.Model
{
    public class Vehicle
    {
        [Key]
        public int VehicleId { get; set; }

        [Required]
        [StringLength(50)]
        public string LicensePlate { get; set; } = string.Empty;

        [Required]
        public decimal Volume { get; set; }

        [StringLength(100)]
        public string? Model { get; set; }

        [Required]
        public int CollectorId { get; set; }

        [ForeignKey("CollectorId")]
        public Collector Collector { get; set; } = null!;

        // New boolean properties
        public bool IsClean { get; set; }
        public bool HasGoodTires { get; set; }
        public bool HasVentilation { get; set; }
        public bool IsPestFree { get; set; }
        public bool HasValidDocs { get; set; }
        public bool HasFireExtinguisher { get; set; }
    }
}