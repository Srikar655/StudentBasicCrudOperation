namespace StudentDemoProjectPagination_Sorting.DTOS
{
    // A generic record to hold paginated data and metadata.
    public record PagedResult<T>
    (
        List<T> Items,
        int PageNumber,
        int PageSize,
        int TotalCount
    )
    {
        // A calculated property to determine the total number of pages.
        public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    }
}