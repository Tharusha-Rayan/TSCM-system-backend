using Microsoft.EntityFrameworkCore;
using paymentManager.Data;
using TfactoryMng.DTOs;
using TfactoryMng.Model;

namespace TfactoryMng.Services
{
    public class RouteService : IRouteService
    {
        private readonly ApplicationDbContext _context;

        public RouteService(ApplicationDbContext context)
        {
            _context = context;
        }

        // --- GetAllRoutesAsync and GetRouteByIdAsync are mostly okay, but should not include GrowerLocations ---
        public async Task<IEnumerable<RtList>> GetAllRoutesAsync()
        {
            return await _context.RtLists.AsNoTracking().ToListAsync();
        }

        public async Task<RtList?> GetRouteByIdAsync(int id)
        {
            return await _context.RtLists.AsNoTracking().FirstOrDefaultAsync(r => r.rId == id);
        }

        public async Task<RtList> CreateRouteAsync(CreateUpdateRouteDto routeDto)
        {
            if (await _context.RtLists.AnyAsync(r => r.rName == routeDto.rName))
            {
                throw new InvalidOperationException($"Route '{routeDto.rName}' already exists");
            }

            // === FIX: Map the new DTO structure to the new RtList model structure ===
            var route = new RtList
            {
                rName = routeDto.rName,
                Distance = routeDto.Distance,
                CollectorId = routeDto.CollectorId,

                StartLocationAddress = routeDto.StartLocation.Address,
                StartLocationLatitude = routeDto.StartLocation.Latitude,
                StartLocationLongitude = routeDto.StartLocation.Longitude,

                EndLocationAddress = routeDto.EndLocation.Address,
                EndLocationLatitude = routeDto.EndLocation.Latitude,
                EndLocationLongitude = routeDto.EndLocation.Longitude
            };

            _context.RtLists.Add(route);
            await _context.SaveChangesAsync();
            return route;
        }

        public async Task<RtList?> UpdateRouteAsync(int id, CreateUpdateRouteDto routeDto)
        {
            var existingRoute = await _context.RtLists.FirstOrDefaultAsync(r => r.rId == id);
            if (existingRoute == null)
            {
                return null;
            }

            // === FIX: Update mapping for the new structure ===
            existingRoute.rName = routeDto.rName;
            existingRoute.Distance = routeDto.Distance;
            existingRoute.CollectorId = routeDto.CollectorId;

            existingRoute.StartLocationAddress = routeDto.StartLocation.Address;
            existingRoute.StartLocationLatitude = routeDto.StartLocation.Latitude;
            existingRoute.StartLocationLongitude = routeDto.StartLocation.Longitude;

            existingRoute.EndLocationAddress = routeDto.EndLocation.Address;
            existingRoute.EndLocationLatitude = routeDto.EndLocation.Latitude;
            existingRoute.EndLocationLongitude = routeDto.EndLocation.Longitude;

            await _context.SaveChangesAsync();
            return existingRoute;
        }

        public async Task<bool> DeleteRouteAsync(int id)
        {
            var route = await _context.RtLists.FindAsync(id);
            if (route == null) return false;
            _context.RtLists.Remove(route);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}