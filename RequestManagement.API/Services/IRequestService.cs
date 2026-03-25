using RequestManagement.API.DTOs;
using RequestManagement.API.Filters;

namespace RequestManagement.API.Services;

public interface IRequestService
{
    Task<PagedResult<RequestResponseDto>> GetAllAsync(RequestFilterDto filter);
    Task<RequestResponseDto>             GetByIdAsync(int id);
    Task<RequestResponseDto>             CreateAsync(CreateRequestDto dto);
    Task<RequestResponseDto>             UpdateStatusAsync(int id, UpdateStatusDto dto);
    Task                                 DeleteAsync(int id);
}
