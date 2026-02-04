namespace Quiz.Application.Common.Paging;

public sealed class PagedResponse<T>
{
    public required List<T> items { get; init; }
    public required int page { get; init; }
    public required int page_size { get; init; }
    public required long total { get; init; }
    public required long total_pages { get; init; }
}
