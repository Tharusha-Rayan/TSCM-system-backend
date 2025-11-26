// ==================================================
// Filename: Services/ReportService.cs (Final & Corrected)
// ==================================================
using Microsoft.EntityFrameworkCore;
using paymentManager.Data;
using TfactoryMng.DTOs;
using TfactoryMng.Model;

namespace TfactoryMng.Services
{
    public class ReportService : IReportService
    {
        private readonly ApplicationDbContext _context;

        public ReportService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CollectorCostReportDto>> GetCostReportAsync(DateTime startDate, DateTime endDate)
        {
            var completedTrips = await _context.TripRecords
                .Where(t => t.ActualArrival.HasValue &&
                             t.ActualArrival.Value.Date >= startDate.Date &&
                             t.ActualArrival.Value.Date <= endDate.Date)
                .Include(t => t.Route)
                .Include(t => t.Collector)
                .AsNoTracking()
                .ToListAsync();

            var report = completedTrips
                .Where(t => t.Collector != null && t.Route != null)
                .GroupBy(t => new {
                    t.Collector.CollectorId,
                    t.Collector.Name,
                    t.Collector.RatePerKm
                })
                .Select(g => new CollectorCostReportDto
                {
                    CollectorId = g.Key.CollectorId,
                    CollectorName = g.Key.Name,
                    TotalTrips = g.Count(),
                    // === FIX #1: Explicitly cast the double to a decimal before summing ===
                    TotalDistance = g.Sum(t => (decimal)t.Route.Distance),
                    // === FIX #2: The existing cast here is correct ===
                    TotalCost = g.Sum(t => (decimal)t.Route.Distance * g.Key.RatePerKm)
                })
                .ToList();

            return report;
        }

        public async Task<IEnumerable<CollectorPerformanceReportDto>> GetCollectorPerformanceReportAsync(DateTime startDate, DateTime endDate)
        {
            // (This method remains correct)
            var departedTrips = await _context.TripRecords
                .Where(t => t.ActualDeparture.HasValue &&
                             t.ActualDeparture.Value.Date >= startDate.Date &&
                             t.ActualDeparture.Value.Date <= endDate.Date)
                .Include(t => t.Collector)
                .AsNoTracking()
                .ToListAsync();

            var report = departedTrips
                .Where(t => t.Collector != null)
                .GroupBy(t => new { t.Collector.CollectorId, t.Collector.Name })
                .Select(g => new CollectorPerformanceReportDto
                {
                    CollectorId = g.Key.CollectorId,
                    CollectorName = g.Key.Name,
                    TotalTripsCompleted = g.Count(),
                    OnTimeTrips = g.Count(t => t.IsOnTime),
                    OnTimePercentage = g.Any() ? Math.Round((double)g.Count(t => t.IsOnTime) / g.Count() * 100.0, 2) : 0
                })
                .ToList();

            return report;
        }

        public async Task<IEnumerable<RoutePerformanceReportDto>> GetRoutePerformanceReportAsync(DateTime startDate, DateTime endDate)
        {
            // (This method also needs the same fix)
            var completedTrips = await _context.TripRecords
                .Where(t => t.ActualArrival.HasValue && t.ActualDeparture.HasValue &&
                             t.ActualArrival.Value.Date >= startDate.Date &&
                             t.ActualArrival.Value.Date <= endDate.Date)
                .Include(t => t.Route)
                    .ThenInclude(r => r.Collector)
                .AsNoTracking()
                .ToListAsync();

            var report = completedTrips
                .Where(t => t.Route != null && t.Route.Collector != null)
                .GroupBy(t => new { t.Route.rId, t.Route.rName, t.Route.Distance })
                .Select(g => {
                    // === FIX #3: Explicitly cast to decimal for calculations ===
                    var totalCostForRoute = g.Sum(t => (decimal)t.Route.Distance * t.Route.Collector.RatePerKm);
                    var totalDistanceForRoute = (decimal)g.Key.Distance;

                    return new RoutePerformanceReportDto
                    {
                        RouteId = g.Key.rId,
                        RouteName = g.Key.rName,
                        TotalTrips = g.Count(),
                        AverageTripDurationHours = Math.Round(g.Average(t => (t.ActualArrival.Value - t.ActualDeparture.Value).TotalHours), 2),
                        OnTimeDeparturePercentage = g.Any() ? Math.Round((double)g.Count(t => t.IsOnTime) / g.Count() * 100.0, 2) : 0,
                        TotalCost = totalCostForRoute,
                        CostPerKm = totalDistanceForRoute > 0 ? totalCostForRoute / totalDistanceForRoute : 0
                    };
                })
                .ToList();

            return report;
        }
    }
}