using Microsoft.AspNetCore.Mvc;
using RequestManagement.API.DTOs;
using RequestManagement.API.Filters;
using RequestManagement.API.Services;

namespace RequestManagement.API.Controllers;

/// <summary>
/// Controller for request management operations.
/// </summary>
[ApiController]
[Route("api/requests")]
[Produces("application/json")]
public class RequestsController : ControllerBase
{
    // EN: Holds a reference to the service layer. Declared as interface to support
    //     dependency injection and allow mock substitution in unit tests.
    // TR: Servis katmanına referans tutar. Interface olarak tanımlanması, dependency injection
    //     ve unit testlerde sahte implementasyon kullanımını mümkün kılar.
    private readonly IRequestService _service;

    // EN: ASP.NET Core automatically injects the registered IRequestService implementation
    //     (RequestService) via constructor injection when handling an HTTP request.
    // TR: ASP.NET Core, bir HTTP isteği geldiğinde kayıtlı IRequestService implementasyonunu
    //     (RequestService) constructor injection yoluyla otomatik olarak atar.
    public RequestsController(IRequestService service)
    {
        _service = service;
    }

    /// <summary>Creates a new request.</summary>
    /// <param name="dto">Request details</param>
    /// <returns>The created request</returns>
    [HttpPost]
    [ProducesResponseType(typeof(RequestResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateRequestDto dto)
    {
        var result = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>
    /// Returns a filtered and paginated list of requests.
    /// </summary>
    /// <param name="filter">
    /// Optional filters: status, priority, requesterName.
    /// Pagination: pageNumber (default: 1), pageSize (default: 10, max: 100).
    /// </param>
    /// <returns>Paginated request list</returns>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<RequestResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] RequestFilterDto filter)
    {
        var result = await _service.GetAllAsync(filter);
        return Ok(result);
    }

    /// <summary>Returns the request with the specified ID.</summary>
    /// <param name="id">Request ID</param>
    /// <returns>Request detail</returns>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(RequestResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);
        return Ok(result);
    }

    /// <summary>
    /// Updates the status of a request.
    /// </summary>
    /// <remarks>
    /// Business rules:
    /// - Completed → Open transition is not allowed.
    /// - Cancelled → Completed transition is not allowed.
    /// </remarks>
    /// <param name="id">Request ID</param>
    /// <param name="dto">New status</param>
    /// <returns>Updated request</returns>
    [HttpPut("{id:int}/status")]
    [ProducesResponseType(typeof(RequestResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateStatusDto dto)
    {
        var result = await _service.UpdateStatusAsync(id, dto);
        return Ok(result);
    }

    /// <summary>Deletes the request with the specified ID.</summary>
    /// <param name="id">Request ID</param>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
}
