using Microsoft.AspNetCore.Mvc;
using ProjectCarAPI.Model;
using ProjectCarAPI.Model.DTO;
using ProjectCarAPI.Services;

namespace ProjectCarAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingController : Controller
    {
        private readonly BookingService _bookingService;

        public BookingController(BookingService bookingService)
        {
            _bookingService = bookingService;
        }
        // POST: api/Booking/CreateBooking
        [HttpPost("CreateBooking")]
        public async Task<IActionResult> CreateBooking([FromBody] BookingRequestDTO request)
        {
            try
            {
                var booking = await _bookingService.CreateBookingAsync(request);
                return Ok(new GeneralResponse
                {
                    StatusCode = "200",
                    StatusDesc = "Success",
                    Data = booking
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new GeneralResponse
                {
                    StatusCode = "400",
                    StatusDesc = ex.Message
                });
            }
        }

        // GET: api/Booking/GetAllBookings
        [HttpGet("GetAllBookings")]
        public async Task<IActionResult> GetAllBookings()
        {
            try
            {
                var bookings = await _bookingService.GetAllBookingsAsync();
                return Ok(new GeneralResponse
                {
                    StatusCode = "200",
                    StatusDesc = "Success",
                    Data = bookings
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new GeneralResponse
                {
                    StatusCode = "400",
                    StatusDesc = ex.Message
                });
            }
        }

        // GET: api/Booking/GetBookingsByUser/5
        [HttpGet("GetBookingByUser/{userId}")]
        public async Task<IActionResult> GetBookingsByUser(int userId)
        {
            try
            {
                var bookings = await _bookingService.GetBookingsByUser(userId);
                return Ok(new GeneralResponse
                {
                    StatusCode = "200",
                    StatusDesc = "Success",
                    Data = bookings
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new GeneralResponse
                {
                    StatusCode = "400",
                    StatusDesc = ex.Message
                });
            }
        }

        // PUT: api/Booking/UpdateBookingStatus/5
        [HttpPut("UpdateBooking/{bookingId}")]
        public async Task<IActionResult> UpdateBookingStatus(int bookingId, [FromBody] string status)
        {
            try
            {
                var booking = await _bookingService.UpdateBooking(bookingId, status);
                return Ok(new GeneralResponse
                {
                    StatusCode = "200",
                    StatusDesc = "Success",
                    Data = booking
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new GeneralResponse
                {
                    StatusCode = "400",
                    StatusDesc = ex.Message
                });
            }
        }

        // DELETE: api/Booking/DeleteBooking/5
        [HttpDelete("DeleteBooking/{bookingId}")]
        public async Task<IActionResult> DeleteBooking(int bookingId)
        {
            try
            {
                bool deleted = await _bookingService.DeleteBookingAsync(bookingId);
                if (deleted)
                {
                    return Ok(new GeneralResponse
                    {
                        StatusCode = "200",
                        StatusDesc = "Booking deleted successfully"
                    });
                }
                return NotFound(new GeneralResponse
                {
                    StatusCode = "404",
                    StatusDesc = "Booking not found"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new GeneralResponse
                {
                    StatusCode = "400",
                    StatusDesc = ex.Message
                });
            }
        }
    }
}