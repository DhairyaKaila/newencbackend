namespace ENC.API.DTOs.Common
{
    public class PaginationRequest
    {
        private const int MaxPageSize = 100;
        private int _pageSize = 5; // Default to 5 to match stored procedure fixed page size

        public int PageNumber { get; set; } = 1;

        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = value > MaxPageSize ? MaxPageSize : (value < 1 ? 1 : value);
        }
    }

    /// <summary>
    /// Pagination request with fixed page size of 5 (matches stored procedures)
    /// </summary>
    public class FixedPageSizePaginationRequest
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize => 5; // Fixed to match stored procedure behavior
    }
}