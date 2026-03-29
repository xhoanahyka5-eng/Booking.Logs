using Booking.Logs.Application.Abstractions.Persistence;
using Microsoft.AspNetCore.Mvc;

namespace Booking.Logs.Api.Controllers;

[ApiController]
[Route("api/logs")]
public class LogsController : ControllerBase
{
    private readonly ILogEntryRepository _repository;

    public LogsController(ILogEntryRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> GetLogs(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? level = null,
        CancellationToken cancellationToken = default)
    {
        pageNumber = pageNumber < 1 ? 1 : pageNumber;
        pageSize = pageSize < 1 ? 20 : pageSize > 100 ? 100 : pageSize;

        var (items, totalCount) = await _repository.GetPagedAsync(
            pageNumber,
            pageSize,
            level,
            cancellationToken);

        return Ok(new
        {
            pageNumber,
            pageSize,
            totalCount,
            items
        });
    }

    [HttpGet("errors")]
    public async Task<IActionResult> GetErrors(CancellationToken cancellationToken)
    {
        var items = await _repository.GetErrorsAsync(cancellationToken);
        return Ok(items);
    }
}