namespace StudentManagementSystem.Core.Common;

public class PagedResult<T>
{
    public IEnumerable<T> Items { get; set; } = new List<T>();
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages => PageSize == 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasPreviousPage => PageNumber > 1;
    public bool HasNextPage => PageNumber < TotalPages;
}

public class StudentQueryParameters
{
    private const int MaxPageSize = 100;
    private int _pageSize = 10;

    public int PageNumber { get; set; } = 1;

    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = value > MaxPageSize ? MaxPageSize : (value < 1 ? 10 : value);
    }

    /// <summary>Free-text search across Name, Email and Course.</summary>
    public string? SearchTerm { get; set; }

    /// <summary>Optional filter by course.</summary>
    public string? Course { get; set; }

    /// <summary>Column to sort by: name, email, age, course, createddate.</summary>
    public string? SortBy { get; set; }

    public bool SortDescending { get; set; } = false;
}
