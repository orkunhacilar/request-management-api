using RequestManagement.API.Enums;

namespace RequestManagement.API.DTOs;

public class RequestResponseDto
{
    public int           Id            { get; set; }
    public string        Title         { get; set; } = string.Empty;
    public string?       Description   { get; set; }
    public string        RequesterName { get; set; } = string.Empty;
    public Priority      Priority      { get; set; }
    public RequestStatus Status        { get; set; }
    public DateTime      CreatedAt     { get; set; }
    public DateTime      UpdatedAt     { get; set; }
}
