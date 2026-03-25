using System.ComponentModel.DataAnnotations;
using RequestManagement.API.Enums;

namespace RequestManagement.API.DTOs;

public class UpdateStatusDto
{
    /// <summary>New status: Open, InProgress, Completed or Cancelled.</summary>
    [Required(ErrorMessage = "Status is required.")]
    [EnumDataType(typeof(RequestStatus), ErrorMessage = "Invalid Status value.")]
    public RequestStatus Status { get; set; }
}
