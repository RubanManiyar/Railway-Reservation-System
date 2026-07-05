using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RailwayReservationSystem.Interfaces;

namespace RailwayReservationSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] 
    public class TrainController : ControllerBase
    {
        private readonly ITrainService _trainService;

        public TrainController(ITrainService trainService)
        {
            _trainService = trainService;
        }

        [HttpGet("all")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAllTrains()
        {
            try
            {
                var trains = await _trainService.GetAllTrainsAsync();
                return Ok(trains);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetTrainDetails(int id)
        {
            try
            {
                var train = await _trainService.GetTrainDetailsAsync(id);
                if (train == null)
                    return NotFound(new { Message = "Train not found" });

                return Ok(train);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
        }

        [HttpGet("search")]
        [AllowAnonymous]
        public async Task<IActionResult> SearchTrains([FromQuery] string source, [FromQuery] string destination)
        {
            try
            {
                var trains = await _trainService.SearchTrainsAsync(source, destination);
                return Ok(trains);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
        }

        [HttpGet("{id}/fare")]
        [AllowAnonymous]
        public async Task<IActionResult> GetTicketFare(int id)
        {
            try
            {
                var fare = await _trainService.GetTicketFareAsync(id);
                return Ok(new { TrainId = id, Fare = fare });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
        }
    }
}
