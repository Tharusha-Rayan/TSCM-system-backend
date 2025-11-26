using System.ComponentModel.DataAnnotations;

namespace TfactoryMng.DTOs
{
    public class RouteLocationDto
    {
        [Required]
        public string Address { get; set; } = string.Empty;

        [Required]
        public double Latitude { get; set; }

        [Required]
        public double Longitude { get; set; }
    }
}