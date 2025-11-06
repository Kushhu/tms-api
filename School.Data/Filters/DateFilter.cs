namespace School.Data.Filters
{
    public class DateFilter
    {
        public Enums.DateFilter DateFilterEnum { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public DateFilter()
        {
            DateFilterEnum = Enums.DateFilter.All;
        }
    }
}
