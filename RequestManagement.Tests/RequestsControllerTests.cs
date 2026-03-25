using Microsoft.AspNetCore.Mvc;
using Moq;
using RequestManagement.API.Controllers;
using RequestManagement.API.DTOs;
using RequestManagement.API.Enums;
using RequestManagement.API.Exceptions;
using RequestManagement.API.Filters;
using RequestManagement.API.Services;
using Xunit;

namespace RequestManagement.Tests;

/// <summary>
/// Controller tests using Moq to mock IRequestService.
/// Verifies correct HTTP status codes and response shapes — not business logic.
/// </summary>
public class RequestsControllerTests
{
    // ── Helpers ───────────────────────────────────────────────────────────────

    private static (RequestsController controller, Mock<IRequestService> mock) Build()
    {
        var mock       = new Mock<IRequestService>();
        var controller = new RequestsController(mock.Object);
        return (controller, mock);
    }

    private static RequestResponseDto MakeResponse(int id = 1) => new()
    {
        Id            = id,
        Title         = "Test Request",
        Description   = "Test description",
        RequesterName = "Test User",
        Priority      = Priority.Medium,
        Status        = RequestStatus.Open,
        CreatedAt     = DateTime.UtcNow,
        UpdatedAt     = DateTime.UtcNow
    };

    // ── POST /api/requests ────────────────────────────────────────────────────

    [Fact]
    public async Task Create_Should_Return_201_With_Created_Request()
    {
        var (controller, mock) = Build();
        var dto      = new CreateRequestDto { Title = "T", RequesterName = "R", Priority = Priority.Low };
        var response = MakeResponse();

        mock.Setup(s => s.CreateAsync(dto)).ReturnsAsync(response);

        var result = await controller.Create(dto) as CreatedAtActionResult;

        Assert.NotNull(result);
        Assert.Equal(201, result!.StatusCode);
        Assert.Equal(response, result.Value);
    }

    [Fact]
    public async Task Create_Should_Point_Location_To_GetById()
    {
        var (controller, mock) = Build();
        var dto      = new CreateRequestDto { Title = "T", RequesterName = "R", Priority = Priority.Low };
        var response = MakeResponse(id: 42);

        mock.Setup(s => s.CreateAsync(dto)).ReturnsAsync(response);

        var result = await controller.Create(dto) as CreatedAtActionResult;

        Assert.Equal(nameof(controller.GetById), result!.ActionName);
        Assert.Equal(42, ((dynamic)result.RouteValues!)["id"]);
    }

    // ── GET /api/requests ─────────────────────────────────────────────────────

    [Fact]
    public async Task GetAll_Should_Return_200_With_PagedResult()
    {
        var (controller, mock) = Build();
        var paged = new PagedResult<RequestResponseDto>
        {
            Items      = [MakeResponse()],
            TotalCount = 1,
            PageNumber = 1,
            PageSize   = 10
        };

        mock.Setup(s => s.GetAllAsync(It.IsAny<RequestFilterDto>())).ReturnsAsync(paged);

        var result = await controller.GetAll(new RequestFilterDto()) as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result!.StatusCode);
        Assert.Equal(paged, result.Value);
    }

    // ── GET /api/requests/{id} ────────────────────────────────────────────────

    [Fact]
    public async Task GetById_Should_Return_200_When_Found()
    {
        var (controller, mock) = Build();
        var response = MakeResponse(id: 5);

        mock.Setup(s => s.GetByIdAsync(5)).ReturnsAsync(response);

        var result = await controller.GetById(5) as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result!.StatusCode);
        Assert.Equal(response, result.Value);
    }

    [Fact]
    public async Task GetById_Should_Propagate_KeyNotFoundException_When_Not_Found()
    {
        var (controller, mock) = Build();

        mock.Setup(s => s.GetByIdAsync(999))
            .ThrowsAsync(new KeyNotFoundException("Not found"));

        // Exception is caught by ExceptionHandlingMiddleware in the real pipeline.
        // Here we verify the service exception propagates correctly from the controller.
        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => controller.GetById(999));
    }

    // ── PUT /api/requests/{id}/status ─────────────────────────────────────────

    [Fact]
    public async Task UpdateStatus_Should_Return_200_With_Updated_Request()
    {
        var (controller, mock) = Build();
        var dto      = new UpdateStatusDto { Status = RequestStatus.InProgress };
        var response = MakeResponse();
        response.Status = RequestStatus.InProgress;

        mock.Setup(s => s.UpdateStatusAsync(1, dto)).ReturnsAsync(response);

        var result = await controller.UpdateStatus(1, dto) as OkObjectResult;

        Assert.NotNull(result);
        Assert.Equal(200, result!.StatusCode);
        Assert.Equal(RequestStatus.InProgress, ((RequestResponseDto)result.Value!).Status);
    }

    [Fact]
    public async Task UpdateStatus_Should_Propagate_BusinessRuleException()
    {
        var (controller, mock) = Build();
        var dto = new UpdateStatusDto { Status = RequestStatus.Open };

        mock.Setup(s => s.UpdateStatusAsync(1, dto))
            .ThrowsAsync(new BusinessRuleException("Completed → Open not allowed."));

        await Assert.ThrowsAsync<BusinessRuleException>(
            () => controller.UpdateStatus(1, dto));
    }

    [Fact]
    public async Task UpdateStatus_Should_Propagate_KeyNotFoundException_When_Not_Found()
    {
        var (controller, mock) = Build();
        var dto = new UpdateStatusDto { Status = RequestStatus.InProgress };

        mock.Setup(s => s.UpdateStatusAsync(999, It.IsAny<UpdateStatusDto>()))
            .ThrowsAsync(new KeyNotFoundException("Not found"));

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => controller.UpdateStatus(999, dto));
    }

    // ── DELETE /api/requests/{id} ─────────────────────────────────────────────

    [Fact]
    public async Task Delete_Should_Return_204_No_Content()
    {
        var (controller, mock) = Build();

        mock.Setup(s => s.DeleteAsync(1)).Returns(Task.CompletedTask);

        var result = await controller.Delete(1) as NoContentResult;

        Assert.NotNull(result);
        Assert.Equal(204, result!.StatusCode);
    }

    [Fact]
    public async Task Delete_Should_Propagate_KeyNotFoundException_When_Not_Found()
    {
        var (controller, mock) = Build();

        mock.Setup(s => s.DeleteAsync(999))
            .ThrowsAsync(new KeyNotFoundException("Not found"));

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => controller.Delete(999));
    }
}
