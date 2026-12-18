namespace Shop.WinForms.Models;

public sealed record ClientResponseDto(long Id, string FirstName, string LastName, string? Patronymic, DateOnly Birthday);

