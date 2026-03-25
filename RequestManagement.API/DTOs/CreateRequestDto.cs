using System.ComponentModel.DataAnnotations;
using RequestManagement.API.Enums;

namespace RequestManagement.API.DTOs;

public class CreateRequestDto
{
    /// <summary>Request title. Cannot be empty.</summary>
    [Required(ErrorMessage = "Title is required.")]
    [MaxLength(200, ErrorMessage = "Title cannot exceed 200 characters.")]
    public string Title { get; set; } = string.Empty;

    /// <summary>Request description. Maximum 500 characters.</summary>
    [MaxLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
    public string? Description { get; set; }

    /// <summary>Name of the person submitting the request.</summary>
    [Required(ErrorMessage = "RequesterName is required.")]
    [MaxLength(100)]
    public string RequesterName { get; set; } = string.Empty;

    /// <summary>Priority level: Low, Medium or High.</summary>
    [Required(ErrorMessage = "Priority is required.")]
    [EnumDataType(typeof(Priority), ErrorMessage = "Invalid Priority value. Must be Low, Medium or High.")]
    public Priority Priority { get; set; }
}
