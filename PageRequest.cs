using System.ComponentModel.DataAnnotations;

namespace blog__dotnet_infinite_scroll;

public record PageRequest(
    Cursor? Cursor,
    [property: Range(1, 100)]
    int PageSize = 20);