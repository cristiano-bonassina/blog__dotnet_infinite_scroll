namespace blog__dotnet_infinite_scroll;

public record PageResponse<T>(IList<T> Data) where T : IEntity
{
    public Cursor? NextCursor { get; } = Data is [.., var last] ? new Cursor(last.Id) : null;
}