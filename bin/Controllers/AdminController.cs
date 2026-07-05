using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RailwayReservationSystem.DTO;
using RailwayReservationSystem.Interfaces;

namespace RailwayReservationSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] 
    public class AdminController : ControllerBase
    {
        private readonly ITrainService _trainService;

        public AdminController(ITrainService trainService)
        {
            _trainService = trainService;
        }

        [HttpPost("train")]
        public async Task<IActionResult> AddTrain([FromBody] TrainDTO trainDto)
        {
            try
            {
                var newTrain = await _trainService.AddTrainAsync(trainDto);
                return CreatedAtAction(nameof(AddTrain), new { id = newTrain.TrainId }, newTrain);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
        }

        [HttpPut("train/{id}")]
        public async Task<IActionResult> UpdateTrain(int id, [FromBody] TrainDTO trainDto)
        {
            try
            {
                var updatedTrain = await _trainService.UpdateTrainAsync(id, trainDto);
                return Ok(updatedTrain);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
        }
    }
}
