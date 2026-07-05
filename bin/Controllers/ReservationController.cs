using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RailwayReservationSystem.DTO;
using RailwayReservationSystem.Interfaces;

namespace RailwayReservationSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] 
    public class ReservationController : ControllerBase
    {
        private readonly IReservationService _reservationService;

        public ReservationController(IReservationService reservationService)
        {
            _reservationService = reservationService;
        }

        [HttpPost("book")]
        public async Task<IActionResult> BookTicket([FromBody] ReservationDTO reservationDto)
        {
            try
            {
                var reservation = await _reservationService.BookTicketAsync(reservationDto);
                return CreatedAtAction(nameof(GetReservationByPnr), new { pnr = reservation.PNR }, reservation);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
        }

        [HttpDelete("cancel/{id}")]
        public async Task<IActionResult> CancelTicket(int id)
        {
            try
            {
                var result = await _reservationService.CancelTicketAsync(id);
                return Ok(new { Message = "Ticket cancelled successfully", Success = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
        }

        [HttpGet("pnr/{pnr}")]
        [AllowAnonymous] 
        public async Task<IActionResult> GetReservationByPnr(string pnr)
        {
            try
            {
                var reservation = await _reservationService.GetReservationByPnrAsync(pnr);
                if (reservation == null)
                    return NotFound(new { Message = "Reservation not found" });

                return Ok(reservation);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
        }

        [HttpGet("availability")]
        [AllowAnonymous]
        public async Task<IActionResult> CheckSeatAvailability([FromQuery] int trainId, [FromQuery] DateTime journeyDate)
        {
            try
            {
                var isAvailable = await _reservationService.CheckSeatAvailabilityAsync(trainId, journeyDate);
                return Ok(new { TrainId = trainId, JourneyDate = journeyDate, IsAvailable = isAvailable });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
        }
    }
}
