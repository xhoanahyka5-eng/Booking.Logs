using Booking.Logs.Application.Abstractions.Persistence;
using Booking.Logs.Domain.Entities;
using Booking.Logs.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Booking.Logs.Infrastructure.Persistence;

public class LogEntryRepository : ILogEntryRepository
{
    private readonly LogsDbContext _dbContext;

    public LogEntryRepository(LogsDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<bool> ExistsByExternalIdAsync(string externalId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.LogEntries
            .AsNoTracking()
            .AnyAsync(x => x.ExternalId == externalId, cancellationToken);
    }

    public async Task AddAsync(LogEntry logEntry, CancellationToken cancellationToken = default)
    {
        _dbContext.LogEntries.Add(logEntry);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<(IReadOnlyList<LogEntry> Items, int TotalCount)> GetPagedAsync(
        int pageNumber,
        int pageSize,
        string? level = null,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.LogEntries.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(level))
        {
            query = query.Where(x => x.Level == level);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(x => x.CreatedAtUtc)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<IReadOnlyList<LogEntry>> GetErrorsAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.LogEntries
            .AsNoTracking()
            .Where(x => x.Level == "Error")
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }
}