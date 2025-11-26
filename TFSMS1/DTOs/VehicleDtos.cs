using System.ComponentModel.DataAnnotations;

namespace TfactoryMng.DTOs
{
    public class CreateUpdateVehicleDto
    {
        [Required]
        public int CollectorId { get; set; }

        [Required, StringLength(50)]
        public string LicensePlate { get; set; } = string.Empty;

        [Required]
        public double Volume { get; set; }

        [StringLength(100)]
        public string? Model { get; set; }

        // New boolean properties
        public bool IsClean { get; set; }
        public bool HasGoodTires { get; set; }
        public bool HasVentilation { get; set; }
        public bool IsPestFree { get; set; }
        public bool HasValidDocs { get; set; }
        public bool HasFireExtinguisher { get; set; }
    }

    public class VehicleResponseDto
    {
        public int VehicleId { get; set; }
        public string LicensePlate { get; set; } = string.Empty;
        public string? Model { get; set; }
        public double Volume { get; set; }
        public int CollectorId { get; set; }
        public string? CollectorName { get; set; }

        // New boolean properties
        public bool IsClean { get; set; }
        public bool HasGoodTires { get; set; }
        public bool HasVentilation { get; set; }
        public bool IsPestFree { get; set; }
        public bool HasValidDocs { get; set; }
        public bool HasFireExtinguisher { get; set; }
    }
}