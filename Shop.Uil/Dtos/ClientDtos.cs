using System.ComponentModel.DataAnnotations;

namespace Shop.Uil.Dtos;

/// <summary>
/// Client model for display to the client (Response DTO)
/// </summary>
public record ClientResponseDto(
    /// <example>1</example>
    long Id,
    /// <example>Alice</example>
    string FirstName,
    /// <example>Smith</example>
    string LastName,
    /// <example></example>
    string? Patronymic,
    /// <example>1970-01-01</example>
    DateOnly Birthday
);

/// <summary>
/// Model for creating and updating client (Request DTO)
/// </summary>
public class ClientUpsertDto
{
    /// <summary>
    /// Client first name (at least 1 character)
    /// </summary>
    /// <example>Alice</example>
    [Required(ErrorMessage = "Client name is required")]
    [MinLength(1)]
    public string FirstName { get; set; } = string.Empty;

    /// <summary>
    /// Client last name (at least 1 character)
    /// </summary>
    /// <example>Smith</example>
    [Required(ErrorMessage = "Client code is required")]
    [MinLength(1)]
    public string LastName { get; set; } = string.Empty;

    /// <summary>
    /// Client patronymic
    /// </summary>
    /// <example></example>
    public string? Patronymic { get; set; }

    /// <summary>
    /// Client birthday
    /// </summary>
    /// <example>1970-01-01</example>
    [Required(ErrorMessage = "Client birthday is required")]
    public DateOnly Birthday { get; set; }
}

