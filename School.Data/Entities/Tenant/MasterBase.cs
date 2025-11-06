namespace School.Data.Entities
{
    public class MasterBaseResult 
    {
        public List<BloodGroup> ?BloodGroupTypes { get; set; }
        public List<Degree> ?Degree { get; set; }
        public List<Relation> ?Relation { get; set; }
        public List<JobType> ?JobType { get; set; }
        public List<Cast> ?Cast { get; set; }
        public List<Gender> ?Gender { get; set; }
        public List<Religion> ?Religion { get; set; }
        public List<Category> ?Category { get; set; }
        public List<AccountType> ?AccountType { get; set; }
        public List<FeeType>? FeeType { get; set; }
        public List<FeeMode>? FeeMode { get; set; }

        public List<Designation>? Designation {  get; set; }
        public List<LeaveDuration>? LeaveDuration {  get; set; }
        public List<ResultType>? ResultType { get; set; }
        public List<EducationYear>? EducationYear { get; set; }
        public List<LeaveStatus>? LeaveStatus { get; set; }
        public List<LeaveTimeSlot>? LeaveTimeSlot { get; set; }
        public List<LeaveType>? LeaveType { get; set; }

    }
}