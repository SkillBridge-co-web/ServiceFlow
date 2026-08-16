namespace ServiceFlow.Business.DTOs
{
    public class PagedResult<T>
    {
        public List<T> Items { get; set; } = new();

        public int CurrentPage { get; set; }

        public int PageSize { get; set; }

        public int TotalItems { get; set; }

        public int TotalPages =>
            TotalItems == 0
                ? 0
                : (int)Math.Ceiling(
                    TotalItems / (double)PageSize);

        public bool HasPreviousPage =>
            CurrentPage > 1;

        public bool HasNextPage =>
            CurrentPage < TotalPages;
    }
}