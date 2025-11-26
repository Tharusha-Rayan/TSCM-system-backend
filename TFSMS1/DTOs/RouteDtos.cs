using System.ComponentModel.DataAnnotations;

namespace TfactoryMng.DTOs
{

    public class CreateUpdateRouteDto
    {
        [Required, StringLength(100)]
        public string rName { get; set; } = string.Empty;

        // === FIX: Changed from string to the new complex type ===
        [Required]
        public RouteLocationDto StartLocation { get; set; }

        // === FIX: Changed from string to the new complex type ===
        [Required]
        public RouteLocationDto EndLocation { get; set; }

        [Required]
        public double Distance { get; set; } // Use double to match the frontend

        public int? CollectorId { get; set; }

        // === FIX: This property is completely removed ===
        // public ICollection<GrowerLocationDto> GrowerLocations { get; set; } = new List<GrowerLocationDto>();
    }
}