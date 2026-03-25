namespace RequestManagement.API.DTOs;

public class PagedResult<T>
{
    public IEnumerable<T> Items      { get; set; } = Enumerable.Empty<T>();
    public int            TotalCount { get; set; }
    public int            PageNumber { get; set; }
    public int            PageSize   { get; set; }
    public int            TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
    public bool           HasNext    => PageNumber < TotalPages;
    public bool           HasPrev    => PageNumber > 1;
}
