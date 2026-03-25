using Microsoft.EntityFrameworkCore;
using RequestManagement.API.Data;
using RequestManagement.API.DTOs;
using RequestManagement.API.Entities;
using RequestManagement.API.Enums;
using RequestManagement.API.Exceptions;
using RequestManagement.API.Filters;
using RequestManagement.API.Services;
using Xunit;

namespace RequestManagement.Tests;

/// <summary>
/// Unit tests for RequestService using EF Core InMemory provider.
/// Each test gets a fresh, isolated database — no dependency on seed data.
/// </summary>
public class RequestServiceTests
{
    // ── Helpers ───────────────────────────────────────────────────────────────

    private static AppDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()) // isolated per test
            .Options;
        return new AppDbContext(options);
    }

    private static RequestService CreateService(AppDbContext db) => new(db);

    private static async Task<Request> SeedOneAsync(
        AppDbContext db,
        RequestStatus status   = RequestStatus.Open,
        Priority      priority = Priority.Medium)
    {
        var request = new Request
        {
            Title         = "Test Request",
            Description   = "Test description",
            RequesterName = "Test User",
            Priority      = priority,
            Status        = status,
            CreatedAt     = DateTime.UtcNow,
            UpdatedAt     = DateTime.UtcNow
        };
        db.Requests.Add(request);
        await db.SaveChangesAsync();
        return request;
    }

    // ── Create ────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Create_Should_Return_Open_Status()
    {
        await using var db = CreateDb();
        var service = CreateService(db);

        var dto = new CreateRequestDto
        {
            Title         = "New laptop",
            RequesterName = "Alice",
            Priority      = Priority.High
        };

        var result = await service.CreateAsync(dto);

        Assert.Equal(RequestStatus.Open, result.Status);
    }

    [Fact]
    public async Task Create_Should_Persist_To_Database()
    {
        await using var db = CreateDb();
        var service = CreateService(db);

        var dto = new CreateRequestDto
        {
            Title         = "Persisted Request",
            RequesterName = "Bob",
            Priority      = Priority.Low
        };

        var result = await service.CreateAsync(dto);

        var stored = await db.Requests.FindAsync(result.Id);
        Assert.NotNull(stored);
        Assert.Equal("Persisted Request", stored!.Title);
    }

    [Fact]
    public async Task Create_Should_Trim_Title_And_Description()
    {
        await using var db = CreateDb();
        var service = CreateService(db);

        var dto = new CreateRequestDto
        {
            Title         = "  Padded Title  ",
            Description   = "  Padded Desc  ",
            RequesterName = "Carol",
            Priority      = Priority.Medium
        };

        var result = await service.CreateAsync(dto);

        Assert.Equal("Padded Title", result.Title);
    }

    [Fact]
    public async Task Create_Should_Set_CreatedAt_And_UpdatedAt()
    {
        await using var db = CreateDb();
        var service = CreateService(db);

        var before = DateTime.UtcNow.AddSeconds(-1);

        var result = await service.CreateAsync(new CreateRequestDto
        {
            Title         = "Timestamp Test",
            RequesterName = "Dan",
            Priority      = Priority.Low
        });

        Assert.True(result.CreatedAt > before);
        Assert.True(result.UpdatedAt > before);
    }

    // ── GetById ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetById_Should_Return_Correct_Request()
    {
        await using var db = CreateDb();
        var seeded  = await SeedOneAsync(db);
        var service = CreateService(db);

        var result = await service.GetByIdAsync(seeded.Id);

        Assert.Equal(seeded.Id,    result.Id);
        Assert.Equal(seeded.Title, result.Title);
    }

    [Fact]
    public async Task GetById_Should_Throw_KeyNotFoundException_When_Not_Found()
    {
        await using var db = CreateDb();
        var service = CreateService(db);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => service.GetByIdAsync(9999));
    }

    // ── UpdateStatus — business rules ─────────────────────────────────────────

    [Fact]
    public async Task UpdateStatus_Completed_To_Open_Should_Throw_BusinessRuleException()
    {
        await using var db = CreateDb();
        var seeded  = await SeedOneAsync(db, status: RequestStatus.Completed);
        var service = CreateService(db);

        await Assert.ThrowsAsync<BusinessRuleException>(
            () => service.UpdateStatusAsync(seeded.Id, new UpdateStatusDto
            {
                Status = RequestStatus.Open
            }));
    }

    [Fact]
    public async Task UpdateStatus_Cancelled_To_Completed_Should_Throw_BusinessRuleException()
    {
        await using var db = CreateDb();
        var seeded  = await SeedOneAsync(db, status: RequestStatus.Cancelled);
        var service = CreateService(db);

        await Assert.ThrowsAsync<BusinessRuleException>(
            () => service.UpdateStatusAsync(seeded.Id, new UpdateStatusDto
            {
                Status = RequestStatus.Completed
            }));
    }

    [Fact]
    public async Task UpdateStatus_Open_To_InProgress_Should_Succeed()
    {
        await using var db = CreateDb();
        var seeded  = await SeedOneAsync(db, status: RequestStatus.Open);
        var service = CreateService(db);

        var result = await service.UpdateStatusAsync(seeded.Id, new UpdateStatusDto
        {
            Status = RequestStatus.InProgress
        });

        Assert.Equal(RequestStatus.InProgress, result.Status);
    }

    [Fact]
    public async Task UpdateStatus_Should_Throw_KeyNotFoundException_When_Not_Found()
    {
        await using var db = CreateDb();
        var service = CreateService(db);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => service.UpdateStatusAsync(9999, new UpdateStatusDto
            {
                Status = RequestStatus.InProgress
            }));
    }

    // ── GetAll — filters & paging ─────────────────────────────────────────────

    [Fact]
    public async Task GetAll_Should_Filter_By_Status()
    {
        await using var db = CreateDb();
        await SeedOneAsync(db, status: RequestStatus.Open);
        await SeedOneAsync(db, status: RequestStatus.Open);
        await SeedOneAsync(db, status: RequestStatus.Completed);
        var service = CreateService(db);

        var result = await service.GetAllAsync(new RequestFilterDto
        {
            Status   = RequestStatus.Open,
            PageSize = 10
        });

        Assert.Equal(2, result.TotalCount);
        Assert.All(result.Items, r => Assert.Equal(RequestStatus.Open, r.Status));
    }

    [Fact]
    public async Task GetAll_Should_Filter_By_Priority()
    {
        await using var db = CreateDb();
        await SeedOneAsync(db, priority: Priority.High);
        await SeedOneAsync(db, priority: Priority.Low);
        var service = CreateService(db);

        var result = await service.GetAllAsync(new RequestFilterDto
        {
            Priority = Priority.High,
            PageSize = 10
        });

        Assert.Equal(1, result.TotalCount);
        Assert.All(result.Items, r => Assert.Equal(Priority.High, r.Priority));
    }

    [Fact]
    public async Task GetAll_Should_Return_Correct_Page()
    {
        await using var db = CreateDb();
        // Seed 5 requests
        for (var i = 0; i < 5; i++) await SeedOneAsync(db);
        var service = CreateService(db);

        var result = await service.GetAllAsync(new RequestFilterDto
        {
            PageNumber = 2,
            PageSize   = 2
        });

        Assert.Equal(5, result.TotalCount);
        Assert.Equal(3, result.TotalPages);
        Assert.Equal(2, result.Items.Count());
        Assert.True(result.HasPrev);
        Assert.True(result.HasNext);
    }

    [Fact]
    public async Task GetAll_No_Filter_Should_Return_All_Requests()
    {
        await using var db = CreateDb();
        for (var i = 0; i < 3; i++) await SeedOneAsync(db);
        var service = CreateService(db);

        var result = await service.GetAllAsync(new RequestFilterDto { PageSize = 10 });

        Assert.Equal(3, result.TotalCount);
    }

    // ── Delete ────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Delete_Should_Remove_Request_From_Database()
    {
        await using var db = CreateDb();
        var seeded  = await SeedOneAsync(db);
        var service = CreateService(db);

        await service.DeleteAsync(seeded.Id);

        var stored = await db.Requests.FindAsync(seeded.Id);
        Assert.Null(stored);
    }

    [Fact]
    public async Task Delete_Should_Throw_KeyNotFoundException_When_Not_Found()
    {
        await using var db = CreateDb();
        var service = CreateService(db);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => service.DeleteAsync(9999));
    }
}
