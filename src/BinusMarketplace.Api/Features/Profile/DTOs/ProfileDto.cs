namespace BinusMarketplace.Api.Features.Profile.DTOs;

public record ProfileDto(
    string Username, string FirstName, string LastName, string PhoneNumber,
    string Address, DateOnly BirthDate, string Gender, string? PhotoUrl);
