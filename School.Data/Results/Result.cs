namespace School.Data.Results
{
    public class Result<T>
    {
        public T? Entity { get; set; }
        public object? Object { get; set; }
        public PagedResult<T>? PagedResult{ get; set; }

        public Result(int totalCount, int pageSize, int pageNum, IEnumerable<T> results)
        {
            PagedResult = new PagedResult<T>(totalCount, pageSize, pageNum, results);
        }

        public Result(T entity)
        {
            Entity = entity;
        }
    }
}
