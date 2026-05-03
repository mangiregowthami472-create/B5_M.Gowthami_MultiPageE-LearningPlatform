namespace ELearningPlatform.Common;

public sealed record ApiResponse<T>(T Data, string? Message = null);

public sealed record ApiError(string Message);
