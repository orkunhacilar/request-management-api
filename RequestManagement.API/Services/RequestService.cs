using Microsoft.EntityFrameworkCore;
using RequestManagement.API.Data;
using RequestManagement.API.DTOs;
using RequestManagement.API.Entities;
using RequestManagement.API.Enums;
using RequestManagement.API.Exceptions;
using RequestManagement.API.Filters;

namespace RequestManagement.API.Services;

public class RequestService : IRequestService
{
    private readonly AppDbContext _context;

    public RequestService(AppDbContext context)
    {
        _context = context;
    }

    // ── GET ALL (filtered + paged) ────────────────────────────────────────────
    public async Task<PagedResult<RequestResponseDto>> GetAllAsync(RequestFilterDto filter)
    {
        var query = _context.Requests.AsQueryable();

        if (filter.Status.HasValue)
            query = query.Where(r => r.Status == filter.Status.Value);

        if (filter.Priority.HasValue)
            query = query.Where(r => r.Priority == filter.Priority.Value);

        if (!string.IsNullOrWhiteSpace(filter.RequesterName))
            query = query.Where(r => r.RequesterName.Contains(filter.RequesterName));

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(r => r.CreatedAt)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return new PagedResult<RequestResponseDto>
        {
            Items      = items.Select(MapToDto),
            TotalCount = totalCount,
            PageNumber = filter.PageNumber,
            PageSize   = filter.PageSize
        };
    }

    // ── GET BY ID ─────────────────────────────────────────────────────────────
    public async Task<RequestResponseDto> GetByIdAsync(int id)
    {
        var request = await FindOrThrowAsync(id);
        return MapToDto(request);
    }

    // ── CREATE ────────────────────────────────────────────────────────────────
    public async Task<RequestResponseDto> CreateAsync(CreateRequestDto dto)
    {
        var request = new Request
        {
            Title         = dto.Title.Trim(),
            Description   = dto.Description?.Trim(),
            RequesterName = dto.RequesterName.Trim(),
            Priority      = dto.Priority,
            Status        = RequestStatus.Open,
            CreatedAt     = DateTime.UtcNow,
            UpdatedAt     = DateTime.UtcNow
        };

        _context.Requests.Add(request);
        await _context.SaveChangesAsync();

        return MapToDto(request);
    }

    // ── UPDATE STATUS ─────────────────────────────────────────────────────────
    public async Task<RequestResponseDto> UpdateStatusAsync(int id, UpdateStatusDto dto)
    {
        var request = await FindOrThrowAsync(id);

        ValidateStatusTransition(request.Status, dto.Status);

        request.Status = dto.Status;
        await _context.SaveChangesAsync();

        return MapToDto(request);
    }

    // ── DELETE ────────────────────────────────────────────────────────────────
    public async Task DeleteAsync(int id)
    {
        var request = await FindOrThrowAsync(id);
        _context.Requests.Remove(request);
        await _context.SaveChangesAsync();
    }

    // ── PRIVATE HELPERS ───────────────────────────────────────────────────────

    private async Task<Request> FindOrThrowAsync(int id)
    {
        var request = await _context.Requests.FindAsync(id);
        if (request is null)
            throw new KeyNotFoundException($"Request with Id={id} was not found.");
        return request;
    }

    private static void ValidateStatusTransition(RequestStatus current, RequestStatus next)
    {
        // Completed → Open transition is forbidden
        if (current == RequestStatus.Completed && next == RequestStatus.Open)
            throw new BusinessRuleException(
                "A completed request cannot be moved back to Open status.");

        // Cancelled → Completed transition is forbidden
        if (current == RequestStatus.Cancelled && next == RequestStatus.Completed)
            throw new BusinessRuleException(
                "A cancelled request cannot be marked as Completed.");
    }

    private static RequestResponseDto MapToDto(Request r) => new()
    {
        Id            = r.Id,
        Title         = r.Title,
        Description   = r.Description,
        RequesterName = r.RequesterName,
        Priority      = r.Priority,
        Status        = r.Status,
        CreatedAt     = r.CreatedAt,
        UpdatedAt     = r.UpdatedAt
    };
}
