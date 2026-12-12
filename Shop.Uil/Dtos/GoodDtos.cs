using System.ComponentModel.DataAnnotations;

namespace Shop.Uil.Dtos;

/// <summary>
/// Good model for display to the client (Response DTO)
/// </summary>
public record GoodResponseDto(
    /// <example>1</example>
    long Id,
    /// <example>GoodName</example>
    string Name,
    /// <example>GOOD-001</example>
    string Code
);

/// <summary>
/// Model for creating and updating good (Request DTO)
/// </summary>
public class GoodUpsertDto
{
    /// <summary>
    /// Good name (at least 1 character)
    /// </summary>
    /// <example>Rice 24</example>
    [Required(ErrorMessage = "Good name is required")]
    [MinLength(1)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Good code (at least 1 character)
    /// </summary>
    /// <example>RC-24</example>
    [Required(ErrorMessage = "Good code is required")]
    [MinLength(1)]
    public string Code { get; set; } = string.Empty;
}

