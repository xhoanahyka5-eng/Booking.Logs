using Booking.Logs.Application.Abstractions.Persistence;
using Microsoft.AspNetCore.Mvc;

namespace Booking.Logs.Api.Controllers;

[ApiController]
[Route("api/booking-events")]
public class BookingEventsController : ControllerBase
{
    private readonly IBookingEventRepository _repository;

    public BookingEventsController(IBookingEventRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> GetEvents(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? eventType = null,
        CancellationToken cancellationToken = default)
    {
        pageNumber = pageNumber < 1 ? 1 : pageNumber;
        pageSize = pageSize < 1 ? 20 : pageSize > 100 ? 100 : pageSize;

        var (items, totalCount) = await _repository.GetPagedAsync(
            pageNumber,
            pageSize,
            eventType,
            cancellationToken);

        return Ok(new
        {
            pageNumber,
            pageSize,
            totalCount,
            items
        });
    }
}