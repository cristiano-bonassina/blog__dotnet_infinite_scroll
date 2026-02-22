using Microsoft.EntityFrameworkCore;

namespace blog__dotnet_infinite_scroll.Extensions;

public static class CursorQueryableExtensions
{
    public static Task<List<T>> GetPageAsync<T>(this IQueryable<T> source, PageRequest request) where T : class, IEntity
    {
        if (request.Cursor.HasValue)
        {
            source = source.Where(x => x.Id > request.Cursor);
        }
        return source
            .OrderBy(x => x.Id)
            .Take(request.PageSize)
            .AsNoTracking()
            .ToListAsync();
    }
}