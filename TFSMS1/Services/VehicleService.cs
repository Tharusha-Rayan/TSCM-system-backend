using Microsoft.EntityFrameworkCore;
using paymentManager.Data;
using TfactoryMng.DTOs;
using TfactoryMng.Model;

namespace TfactoryMng.Services
{
    public class VehicleService : IVehicleService
    {
        private readonly ApplicationDbContext _context;

        public VehicleService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<VehicleResponseDto> CreateAsync(CreateUpdateVehicleDto dto)
        {
            if (!await _context.Collectors.AnyAsync(c => c.CollectorId == dto.CollectorId))
            {
                throw new KeyNotFoundException($"Collector with ID {dto.CollectorId} not found.");
            }

            if (await _context.Vehicles.AnyAsync(v => v.LicensePlate == dto.LicensePlate))
            {
                throw new InvalidOperationException($"A vehicle with license plate '{dto.LicensePlate}' already exists.");
            }

            if (await _context.Vehicles.AnyAsync(v => v.CollectorId == dto.CollectorId))
            {
                throw new InvalidOperationException($"Collector with ID {dto.CollectorId} already has a vehicle assigned.");
            }

            var vehicle = new Vehicle
            {
                CollectorId = dto.CollectorId,
                LicensePlate = dto.LicensePlate,
                Volume = (decimal)dto.Volume,
                Model = dto.Model,
                IsClean = dto.IsClean,
                HasGoodTires = dto.HasGoodTires,
                HasVentilation = dto.HasVentilation,
                IsPestFree = dto.IsPestFree,
                HasValidDocs = dto.HasValidDocs,
                HasFireExtinguisher = dto.HasFireExtinguisher,
            };

            _context.Vehicles.Add(vehicle);
            await _context.SaveChangesAsync();

            await _context.Entry(vehicle).Reference(v => v.Collector).LoadAsync();
            return MapToDto(vehicle);
        }

        public async Task<VehicleResponseDto?> UpdateAsync(int id, CreateUpdateVehicleDto dto)
        {
            var vehicle = await _context.Vehicles.Include(v => v.Collector).FirstOrDefaultAsync(v => v.VehicleId == id);
            if (vehicle == null)
            {
                return null;
            }

            if (vehicle.CollectorId != dto.CollectorId && !await _context.Collectors.AnyAsync(c => c.CollectorId == dto.CollectorId))
            {
                throw new KeyNotFoundException($"Collector with ID {dto.CollectorId} not found.");
            }
            if (vehicle.LicensePlate != dto.LicensePlate && await _context.Vehicles.AnyAsync(v => v.LicensePlate == dto.LicensePlate && v.VehicleId != id))
            {
                throw new InvalidOperationException($"Another vehicle with license plate '{dto.LicensePlate}' already exists.");
            }
            if (vehicle.CollectorId != dto.CollectorId && await _context.Vehicles.AnyAsync(v => v.CollectorId == dto.CollectorId && v.VehicleId != id))
            {
                throw new InvalidOperationException($"Collector with ID {dto.CollectorId} already has another vehicle assigned.");
            }

            vehicle.CollectorId = dto.CollectorId;
            vehicle.LicensePlate = dto.LicensePlate;
            vehicle.Volume = (decimal)dto.Volume;
            vehicle.Model = dto.Model;
            vehicle.IsClean = dto.IsClean;
            vehicle.HasGoodTires = dto.HasGoodTires;
            vehicle.HasVentilation = dto.HasVentilation;
            vehicle.IsPestFree = dto.IsPestFree;
            vehicle.HasValidDocs = dto.HasValidDocs;
            vehicle.HasFireExtinguisher = dto.HasFireExtinguisher;

            await _context.SaveChangesAsync();

            await _context.Entry(vehicle).Reference(v => v.Collector).LoadAsync();
            return MapToDto(vehicle);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var vehicle = await _context.Vehicles.FindAsync(id);
            if (vehicle == null)
            {
                return false;
            }

            _context.Vehicles.Remove(vehicle);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<VehicleResponseDto>> GetAllAsync()
        {
            return await _context.Vehicles
                .Include(v => v.Collector)
                .Select(v => MapToDto(v))
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<VehicleResponseDto?> GetByIdAsync(int id)
        {
            var vehicle = await _context.Vehicles
                .Include(v => v.Collector)
                .AsNoTracking()
                .FirstOrDefaultAsync(v => v.VehicleId == id);

            return vehicle == null ? null : MapToDto(vehicle);
        }

        private static VehicleResponseDto MapToDto(Vehicle vehicle)
        {
            return new VehicleResponseDto
            {
                VehicleId = vehicle.VehicleId,
                LicensePlate = vehicle.LicensePlate,
                Model = vehicle.Model,
                Volume = (double)vehicle.Volume,
                CollectorId = vehicle.CollectorId,
                CollectorName = vehicle.Collector?.Name,
                IsClean = vehicle.IsClean,
                HasGoodTires = vehicle.HasGoodTires,
                HasVentilation = vehicle.HasVentilation,
                IsPestFree = vehicle.IsPestFree,
                HasValidDocs = vehicle.HasValidDocs,
                HasFireExtinguisher = vehicle.HasFireExtinguisher
            };
        }
    }
}