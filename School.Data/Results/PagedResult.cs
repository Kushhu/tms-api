namespace School.Data.Results
{
    public class PagedResult<T>
    {
        public int PageSize { get; set; }
        public int PageNum { get; set; }
        public int TotalRecords { get; set; }
        public IEnumerable<T> Results { get; set; } = Enumerable.Empty<T>();

        public PagedResult(int totalCount, int pageSize, int pageNum, IEnumerable<T> results)
        {
            TotalRecords = totalCount;
            PageSize = pageSize;
            PageNum = pageNum;
            Results = results;
        }
    }
}
