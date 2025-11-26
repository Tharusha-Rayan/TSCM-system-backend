// Controllers/GrowerController.cs
using Microsoft.AspNetCore.Mvc;
using TfactoryMng.Services;
using TfactoryMng.DTOs;

namespace TfactoryMng.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GrowerController : ControllerBase
    {
        private readonly IGrowerService _growerService;

        public GrowerController(IGrowerService growerService)
        {
            _growerService = growerService;
        }

        [HttpGet("pending-locations")]
        public async Task<ActionResult<List<GrowerMapPointDto>>> GetPendingGrowerLocations()
        {
            try
            {
                var locations = await _growerService.GetPendingGrowerLocationsAsync();
                return Ok(locations);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while fetching grower locations.", error = ex.Message });
            }
        }

        [HttpGet("pending-orders")]
        public async Task<ActionResult<List<PendingGrowerOrderDto>>> GetPendingOrdersWithLocations()
        {
            try
            {
                var orders = await _growerService.GetPendingOrdersWithLocationsAsync();
                return Ok(orders);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while fetching pending orders.", error = ex.Message });
            }
        }
    }
}