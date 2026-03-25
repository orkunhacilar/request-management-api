using System.ComponentModel.DataAnnotations;
using RequestManagement.API.Enums;

namespace RequestManagement.API.Filters;

public class RequestFilterDto
{
    /// <summary>Filter by status: Open, InProgress, Completed, Cancelled</summary>
    public RequestStatus? Status { get; set; }

    /// <summary>Filter by priority: Low, Medium, High</summary>
    public Priority? Priority { get; set; }

    /// <summary>Filter by requester name (partial match)</summary>
    public string? RequesterName { get; set; }

    /// <summary>Page number (starts at 1)</summary>
    [Range(1, int.MaxValue, ErrorMessage = "PageNumber must be at least 1.")]
    public int PageNumber { get; set; } = 1;

    /// <summary>Number of records per page (1-100)</summary>
    [Range(1, 100, ErrorMessage = "PageSize must be between 1 and 100.")]
    public int PageSize { get; set; } = 10;
}
