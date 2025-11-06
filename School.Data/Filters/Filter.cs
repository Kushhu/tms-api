using School.Data.Enums;

namespace School.Data.Filters
{
    public class Filter : DateFilter
    {
        public int PageSize { get; set; }

        public int Page { get; set; }

        public string? Query { get; set; }

        public OrderBy OrderBy { get; set; }

        public string? OrderByColumn { get; set; }

        public string? Uid { get; set; }

        public string[] GetKeywords()
        {
            return Query?.Split(' ')!;
        }
    }
}
