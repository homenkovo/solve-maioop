namespace Shop.WinForms.Models;

public sealed record ClientUpsertDto(string FirstName, string LastName, string? Patronymic, DateOnly Birthday);

