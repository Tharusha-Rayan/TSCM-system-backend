
using Microsoft.EntityFrameworkCore;
using paymentManager.Data;
using TfactoryMng.DTOs;
using TfactoryMng.Model;

namespace TfactoryMng.Services
{
    public class TripRecordService : ITripRecordService
    {
        private readonly ApplicationDbContext _context;

        public TripRecordService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<TripResponseDto> ScheduleTripAsync(ScheduleTripDto dto)
        {
            if (!await _context.RtLists.AnyAsync(r => r.rId == dto.RouteId))
                throw new KeyNotFoundException($"Route with ID {dto.RouteId} not found.");
            if (!await _context.Collectors.AnyAsync(c => c.CollectorId == dto.CollectorId))
                throw new KeyNotFoundException($"Collector with ID {dto.CollectorId} not found.");

            var newTrip = new TripRecord
            {
                RouteId = dto.RouteId,
                CollectorId = dto.CollectorId,
                ScheduledDeparture = dto.ScheduledDeparture,
                ScheduledArrival = dto.ScheduledArrival
            };

            for (int i = 0; i < dto.GrowerEmails.Count; i++)
            {
                newTrip.Stops.Add(new TripStop
                {
                    GrowerEmail = dto.GrowerEmails[i],
                    StopOrder = i + 1
                });
            }

            _context.TripRecords.Add(newTrip);
            await _context.SaveChangesAsync();

            // We must reload the trip to get all the navigation properties for mapping.
            var createdTrip = await _context.TripRecords
                .Where(t => t.TripId == newTrip.TripId)
                .Include(t => t.Route)
                .Include(t => t.Collector)
                .Include(t => t.Stops)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            return createdTrip != null ? MapToDto(createdTrip)
                   : throw new InvalidOperationException("Could not retrieve newly created trip.");
        }

        public async Task<TripResponseDto?> UpdateTripStatusAsync(int tripId, UpdateTripStatusDto dto)
        {
            var trip = await _context.TripRecords
                .Include(t => t.Route)
                .Include(t => t.Collector)
                .Include(t => t.Stops)
                .FirstOrDefaultAsync(t => t.TripId == tripId);

            if (trip == null) return null;

            trip.ActualDeparture = dto.ActualDeparture ?? trip.ActualDeparture;
            trip.ActualArrival = dto.ActualArrival ?? trip.ActualArrival;

            await _context.SaveChangesAsync();

            return MapToDto(trip);
        }

        public async Task<IEnumerable<TripResponseDto>> GetAllTripsAsync()
        {
            // FIX: First, fetch all data from the database into memory.
            var trips = await _context.TripRecords
                .Include(t => t.Route)
                .Include(t => t.Collector)
                .Include(t => t.Stops)
                .AsNoTracking()
                .ToListAsync();

            // FIX: THEN, map the in-memory objects to DTOs. This avoids the LINQ translation error.
            return trips.Select(t => MapToDto(t)).ToList();
        }

        public async Task<TripResponseDto?> GetTripByIdAsync(int tripId)
        {
            // FIX: First, fetch the single record from the database.
            var trip = await _context.TripRecords
                .Where(t => t.TripId == tripId)
                .Include(t => t.Route)
                .Include(t => t.Collector)
                .Include(t => t.Stops)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            // FIX: THEN, map it if it exists.
            return trip == null ? null : MapToDto(trip);
        }

        public async Task<bool> DeleteTripAsync(int tripId)
        {
            var trip = await _context.TripRecords.FindAsync(tripId);
            if (trip == null) return false;

            _context.TripRecords.Remove(trip);
            await _context.SaveChangesAsync();
            return true;
        }

        private TripResponseDto MapToDto(TripRecord t)
        {
            var growerEmails = t.Stops.Select(s => s.GrowerEmail).ToList();
            var locations = _context.GrowerLocations
                                    .AsNoTracking()
                                    .Where(gl => growerEmails.Contains(gl.GrowerEmail))
                                    .ToDictionary(gl => gl.GrowerEmail);

            return new TripResponseDto
            {
                TripId = t.TripId,
                CollectorId = t.CollectorId,
                CollectorName = t.Collector?.Name,
                ScheduledDeparture = t.ScheduledDeparture,
                ScheduledArrival = t.ScheduledArrival,
                ActualDeparture = t.ActualDeparture,
                ActualArrival = t.ActualArrival,
                IsOnTime = t.IsOnTime,

                // --- ALL FIXES ARE HERE ---
                Route = t.Route == null ? null : new RouteSummaryDto
                {
                    // FIX: Casing corrected to PascalCase
                    RId = t.Route.rId,
                    RName = t.Route.rName,
                    StartLocationAddress = t.Route.StartLocationAddress,
                    EndLocationAddress = t.Route.EndLocationAddress
                }, // <-- FIX: Added the missing comma here

                Stops = t.Stops.Select(ts =>
                {
                    locations.TryGetValue(ts.GrowerEmail, out var location);
                    return new TripStopDto
                    {
                        GrowerEmail = ts.GrowerEmail,
                        StopOrder = ts.StopOrder,
                        Latitude = location?.Latitude ?? 0,
                        Longitude = location?.Longitude ?? 0,
                        Address = location != null ? $"{location.AddressLine1}, {location.City}" : "N/A"
                    };
                }).OrderBy(s => s.StopOrder).ToList()
            };
        }
    }
}
