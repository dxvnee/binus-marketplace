namespace BinusMarketplace.Api.Common;

public sealed record ApiResponse<T>(
    bool Success,
    string Message,
    T? Data,
    object? Errors = null
);

public sealed record ApiResponse(
    bool Success,
    string Message,
    object? Errors = null
);