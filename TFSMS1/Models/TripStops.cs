using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace TfactoryMng.Model
{
    public class TripStop
    {
        [Key]
        public int TripStopId { get; set; }

        [Required]
        public int TripId { get; set; }

        [Required]
        public string GrowerEmail { get; set; } = string.Empty;

        // The order in which the grower was added/will be visited.
        [Required]
        public int StopOrder { get; set; }

        // Navigation property back to the main trip record
        [JsonIgnore] // Prevents circular reference issues in serialization
        public TripRecord? TripRecord { get; set; }
    }
}