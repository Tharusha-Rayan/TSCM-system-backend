using Microsoft.AspNetCore.Mvc;
using TfactoryMng.DTOs;
using TfactoryMng.Services;

namespace TfactoryMng.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VehiclesController : ControllerBase
    {
        private readonly IVehicleService _vehicleService;

        public VehiclesController(IVehicleService vehicleService)
        {
            _vehicleService = vehicleService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<VehicleResponseDto>>> GetAllVehicles()
        {
            var vehicles = await _vehicleService.GetAllAsync();
            return Ok(vehicles);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<VehicleResponseDto>> GetVehicleById(int id)
        {
            var vehicle = await _vehicleService.GetByIdAsync(id);
            if (vehicle == null)
            {
                return NotFound();
            }
            return Ok(vehicle);
        }

        [HttpPost]
        public async Task<ActionResult<VehicleResponseDto>> CreateVehicle(CreateUpdateVehicleDto createDto)
        {
            try
            {
                var newVehicle = await _vehicleService.CreateAsync(createDto);
                return CreatedAtAction(nameof(GetVehicleById), new { id = newVehicle.VehicleId }, newVehicle);
            }
            catch (Exception ex)
            {
                // --- CORRECTED ---
                // Wrap the error message in a JSON object
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateVehicle(int id, CreateUpdateVehicleDto updateDto)
        {
            try
            {
                var updatedVehicle = await _vehicleService.UpdateAsync(id, updateDto);
                if (updatedVehicle == null)
                {
                    return NotFound();
                }
                return NoContent(); // On successful PUT, it's common to return 204 NoContent
            }
            catch (Exception ex)
            {
                // --- CORRECTED ---
                // Also apply the same fix here for consistency
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteVehicle(int id)
        {
            var success = await _vehicleService.DeleteAsync(id);
            if (!success)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}