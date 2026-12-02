namespace ZadonEstates.Shared.Application.CQRS;

/// <summary>
/// Cursor-based pagination result. GEN-API-05: default 20, max 50.
/// </summary>
public sealed record CursorPage<T>(IReadOnlyList<T> Items, Guid? NextCursor, int TotalCount);
