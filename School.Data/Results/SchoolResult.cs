namespace School.Data.Results
{
    public class SchoolResult : Result<Data.Entities.School>
    {
        public SchoolResult(int totalCount, int pageSize, int pageNum, IEnumerable<Entities.School> results)
            : base(totalCount, pageSize, pageNum, results)
        {
            
        }

        public SchoolResult(Entities.School entity)
            : base(entity)
        {
            
        }
    }
}