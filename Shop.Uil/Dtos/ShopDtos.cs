using System.ComponentModel.DataAnnotations;

namespace Shop.Uil.Dtos;

/// <summary>
/// Shop model for display to the client (Response DTO)
/// </summary>
public record ShopResponseDto(
    /// <example>1</example>
    long Id,
    /// <example>ShopName</example>
    string Name,
    /// <example>SHOP-001</example>
    string Code
);

/// <summary>
/// Model for creating and updating shop (Request DTO)
/// </summary>
public class ShopUpsertDto
{
    /// <summary>
    /// Shop name (at least 1 character)
    /// </summary>
    /// <example>Products 24</example>
    [Required(ErrorMessage = "Shop name is required")]
    [MinLength(1)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Shop code (at least 1 character)
    /// </summary>
    /// <example>PRD-24</example>
    [Required(ErrorMessage = "Shop code is required")]
    [MinLength(1)]
    public string Code { get; set; } = string.Empty;
}

