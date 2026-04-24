namespace AuthModule.Dtos.Pagination;

public class PaginatedResponseDto<T>
{
    public List<T> Items { get; set; } = new List<T>();
    public int TotalRecords { get; set; }
    public int TotalPages { get; set; }
    public int CurrentPage { get; set; }
}