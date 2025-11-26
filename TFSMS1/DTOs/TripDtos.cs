//using System.ComponentModel.DataAnnotations;

//namespace TfactoryMng.DTOs
//{
//    // For scheduling a new trip

//    public class TripStopDto
//    {
//        public string GrowerEmail { get; set; } = string.Empty;
//        public int StopOrder { get; set; }
//    }

//    public class ScheduleTripDto
//    {
//        [Required]
//        public int RouteId { get; set; }

//        [Required]
//        public int CollectorId { get; set; }

//        [Required]
//        public DateTime ScheduledDeparture { get; set; }

//        // --- ADD THIS NEW PROPERTY ---
//        [Required]
//        public DateTime ScheduledArrival { get; set; }

//        public List<string> GrowerEmails { get; set; } = new();

//    }

//    // For updating a trip's status (e.g., when it departs or arrives)
//    public class UpdateTripStatusDto
//    {
//        public DateTime? ActualDeparture { get; set; }
//        public DateTime? ActualArrival { get; set; }
//    }

//    // For viewing a trip's details in a list or by itself
//    public class TripResponseDto
//    {
//        public int TripId { get; set; }
//        public int RouteId { get; set; }
//        public string? RouteName { get; set; }
//        public int CollectorId { get; set; }
//        public string? CollectorName { get; set; }
//        public DateTime ScheduledDeparture { get; set; }

//        // --- ADD THIS NEW PROPERTY ---
//        public DateTime ScheduledArrival { get; set; }

//        public DateTime? ActualDeparture { get; set; }
//        public DateTime? ActualArrival { get; set; }
//        public bool IsOnTime { get; set; }

//        public List<TripStopDto> Stops { get; set; } = new();
//    }
//}



// ==================================================
// Filename: DTOs/TripDtos.cs (CORRECTED)
// ==================================================
using System.ComponentModel.DataAnnotations;

namespace TfactoryMng.DTOs
{
    public class TripStopDto
    {
        public string GrowerEmail { get; set; } = string.Empty;
        public int StopOrder { get; set; }

        // --- FIX: Add the missing properties ---
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string Address { get; set; } = string.Empty;
    }

    public class ScheduleTripDto
    {
        [Required]
        public int RouteId { get; set; }

        [Required]
        public int CollectorId { get; set; }

        [Required]
        public DateTime ScheduledDeparture { get; set; }

        [Required]
        public DateTime ScheduledArrival { get; set; }

        public List<string> GrowerEmails { get; set; } = new();
    }

    public class UpdateTripStatusDto
    {
        public DateTime? ActualDeparture { get; set; }
        public DateTime? ActualArrival { get; set; }
    }

    public class TripResponseDto
    {
        public int TripId { get; set; }
        public int RouteId { get; set; }
        public string? RouteName { get; set; }
        public int CollectorId { get; set; }
        public string? CollectorName { get; set; }
        public DateTime ScheduledDeparture { get; set; }
        public DateTime ScheduledArrival { get; set; }
        public DateTime? ActualDeparture { get; set; }
        public DateTime? ActualArrival { get; set; }
        public bool IsOnTime { get; set; }
        public List<TripStopDto> Stops { get; set; } = new();

        public RouteSummaryDto? Route { get; set; }
    }

    public class RouteSummaryDto
    {
        public int RId { get; set; }
        public string RName { get; set; } = string.Empty;
        public string StartLocationAddress { get; set; } = string.Empty;
        public string EndLocationAddress { get; set; } = string.Empty;
    }

}