using ExampleRental.Exceptions;
using ExampleRental.Model;
using Microsoft.AspNetCore.Mvc;

namespace ExampleRental.Controllers;

[ApiController]
[Route("[controller]")]
public class BookingController : ControllerBase
{
    private readonly ILogger<BookingController> _logger;
    private readonly BookingService _bookingService;

    public BookingController(BookingService bookingService)
    {
        _bookingService = bookingService;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Booking>> GetBooking(int id)
    {
        var booking = await _bookingService.LoadBooking(id);
        if (booking == null)
        {
            return NotFound("Booking not found.");
        }
        return Ok(booking);
    }

    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<Booking>>> SearchBookings([FromQuery] string person)
    {
        var bookings = await _bookingService.LoadBookings(person);
        return Ok(bookings);
    }

    [HttpPost]
    public async Task<ActionResult<Booking>> CreateBooking([FromBody] Booking booking)
    {
        await _bookingService.CreateBooking(booking);
        return CreatedAtAction(nameof(GetBooking), new { id = booking.Id }, booking);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateBooking(int id, [FromBody] Booking booking)
    {
        if (id != booking.Id)
        {
            return BadRequest("Id in path and body do not match.");
        }

        try
        {
            await _bookingService.UpdateBooking(booking);
            return NoContent();
        }
        catch (EntityNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (Exception)
        {
            return BadRequest();
        }
    }
}