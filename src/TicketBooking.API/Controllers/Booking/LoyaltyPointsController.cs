using Azure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TicketBooking.API.Common;
using TicketBooking.Application.Booking.LoyaltyPoints;
using TicketBooking.Application.Booking.LoyaltyPoints.DTOs;
using TicketBooking.Application.Booking.LoyaltyPoints.Interfaces;

namespace TicketBooking.API.Controllers.Booking
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoyaltyPointsController : ControllerBase
    {
        private readonly ILoyaltyPointService _loyaltyPointService;
        private readonly ILogger<LoyaltyPointsController> _logger;

        public LoyaltyPointsController(ILoyaltyPointService loyaltyPointService, ILogger<LoyaltyPointsController> logger)
        {
            _loyaltyPointService = loyaltyPointService;
            _logger = logger;
        }

        // =============================
        // CREATE Loyalty Points
        // POST: api/LoyaltyPoints
        // =============================
        [HttpPost]
        public async Task<IActionResult> SaveLoyaltyPoints([FromBody] AddLoyaltyPointsRequest request)
        {
            _logger.LogInformation($"Saving Loyalty Points with ticketId {request.TicketId}");

            // Call service to add loyalty points
            var result = await _loyaltyPointService.AddLoyaltyPointsRequestAsync(request);

            var apiResponse = ApiResponse<Guid>.Ok(
                data: response.Guid,
                message: response.Message,
                   traceId: HttpContext.TraceIdentifier
);

            // Return standardized API response
            return Ok(apiResponse);
        }

        // =============================
        // UPDATE Loyalty Points
        // PUT: api/LoyaltyPoints/{id}
        // =============================
        [HttpPut("{id:long}")]
        public async Task<IActionResult> UpdateLoyaltyPoints([FromRoute] long id, [FromBody] UpdateLoyaltyPointsRequest request)
        {
            // Validation Check , point >= 0
            // Move to Service 
            if (request.Points < 0)
                return BadRequest("Loyalty Points must be greater than or equal to 0");

            _logger.LogInformation($"Updating Loyalty Points with Id {id}");

            var result = await _loyaltyPointService.UpdateLoyaltyPointsAsync(id, request);
            return Ok(result);

        }


        // =============================
        // GET ALL Loyalty Points
        // GET: api/LoyaltyPoints
        // =============================
        [HttpGet]
        public async Task<IActionResult> GetLoyaltyPoints()
        {
            _logger.LogInformation("Get All LoyaltyPoints");

            // call to service 
            var result = await _loyaltyPointService.GetAllAsync();

            var apiResponse = ApiResponse<LoyaltyPointsResponse>.Ok(
    data: result,
    message:"",
    traceId: HttpContext.TraceIdentifier
);

            return Ok(result);
        }

        // =============================
        // DELETE Loyalty Points
        // DELETE: api/LoyaltyPoints/{id}
        // =============================
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLoyaltyPoints([FromRoute] long id)
        {
            _logger.LogInformation($"Deleting Loyalty Point with Id {id}");

            await _loyaltyPointService.DeleteAsync(id);

            return Ok(new { Message = $"Loyalty points with id {id} deleted successfully" });
        }
    }
}
