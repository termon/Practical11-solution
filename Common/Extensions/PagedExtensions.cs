namespace Common.Extensions;

public interface IPaged
{
    int TotalRows { get; set; }
    int CurrentPage { get; set; }
    int PageSize { get; set; }
    int TotalPages { get; }
}

// Paged class to hold paged data and paging information
public class Paged<T> : IPaged {  
    public List<T> Data { get; set; } = new();
    public int TotalRows { get; set; }
    public int CurrentPage { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public int TotalPages => (int)Math.Ceiling(TotalRows / (decimal)PageSize);
}

// Extension method to add paging to IQueryable
public static class PagedExtensions
{
    public static Paged<T> ToPaged<T>(this IQueryable<T> query, int page = 1, int size = 10)
    {       
        // determine total avilable rows
        var totalRows = query.Count();
        
        return new Paged<T> {
            Data = query.Skip((page-1)*size).Take(size).ToList(),
            TotalRows = totalRows,
            PageSize = size,
            CurrentPage = page,
        };
    }
}
