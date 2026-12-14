namespace BinusMarketplace.Api.Dtos;

public record ProfileDto(
    string Username, string FirstName, string LastName, string PhoneNumber,
    string Address, DateOnly BirthDate, string Gender, string? PhotoUrl);
