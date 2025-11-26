// Services/GrowerService.cs - FIXED VERSION
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using paymentManager.Data;
using TfactoryMng.DTOs;
using TfactoryMng.Model;
using TfactoryMng.Services;

namespace TfactoryMng.Services
{
    public interface IGrowerService
    {
        Task<List<GrowerMapPointDto>> GetPendingGrowerLocationsAsync();
        Task<List<PendingGrowerOrderDto>> GetPendingOrdersWithLocationsAsync();
    }

    public class GrowerService : IGrowerService
    {
        private readonly ApplicationDbContext _context;

        public GrowerService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<GrowerMapPointDto>> GetPendingGrowerLocationsAsync()
        {
            // FIXED: Look for "Pending" status instead of "notreceived"
            var pendingOrders = await _context.GrowerOrders
                .Where(o => o.OrderStatus.ToLower() == "pending") // CHANGED FROM "notreceived" TO "pending"
                .GroupBy(o => o.GrowerEmail)
                .Select(g => new
                {
                    GrowerEmail = g.Key,
                    OrderCount = g.Count(),
                    TotalSuperTea = g.Sum(o => o.SuperTeaQuantity),
                    TotalGreenTea = g.Sum(o => o.GreenTeaQuantity)
                })
                .ToListAsync();

            // Get grower emails
            var growerEmails = pendingOrders.Select(p => p.GrowerEmail).ToList();

            // Get locations for these growers
            var growerLocations = await _context.GrowerLocations
                .Where(l => growerEmails.Contains(l.GrowerEmail))
                .ToListAsync();

            // Combine the data
            var mapPoints = pendingOrders
                .Join(growerLocations,
                    order => order.GrowerEmail,
                    location => location.GrowerEmail,
                    (order, location) => new GrowerMapPointDto
                    {
                        GrowerEmail = order.GrowerEmail,
                        Latitude = location.Latitude ?? 0,
                        Longitude = location.Longitude ?? 0,
                        Address = $"{location.AddressLine1}, {location.City}" +
                            (!string.IsNullOrEmpty(location.PostalCode) ? $", {location.PostalCode}" : ""),
                        PendingOrdersCount = order.OrderCount,
                        TotalSuperTea = order.TotalSuperTea,
                        TotalGreenTea = order.TotalGreenTea
                    })
                .Where(mp => mp.Latitude != 0 && mp.Longitude != 0) // Only include locations with valid coordinates
                .ToList();

            return mapPoints;
        }

        public async Task<List<PendingGrowerOrderDto>> GetPendingOrdersWithLocationsAsync()
        {
            // FIXED: Look for "Pending" status instead of "notreceived"
            var pendingOrders = await _context.GrowerOrders
                .Where(o => o.OrderStatus.ToLower() == "pending") // CHANGED FROM "notreceived" TO "pending"
                .OrderBy(o => o.PlaceDate)
                .ToListAsync();

            var growerEmails = pendingOrders.Select(o => o.GrowerEmail).Distinct().ToList();

            var growerLocations = await _context.GrowerLocations
                .Where(l => growerEmails.Contains(l.GrowerEmail))
                .ToListAsync();

            var result = pendingOrders.Select(order => new PendingGrowerOrderDto
            {
                GrowerOrderId = order.GrowerOrderId,
                GrowerEmail = order.GrowerEmail,
                SuperTeaQuantity = order.SuperTeaQuantity,
                GreenTeaQuantity = order.GreenTeaQuantity,
                PlaceDate = order.PlaceDate,
                TransportMethod = order.TransportMethod,
                PaymentMethod = order.PaymentMethod,
                Location = growerLocations
                    .Where(l => l.GrowerEmail == order.GrowerEmail)
                    .Select(l => new GrowerLocationDto
                    {
                        LocationId = l.LocationId,
                        GrowerEmail = l.GrowerEmail,
                        AddressLine1 = l.AddressLine1,
                        AddressLine2 = l.AddressLine2,
                        City = l.City,
                        PostalCode = l.PostalCode,
                        Latitude = l.Latitude,
                        Longitude = l.Longitude
                    })
                    .FirstOrDefault()
            }).ToList();

            return result;
        }
    }
}